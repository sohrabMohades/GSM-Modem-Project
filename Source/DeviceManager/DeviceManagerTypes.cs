using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GsmDevice = GSM.Core.Source.Device.Device;
using GsmFileManager = GSM.Core.Source.FileManager.FileManager;

namespace GSM.Core.Source.DeviceManager
{
    public partial class DeviceManager
    {
        /// <summary>
        /// Stores the identification result of one discovered modem.
        /// </summary>
        internal class DeviceDiscoveryItem
        {
            public int DeviceIndex { get; private set; }
            public int DeviceNumber { get; private set; }
            public string IMEI { get; private set; }
            public DEVICE_DETECTION_STATUS Status { get; internal set; }
            internal DeviceDiscoveryItem(int DeviceIndex, int DeviceNumber, string IMEI, DEVICE_DETECTION_STATUS Status)
            { this.DeviceIndex = DeviceIndex; this.DeviceNumber = DeviceNumber; this.IMEI = IMEI; this.Status = Status; }
        }

        private bool _isReady = false;                                              // Indicates whether the DeviceManager has been initialized successfully.
        internal const int DEVICE_TASK_WAIT = 5000;                                 // Delay between consecutive device operation cycles (milliseconds).

        private readonly GsmFileManager _fileManager;                               // Shared FileManager instance owned by DeviceManager.
        private readonly GsmDevice _mainDevice;                                     // Dedicated Device instance used exclusively for modem discovery.
        private readonly List<GsmDevice> _devices;                                  // Collection of managed Device instances.
        private readonly List<DeviceDiscoveryItem> _discoveryItems;

        private readonly Discovery _discovery;
        private readonly Operations _operations;
        private readonly Reporting _reporting;

        private readonly List<DeviceReportModel> _deviceReport;
        private readonly List<DeviceDetailedReportModel> _deviceDetailedReport;
        private readonly List<DeviceExecutionReportModel> _deviceExecutionReport;
        private readonly DeviceManagerReportModel _deviceManagerReport;

        //======================= Report Model ===================================

        /// <summary> Specifies the source from which a device report is generated. </summary>
        public enum DeviceReportSource
        {
            /// <summary> The source of the device information is unknown or has not been specified. </summary>
            UNKNOWN = 0,
            /// <summary> The device information is obtained from the DeviceManager's operational device list. </summary>
            DEVICE_LIST = 1,
            /// <summary> The device was discovered but was not added to the operational device list. </summary>
            DISCOVERED_NOT_ADDED = 2,
            /// <summary> The device was identified during discovery as having a duplicated DeviceNumber. </summary>
            DISCOVERY_DUPLICATE = 3
        }
        /// <summary> Defines the operational status of a device reported by DeviceManager. </summary>
        public enum DeviceReportStatus
        {
            /// <summary> The device is unusable and must be disposed and recreated. </summary>
            INVALID = 0,
            /// <summary> The device is initialized but not bound to a specific DeviceNumber. </summary>
            BASIC_LEVEL = 1,
            /// <summary> The device was previously identified but is currently disconnected. </summary>
            DISCONNECTED = 2,
            /// <summary> The device is selected and verified by its assigned DeviceNumber. </summary>
            DEVICE_SELECTED = 3,
            /// <summary> The device has completed a successful refresh and is ready for normal operations. </summary>
            READY = 4,
            /// <summary> SMS sending is blocked, while other permitted operations remain available. </summary>
            SMS_BLOCKED = 5
        }
        /// <summary> Defines the GSM modem power state reported by DeviceManager. </summary>
        public enum DeviceReportGsmPowerStatus
        {
            /// <summary> The power state is unknown or unavailable. </summary>
            UNKNOWN = -1,
            /// <summary> The modem power state operation has failed. </summary>
            FAIL = 0,
            /// <summary> The modem is confirmed to be powered off. </summary>
            OFF = 1,
            /// <summary> The modem is starting up. </summary>
            STARTUP = 2,
            /// <summary> The modem is powered on. </summary>
            ON = 3
        }
        /// <summary> Defines the GSM modem connection state reported by DeviceManager. </summary>
        public enum DeviceReportGsmConnectionStatus
        {
            /// <summary> The connection state is unknown or unavailable. </summary>
            UNKNOWN = -1,
            /// <summary> The modem is disconnected or powered off. </summary>
            OFF = 0,
            /// <summary> The modem is starting up. </summary>
            STARTUP = 1,
            /// <summary> The modem connection is established. </summary>
            ON = 2
        }
        /// <summary> Defines the SIM card status reported by DeviceManager. </summary>
        public enum DeviceReportSimStatus
        {
            /// <summary> The SIM card status is unknown or unavailable. </summary>
            UNKNOWN = 0,
            /// <summary> An error occurred while identifying the SIM card. </summary>
            IDENTITY_ERROR = 1,
            /// <summary> The SIM card requires PIN or PUK authentication, or the authentication has failed. </summary>
            PIN_PUK_ERROR = 2,
            /// <summary> The SIM card is ready for normal operation. </summary>
            READY = 3
        }

        /// <summary>
        /// Represents the general report information of a single device.
        /// Contains the device identity, information source, and current operational status.
        /// </summary>
        public class DeviceReportModel
        {
            /// <summary>
            /// Gets or sets the USB device index assigned during device discovery.
            /// Returns null if the device index is unavailable or invalid.
            /// </summary>
            public int? DeviceIndex { get; internal set; }
            /// <summary>
            /// Gets or sets the logical device number assigned to the modem.
            /// Returns null if the device number is unavailable or invalid.
            /// </summary>
            public int? DeviceNumber { get; internal set; }
            /// <summary>
            /// Gets or sets the International Mobile Equipment Identity (IMEI) of the device.
            /// Returns null if the IMEI is unavailable or invalid.
            /// </summary>
            public string IMEI { get; internal set; }
            /// <summary>
            /// Gets or sets the source from which the device information was obtained.
            /// </summary>
            public DeviceReportSource Source { get; internal set; }
            /// <summary>
            /// Gets or sets the current operational status of the device.
            /// Returns null if the status is unavailable or invalid.
            /// </summary>
            public DeviceReportStatus? Status { get; internal set; }
        }

        /// <summary>
        /// Represents detailed information about a single device.
        /// Extends the general device report with hardware, SIM, network,
        /// and inbox properties obtained from the modem.
        /// Detailed properties are populated only for operational devices.
        /// Discovery records that have not been added to the operational device list
        /// contain only general device identification information.
        /// </summary>
        public class DeviceDetailedReportModel : DeviceReportModel
        {
            /// <summary>
            /// Gets or sets the hardware-related information of the modem.
            /// </summary>
            public HardwareReport Hardware { get; internal set; }
            /// <summary>
            /// Gets or sets the SIM card information.
            /// </summary>
            public SIMReport SIM { get; internal set; }
            /// <summary>
            /// Gets or sets the mobile network information.
            /// </summary>
            public NetworkReport Network { get; internal set; }
            /// <summary>
            /// Gets or sets the inbox information.
            /// </summary>
            public InboxReport Inbox { get; internal set; }

            /// <summary>
            /// Contains hardware and modem identification properties.
            /// </summary>
            public class HardwareReport
            {
                /// <summary>
                /// Gets or sets the International Mobile Equipment Identity (IMEI).
                /// Returns null if the IMEI is unavailable or invalid.
                /// </summary>
                public string IMEI { get; internal set; }
                /// <summary>
                /// Gets or sets the modem software version.
                /// Returns null if the software version is unavailable or invalid.
                /// </summary>
                public string SoftwareVersion { get; internal set; }
                /// <summary>
                /// Gets or sets the modem hardware model.
                /// Returns null if the hardware model is unavailable or invalid.
                /// </summary>
                public string HardwareModel { get; internal set; }
                /// <summary>
                /// Gets or sets the current GSM power state.
                /// Returns null if the power state is unavailable or unknown.
                /// </summary>
                public DeviceReportGsmPowerStatus? GsmPower { get; internal set; }
                /// <summary>
                /// Gets or sets the result of the GSM connection test.
                /// Returns null if the connection test result is unavailable or unknown.
                /// </summary>
                public DeviceReportGsmConnectionStatus? GsmConnectionTest { get; internal set; }
                /// <summary>
                /// Gets or sets the date and time reported by the GSM modem.
                /// Returns null if the date and time are unavailable or invalid.
                /// </summary>
                public string GsmDateTime { get; internal set; }
            }
            /// <summary>
            /// Contains information obtained from the SIM card.
            /// </summary>
            public class SIMReport
            {

                /// <summary>
                /// Gets or sets the current SIM card status.
                /// Returns null if the SIM status is unavailable or unknown.
                /// </summary>
                public DeviceReportSimStatus? SIMStatus { get; internal set; }
                /// <summary>
                /// Gets or sets the SIM card identifier.
                /// Returns null if the SIM identifier is unavailable or invalid.
                /// </summary>
                public string SIMID { get; internal set; }
                /// <summary>
                /// Gets or sets the National Mobile Identification Number.
                /// Returns null if the value is unavailable or invalid.
                /// </summary>
                public string NationalMobileID { get; internal set; }
                /// <summary>
                /// Gets or sets the mobile phone number associated with the SIM card.
                /// Returns null if the phone number is unavailable or invalid.
                /// </summary>
                public string MobileNumber { get; internal set; }
                /// <summary>
                /// Gets or sets the remaining SIM card balance.
                /// Returns null if the balance is unavailable or invalid.
                /// </summary>
                public decimal? RemainBalance { get; internal set; }
            }
            /// <summary>
            /// Contains mobile network properties obtained from the modem.
            /// </summary>
            public class NetworkReport
            {
                /// <summary>
                /// Gets or sets the current modem signal strength.
                /// Returns null if the signal value is unavailable or invalid.
                /// </summary>
                public int? ModemSignal { get; internal set; }
                /// <summary>
                /// Gets or sets the name of the connected mobile network.
                /// Returns null if the network name is unavailable or invalid.
                /// </summary>
                public string NetworkName { get; internal set; }
                /// <summary>
                /// Gets or sets the SMS service center number.
                /// Returns null if the SMS center number is unavailable or invalid.
                /// </summary>
                public string SMSCenter { get; internal set; }
            }
            /// <summary>
            /// Contains information about the modem inbox.
            /// </summary>
            public class InboxReport
            {
                /// <summary>
                /// Gets or sets the total available inbox storage capacity.
                /// Returns null if the storage capacity is unavailable or invalid.
                /// </summary>
                public int? TotalSpace { get; internal set; }
                /// <summary>
                /// Gets or sets the current number of SMS messages in the inbox.
                /// Returns null if the message count is unavailable or invalid.
                /// </summary>
                public int? SMSNumber { get; internal set; }
            }
        }

        /// <summary>
        /// Represents execution statistics and the latest operation timestamps
        /// for a single managed device.
        /// Extends the general device report with SMS sending and device
        /// operation execution information.
        /// Execution statistics are populated only for operational devices.
        /// Discovery records that have not been added to the operational device list
        /// contain only general device identification information.
        /// </summary>
        public class DeviceExecutionReportModel : DeviceReportModel
        {
            /// <summary>
            /// Gets or sets the number of successful SMS send operations recorded today.
            /// This value is a daily counter maintained by the device runtime
            /// and does not represent the cumulative number of successful SMS operations.
            /// Returns null if the value is unavailable.
            /// </summary>
            public int? SmsSendSuccessTodayCount { get; internal set; }
            /// <summary>
            /// Gets or sets the total number of failed SMS send operations
            /// since the device was initialized.
            /// This value represents the cumulative count, not consecutive failures.
            /// Returns null if the value is unavailable.
            /// </summary>
            public int? SmsSendFailCount { get; internal set; }
            /// <summary>
            /// Gets or sets the number of consecutive failed SMS send operations.
            /// This count is reset when an SMS send operation succeeds.
            /// Returns null if the value is unavailable.
            /// </summary>
            public int? SmsSendFailConsecutiveCount { get; internal set; }
            /// <summary>
            /// Gets or sets the total number of failed Refresh operations
            /// since the device was initialized.
            /// This value represents the cumulative count, not consecutive failures.
            /// Returns null if the value is unavailable.
            /// </summary>
            public int? RefreshFailCount { get; internal set; }
            /// <summary>
            /// Gets or sets the number of consecutive failed Refresh operations.
            /// This count is reset when a Refresh operation succeeds.
            /// Returns null if the value is unavailable.
            /// </summary>
            public int? RefreshFailConsecutiveCount { get; internal set; }
            /// <summary>
            /// Gets or sets the date and time of the most recent Refresh operation.
            /// The timestamp represents the operation attempt, regardless of its result.
            /// Returns null if no Refresh operation has been performed or the value is unavailable.
            /// </summary>
            public DateTime? LastRefreshTime { get; internal set; }
            /// <summary>
            /// Gets or sets the date and time of the most recent SMS send operation.
            /// The timestamp represents the operation attempt, regardless of its result.
            /// Returns null if no SMS send operation has been performed or the value is unavailable.
            /// </summary>
            public DateTime? LastSmsSendTime { get; internal set; }
            /// <summary>
            /// Gets or sets the date and time of the most recent inbox read operation.
            /// The timestamp represents the operation attempt, regardless of its result.
            /// Returns null if no inbox read operation has been performed or the value is unavailable.
            /// </summary>
            public DateTime? LastInboxReadTime { get; internal set; }
        }

        /// <summary>
        /// Represents summary statistics of the DeviceManager,
        /// including discovered devices, managed devices,
        /// and their current operational status distribution.
        /// </summary>
        public class DeviceManagerReportModel
        {
            /// <summary>
            /// Gets or sets the total number of devices reported by the main modem interface.
            /// Returns null if the device count is unavailable.
            /// </summary>
            public int? DeviceCount { get; internal set; }
            /// <summary>
            /// Gets or sets the total number of devices detected during the latest discovery process.
            /// Includes devices that were successfully added and devices that were not added.
            /// Returns null if discovery information is unavailable.
            /// </summary>
            public int? DiscoveryCount { get; internal set; }
            /// <summary>
            /// Gets or sets the number of duplicate devices detected during the latest discovery process.
            /// Returns null if duplicate discovery information is unavailable.
            /// </summary>
            public int? DiscoveryDuplicateCount { get; internal set; }
            /// <summary>
            /// Gets or sets the number of devices currently present in the DeviceManager's operational device list.
            /// Returns null if the device list information is unavailable.
            /// </summary>
            public int? DeviceListCount { get; internal set; }
            /// <summary>
            /// Gets or sets the number of managed devices currently in the READY status.
            /// Returns null if device status information is unavailable.
            /// </summary>
            public int? ReadyCount { get; internal set; }
            /// <summary>
            /// Gets or sets the number of managed devices currently in the DISCONNECTED status.
            /// Returns null if device status information is unavailable.
            /// </summary>
            public int? DisconnectedCount { get; internal set; }
            /// <summary>
            /// Gets or sets the number of managed devices currently in the INVALID status.
            /// Returns null if device status information is unavailable.
            /// </summary>
            public int? InvalidCount { get; internal set; }
            /// <summary>
            /// Gets or sets the number of managed devices currently in the SMS_BLOCKED status.
            /// Returns null if device status information is unavailable.
            /// </summary>
            public int? SmsBlockedCount { get; internal set; }
        }
    }
}

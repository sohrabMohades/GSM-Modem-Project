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
        public class DeviceDiscoveryItem
        {
            public int DeviceIndex { get; private set; }
            public int DeviceNumber { get; private set; }
            public string IMEI { get; private set; }
            public DEVICE_DETECTION_STATUS Status { get; private set; }
            internal DeviceDiscoveryItem(int DeviceIndex, int DeviceNumber, string IMEI, DEVICE_DETECTION_STATUS Status)
            { this.DeviceIndex = DeviceIndex; this.DeviceNumber = DeviceNumber; this.IMEI = IMEI; this.Status = Status; }
        }

        private bool _isReady = false;                                              // Indicates whether the DeviceManager has been initialized successfully.
        internal const int DEVICE_TASK_WAIT = 5000;                                 // Delay between consecutive device operation cycles (milliseconds).

        private readonly GsmFileManager _fileManager;                               // Shared FileManager instance owned by DeviceManager.
        private readonly GsmDevice _mainDevice;                                     // Dedicated Device instance used exclusively for modem discovery.
        private readonly List<GsmDevice> _devices;                                  // Collection of managed Device instances.
        private readonly List<DeviceDiscoveryItem> _discoveryItems;
        private readonly List<DeviceDiscoveryItem> _discoveryDuplicateItems;

        private readonly Discovery _discovery;
        private readonly Operations _operations;
        private readonly Reporting _reporting;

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
            /// <summary> The device information is obtained from the list of duplicate devices detected during discovery. </summary>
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
            public int? DeviceIndex { get; set; }
            /// <summary>
            /// Gets or sets the logical device number assigned to the modem.
            /// Returns null if the device number is unavailable or invalid.
            /// </summary>
            public int? DeviceNumber { get; set; }
            /// <summary>
            /// Gets or sets the International Mobile Equipment Identity (IMEI) of the device.
            /// Returns null if the IMEI is unavailable or invalid.
            /// </summary>
            public string IMEI { get; set; }
            /// <summary>
            /// Gets or sets the source from which the device information was obtained.
            /// </summary>
            public DeviceReportSource Source { get; set; }
            /// <summary>
            /// Gets or sets the current operational status of the device.
            /// Returns null if the status is unavailable or invalid.
            /// </summary>
            public DeviceReportStatus? Status { get; set; }
        }
        public class DeviceDetailedReportModel : DeviceReportModel
        {
            // SIM Information
            // Modem Information
            // Signal Information
            // Battery Information
        }
        public class DeviceExecutionReportModel : DeviceReportModel
        {
            public long? SmsSendSuccessCount { get; set; }
            public long? SmsSendFailCount { get; set; }
            public long? RefreshSuccessCount { get; set; }
            public long? RefreshFailCount { get; set; }
        }
        public class DeviceManagerReportModel
        {
            public int? DeviceCount { get; set; }
            public int? DiscoveryCount { get; set; }
            public int? DiscoveryDuplicateCount { get; set; }
            public int? DeviceListCount { get; set; }
            public int? ReadyCount { get; set; }
            public int? DisconnectedCount { get; set; }
            public int? InvalidCount { get; set; }
            public int? SmsBlockedCount { get; set; }
        }
    }
}

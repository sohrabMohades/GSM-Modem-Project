
using GSM.Core.Source.Common;
using GSM.Core.Source.Device;
using System.Collections.Generic;
using System.Linq;
using static GSM.Core.Source.Device.Device;
using GsmDevice = GSM.Core.Source.Device.Device;

namespace GSM.Core.Source.DeviceManager
{
    public partial class DeviceManager
    {
        /// <summary>
        /// Generates general, detailed, execution, and summary reports
        /// using the current DeviceManager and Device discovery information.
        /// Each report is stored in its dedicated output resource.
        /// </summary>
        internal class Reporting
        {
            // Reporting resources
            private readonly GsmDevice _mainDevice;
            private readonly List<GsmDevice> _devices;
            private readonly List<DeviceDiscoveryItem> _discoveryItems;

            private readonly List<DeviceReportModel> _deviceReport;
            private readonly List<DeviceDetailedReportModel> _deviceDetailedReport;
            private readonly List<DeviceExecutionReportModel> _deviceExecutionReport;
            private readonly DeviceManagerReportModel _deviceManagerReport;

            /// <summary>
            /// Initializes the Reporting component with the DeviceManager data sources
            /// and dedicated report output resources.
            /// </summary>
            /// <param name="mainDevice">The main Device instance used to retrieve the connected device count.</param>
            /// <param name="devices">The collection of operational Device instances.</param>
            /// <param name="discoveryItems">The collection of devices identified during discovery.</param>
            /// <param name="deviceReport">The output collection for general device reports.</param>
            /// <param name="deviceDetailedReport">The output collection for detailed device reports.</param>
            /// <param name="deviceExecutionReport">The output collection for device execution reports.</param>
            /// <param name="deviceManagerReport">The output model for DeviceManager summary statistics.</param>
            internal Reporting(GsmDevice mainDevice, List<GsmDevice> devices, List<DeviceDiscoveryItem> discoveryItems, List<DeviceReportModel> deviceReport, List<DeviceDetailedReportModel> deviceDetailedReport, List<DeviceExecutionReportModel> deviceExecutionReport, DeviceManagerReportModel deviceManagerReport)
            { this._mainDevice = mainDevice; this._devices = devices; this._discoveryItems = discoveryItems; this._deviceReport = deviceReport; this._deviceDetailedReport = deviceDetailedReport; this._deviceExecutionReport = deviceExecutionReport; this._deviceManagerReport = deviceManagerReport; }

            /// <summary>
            /// Generates summary statistics for the current DeviceManager state,
            /// including connected devices, discovery results, and operational device statuses.
            /// Previous report values are reset before generating the new report.
            /// </summary>
            internal void DeviceManagerReportGet()
            {
                int deviceCount = 0, readyCount = 0, disconnectedCount = 0, invalidCount = 0, smsBlockedCount = 0;
                // Reset the previous report values.
                this.DeviceManagerReportResetValue();
                // Get the current connected device count.
                deviceCount = this._mainDevice.DeviceCount;
                if (deviceCount >= 0) this._deviceManagerReport.DeviceCount = deviceCount; else this._deviceManagerReport.DeviceCount = null;
                // Get discovery statistics.
                this._deviceManagerReport.DiscoveryCount = this._discoveryItems.Count;
                this._deviceManagerReport.DiscoveryDuplicateCount = this._discoveryItems.Count(item => item.Status == DEVICE_DETECTION_STATUS.DUPLICATE);
                // Get operational device statistics.
                this._deviceManagerReport.DeviceListCount = this._devices.Count;
                foreach (GsmDevice device in this._devices)
                {
                    switch (device.Status)
                    {
                        case GsmDevice.STATUS.READY: readyCount++; break;
                        case GsmDevice.STATUS.DISCONNECTED: disconnectedCount++; break;
                        case GsmDevice.STATUS.INVALID: invalidCount++; break;
                        case GsmDevice.STATUS.SMS_BLOCKED: smsBlockedCount++; break;
                    }
                }
                this._deviceManagerReport.ReadyCount = readyCount;
                this._deviceManagerReport.DisconnectedCount = disconnectedCount;
                this._deviceManagerReport.InvalidCount = invalidCount;
                this._deviceManagerReport.SmsBlockedCount = smsBlockedCount;
            }
            private void DeviceManagerReportResetValue()
            {
                this._deviceManagerReport.DeviceCount = null;
                this._deviceManagerReport.DiscoveryCount = null;
                this._deviceManagerReport.DiscoveryDuplicateCount = null;
                this._deviceManagerReport.DeviceListCount = null;
                this._deviceManagerReport.ReadyCount = null;
                this._deviceManagerReport.DisconnectedCount = null;
                this._deviceManagerReport.InvalidCount = null;
                this._deviceManagerReport.SmsBlockedCount = null;
            }


            /// <summary>
            /// Generates the general report for all discovered and managed devices.
            /// Includes operational devices, discovered devices that were not added,
            /// and devices identified as duplicates during discovery.
            /// Previous report data is cleared before generating the new report.
            /// </summary>
            internal void DeviceReportGet()
            {
                // Clear the previous report.
                this._deviceReport.Clear();
                // Generate reports for operational devices.
                foreach (GsmDevice device in this._devices) this.DeviceReportDeviceAdd(device);
                // Generate reports for discovered devices that were not added.
                foreach (DeviceDiscoveryItem item in this._discoveryItems) this.DeviceReportDiscoveryAdd(item);
            }
            /// <summary>
            /// Generates a general report for devices matching the specified USB device index.
            /// Includes matching operational and discovery records.
            /// Previous report data is cleared before generating the new report.
            /// </summary>
            /// <param name="DeviceIndex">The USB device index used to filter the report.</param>
            internal void DeviceReportDeviceIndexGet(int DeviceIndex)
            {
                // Clear the previous report.
                this._deviceReport.Clear();
                // Generate reports for operational devices.
                foreach (GsmDevice device in this._devices.Where(d => d.DeviceIndex == DeviceIndex)) this.DeviceReportDeviceAdd(device);
                // Generate reports for discovered devices that were not added.
                foreach (DeviceDiscoveryItem item in this._discoveryItems.Where(i => i.DeviceIndex == DeviceIndex)) this.DeviceReportDiscoveryAdd(item);
            }
            /// <summary>
            /// Generates a general report for devices matching the specified logical device number.
            /// Includes matching operational and discovery records.
            /// Previous report data is cleared before generating the new report.
            /// </summary>
            /// <param name="DeviceNumber">The logical device number used to filter the report.</param>
            internal void DeviceReportDeviceNumberGet(int DeviceNumber)
            {
                // Clear the previous report.
                this._deviceReport.Clear();
                // Generate reports for operational devices.
                foreach (GsmDevice device in this._devices.Where(d => d.DeviceNumber == DeviceNumber)) this.DeviceReportDeviceAdd(device);
                // Generate reports for discovered devices that were not added.
                foreach (DeviceDiscoveryItem item in this._discoveryItems.Where(i => i.DeviceNumber == DeviceNumber)) this.DeviceReportDiscoveryAdd(item);
            }
            private void DeviceReportDeviceAdd(GsmDevice device)
            {
                RuntimeProperties properties = device.PropertiesGet();
                DeviceReportModel report = new DeviceReportModel();
                report.DeviceIndex = device.DeviceIndex >= 0 ? device.DeviceIndex : (int?)null;
                report.DeviceNumber = device.DeviceNumber >= 0 ? device.DeviceNumber : (int?)null;
                report.IMEI = string.IsNullOrWhiteSpace(properties.Hardware.IMEI) ? null : properties.Hardware.IMEI;
                report.Source = DeviceReportSource.DEVICE_LIST;
                switch (device.Status)
                {
                    case GsmDevice.STATUS.INVALID: report.Status = DeviceReportStatus.INVALID; break;
                    case GsmDevice.STATUS.BASIC_LEVEL: report.Status = DeviceReportStatus.BASIC_LEVEL; break;
                    case GsmDevice.STATUS.DISCONNECTED: report.Status = DeviceReportStatus.DISCONNECTED; break;
                    case GsmDevice.STATUS.DEVICE_SELECTED: report.Status = DeviceReportStatus.DEVICE_SELECTED; break;
                    case GsmDevice.STATUS.READY: report.Status = DeviceReportStatus.READY; break;
                    case GsmDevice.STATUS.SMS_BLOCKED: report.Status = DeviceReportStatus.SMS_BLOCKED; break;
                }
                this._deviceReport.Add(report);
            }
            private void DeviceReportDiscoveryAdd(DeviceDiscoveryItem item)
            {
                // Duplicate devices are reported separately.
                if (item.Status == DEVICE_DETECTION_STATUS.DUPLICATE)
                {
                    this._deviceReport.Add(new DeviceReportModel
                    {
                        DeviceIndex = item.DeviceIndex >= 0 ? item.DeviceIndex : (int?)null,
                        DeviceNumber = item.DeviceNumber >= 0 ? item.DeviceNumber : (int?)null,
                        IMEI = string.IsNullOrWhiteSpace(item.IMEI) ? null : item.IMEI,
                        Source = DeviceReportSource.DISCOVERY_DUPLICATE,
                        Status = null
                    });
                    return;
                }
                // Skip devices that already exist in the operational device list.
                if (this._devices.Any(device => device.DeviceIndex == item.DeviceIndex)) return;
                // Add devices that were discovered but not added to the operational list.
                this._deviceReport.Add(new DeviceReportModel
                {
                    DeviceIndex = item.DeviceIndex >= 0 ? item.DeviceIndex : (int?)null,
                    DeviceNumber = item.DeviceNumber >= 0 ? item.DeviceNumber : (int?)null,
                    IMEI = string.IsNullOrWhiteSpace(item.IMEI) ? null : item.IMEI,
                    Source = DeviceReportSource.DISCOVERED_NOT_ADDED,
                    Status = null
                });
            }

            /// <summary>
            /// Generates the detailed report for all discovered and managed devices.
            /// Includes hardware, SIM, network, and inbox information for operational devices.
            /// Discovery records that are not operational contain only general identification information.
            /// Previous report data is cleared before generating the new report.
            /// </summary>
            internal void DeviceDetailedReportGet()
            {
                // Clear the previous report.
                this._deviceDetailedReport.Clear();
                // Generate detailed reports for operational devices.
                foreach (GsmDevice device in this._devices) this.DeviceDetailedReportDeviceAdd(device);
                // Generate reports for discovered devices that were not added.
                foreach (DeviceDiscoveryItem item in this._discoveryItems) this.DeviceDetailedReportDiscoveryAdd(item);
            }
            /// <summary>
            /// Generates detailed reports for devices matching the specified USB device index.
            /// Detailed properties are available only for operational devices.
            /// Previous report data is cleared before generating the new report.
            /// </summary>
            /// <param name="DeviceIndex">The USB device index used to filter the report.</param>
            internal void DeviceDetailedReportDeviceIndexGet(int DeviceIndex)
            {
                // Clear the previous report.
                this._deviceDetailedReport.Clear();
                // Generate detailed reports for operational devices.
                foreach (GsmDevice device in this._devices.Where(d => d.DeviceIndex == DeviceIndex)) this.DeviceDetailedReportDeviceAdd(device);
                // Generate reports for discovered devices that were not added.
                foreach (DeviceDiscoveryItem item in this._discoveryItems.Where(i => i.DeviceIndex == DeviceIndex)) this.DeviceDetailedReportDiscoveryAdd(item);
            }
            /// <summary>
            /// Generates detailed reports for devices matching the specified logical device number.
            /// Detailed properties are available only for operational devices.
            /// Previous report data is cleared before generating the new report.
            /// </summary>
            /// <param name="DeviceNumber">The logical device number used to filter the report.</param>
            internal void DeviceDetailedReportDeviceNumberGet(int DeviceNumber)
            {
                // Clear the previous report.
                this._deviceDetailedReport.Clear();
                // Generate detailed reports for operational devices.
                foreach (GsmDevice device in this._devices.Where(d => d.DeviceNumber == DeviceNumber)) this.DeviceDetailedReportDeviceAdd(device);
                // Generate reports for discovered devices that were not added.
                foreach (DeviceDiscoveryItem item in this._discoveryItems.Where(i => i.DeviceNumber == DeviceNumber)) this.DeviceDetailedReportDiscoveryAdd(item);
            }
            private void DeviceDetailedReportDeviceAdd(GsmDevice device)
            {
                RuntimeProperties properties = device.PropertiesGet();
                DeviceDetailedReportModel report = new DeviceDetailedReportModel();
                // General device information.
                report.DeviceIndex = device.DeviceIndex >= 0 ? device.DeviceIndex : (int?)null;
                report.DeviceNumber = device.DeviceNumber >= 0 ? device.DeviceNumber : (int?)null;
                report.IMEI = string.IsNullOrWhiteSpace(properties.Hardware.IMEI) ? null : properties.Hardware.IMEI;
                report.Source = DeviceReportSource.DEVICE_LIST;
                switch (device.Status)
                {
                    case GsmDevice.STATUS.INVALID: report.Status = DeviceReportStatus.INVALID; break;
                    case GsmDevice.STATUS.BASIC_LEVEL: report.Status = DeviceReportStatus.BASIC_LEVEL; break;
                    case GsmDevice.STATUS.DISCONNECTED: report.Status = DeviceReportStatus.DISCONNECTED; break;
                    case GsmDevice.STATUS.DEVICE_SELECTED: report.Status = DeviceReportStatus.DEVICE_SELECTED; break;
                    case GsmDevice.STATUS.READY: report.Status = DeviceReportStatus.READY; break;
                    case GsmDevice.STATUS.SMS_BLOCKED: report.Status = DeviceReportStatus.SMS_BLOCKED; break;
                }
                // Hardware information.
                report.Hardware = new DeviceDetailedReportModel.HardwareReport
                {
                    IMEI = string.IsNullOrWhiteSpace(properties.Hardware.IMEI) ? null : properties.Hardware.IMEI,
                    SoftwareVersion = string.IsNullOrWhiteSpace(properties.Hardware.SoftwareVersion) ? null : properties.Hardware.SoftwareVersion,
                    HardwareModel = string.IsNullOrWhiteSpace(properties.Hardware.HardwareModel) ? null : properties.Hardware.HardwareModel,
                    GsmPower = this.DeviceDetailedReportGsmPowerGet(properties.Hardware.GsmPower),
                    GsmConnectionTest = this.DeviceDetailedReportGsmConnectionGet(properties.Hardware.GsmConnectionTest),
                    GsmDateTime = string.IsNullOrWhiteSpace(properties.Hardware.GsmDateTime) ? null : properties.Hardware.GsmDateTime
                };
                // SIM information.
                report.SIM = new DeviceDetailedReportModel.SIMReport
                {
                    SIMStatus = this.DeviceDetailedReportSimStatusGet(properties.SIM.SIMStatus),
                    SIMID = string.IsNullOrWhiteSpace(properties.SIM.SIMID) ? null : properties.SIM.SIMID,
                    NationalMobileID = string.IsNullOrWhiteSpace(properties.SIM.NationalMobileID) ? null : properties.SIM.NationalMobileID,
                    MobileNumber = string.IsNullOrWhiteSpace(properties.SIM.MobileNumber) ? null : properties.SIM.MobileNumber,
                    RemainBalance = properties.SIM.RemainBalance >= 0 ? properties.SIM.RemainBalance : (decimal?)null
                };
                // Network information.
                report.Network = new DeviceDetailedReportModel.NetworkReport
                {
                    ModemSignal = properties.Network.ModemSignal >= 0 ? properties.Network.ModemSignal : (int?)null,
                    NetworkName = string.IsNullOrWhiteSpace(properties.Network.NetworkName) ? null : properties.Network.NetworkName,
                    SMSCenter = string.IsNullOrWhiteSpace(properties.Network.SMSCenter) ? null : properties.Network.SMSCenter
                };
                // Inbox information.
                report.Inbox = new DeviceDetailedReportModel.InboxReport
                {
                    TotalSpace = properties.Inbox.TotalSpace >= 0 ? properties.Inbox.TotalSpace : (int?)null,
                    SMSNumber = properties.Inbox.SMSNumber >= 0 ? properties.Inbox.SMSNumber : (int?)null
                };
                this._deviceDetailedReport.Add(report);
            }
            private void DeviceDetailedReportDiscoveryAdd(DeviceDiscoveryItem item)
            {
                // Duplicate devices are reported separately.
                if (item.Status == DEVICE_DETECTION_STATUS.DUPLICATE)
                {
                    this._deviceDetailedReport.Add(new DeviceDetailedReportModel
                    {
                        DeviceIndex = item.DeviceIndex >= 0 ? item.DeviceIndex : (int?)null,
                        DeviceNumber = item.DeviceNumber >= 0 ? item.DeviceNumber : (int?)null,
                        IMEI = string.IsNullOrWhiteSpace(item.IMEI) ? null : item.IMEI,
                        Source = DeviceReportSource.DISCOVERY_DUPLICATE,
                        Status = null
                    });
                    return;
                }
                // Skip devices that already exist in the operational device list.
                if (this._devices.Any(device => device.DeviceIndex == item.DeviceIndex)) return;
                // Add devices that were discovered but not added to the operational list.
                this._deviceDetailedReport.Add(new DeviceDetailedReportModel
                {
                    DeviceIndex = item.DeviceIndex >= 0 ? item.DeviceIndex : (int?)null,
                    DeviceNumber = item.DeviceNumber >= 0 ? item.DeviceNumber : (int?)null,
                    IMEI = string.IsNullOrWhiteSpace(item.IMEI) ? null : item.IMEI,
                    Source = DeviceReportSource.DISCOVERED_NOT_ADDED,
                    Status = null
                });
            }
            private DeviceReportGsmPowerStatus? DeviceDetailedReportGsmPowerGet(GSM_POWER_STATUS status)
            {
                switch (status)
                {
                    case GSM_POWER_STATUS.FAIL: return DeviceReportGsmPowerStatus.FAIL;
                    case GSM_POWER_STATUS.OFF: return DeviceReportGsmPowerStatus.OFF;
                    case GSM_POWER_STATUS.STARTUP: return DeviceReportGsmPowerStatus.STARTUP;
                    case GSM_POWER_STATUS.ON: return DeviceReportGsmPowerStatus.ON;
                    default: return null;
                }
            }
            private DeviceReportGsmConnectionStatus? DeviceDetailedReportGsmConnectionGet(GSM_CONNECTION_STATUS status)
            {
                switch (status)
                {
                    case GSM_CONNECTION_STATUS.OFF: return DeviceReportGsmConnectionStatus.OFF;
                    case GSM_CONNECTION_STATUS.STARTUP: return DeviceReportGsmConnectionStatus.STARTUP;
                    case GSM_CONNECTION_STATUS.ON: return DeviceReportGsmConnectionStatus.ON;
                    default: return null;
                }
            }
            private DeviceReportSimStatus? DeviceDetailedReportSimStatusGet(CommonDefinitions.SIM_STATUS status)
            {
                switch (status)
                {
                    case CommonDefinitions.SIM_STATUS.IDENTITY_ERROR: return DeviceReportSimStatus.IDENTITY_ERROR;
                    case CommonDefinitions.SIM_STATUS.PIN_PUK_ERROR: return DeviceReportSimStatus.PIN_PUK_ERROR;
                    case CommonDefinitions.SIM_STATUS.READY: return DeviceReportSimStatus.READY;
                    default: return null;
                }
            }

            /// <summary>
            /// Generates the execution report for all discovered and managed devices.
            /// Includes execution statistics and timestamps for operational devices.
            /// Previous report data is cleared before generating the new report.
            /// </summary>
            internal void DeviceExecutionReportGet()
            {
                // Clear the previous report.
                this._deviceExecutionReport.Clear();
                // Generate reports for operational devices.
                foreach (GsmDevice device in this._devices) this.DeviceExecutionReportDeviceAdd(device);
                // Generate reports for discovered devices that were not added.
                foreach (DeviceDiscoveryItem item in this._discoveryItems) this.DeviceExecutionReportDiscoveryAdd(item);
            }
            /// <summary>
            /// Generates execution reports for devices matching the specified USB device index.
            /// Execution statistics are available only for operational devices.
            /// Previous report data is cleared before generating the new report.
            /// </summary>
            /// <param name="DeviceIndex">The USB device index used to filter the report.</param>
            internal void DeviceExecutionReportDeviceIndexGet(int DeviceIndex)
            {
                // Clear the previous report.
                this._deviceExecutionReport.Clear();
                // Generate reports for operational devices.
                foreach (GsmDevice device in this._devices.Where(d => d.DeviceIndex == DeviceIndex)) this.DeviceExecutionReportDeviceAdd(device);
                // Generate reports for discovered devices that were not added.
                foreach (DeviceDiscoveryItem item in this._discoveryItems.Where(i => i.DeviceIndex == DeviceIndex)) this.DeviceExecutionReportDiscoveryAdd(item);
            }
            /// <summary>
            /// Generates execution reports for devices matching the specified logical device number.
            /// Execution statistics are available only for operational devices.
            /// Previous report data is cleared before generating the new report.
            /// </summary>
            /// <param name="DeviceNumber">The logical device number used to filter the report.</param>
            internal void DeviceExecutionReportDeviceNumberGet(int DeviceNumber)
            {
                // Clear the previous report.
                this._deviceExecutionReport.Clear();
                // Generate reports for operational devices.
                foreach (GsmDevice device in this._devices.Where(d => d.DeviceNumber == DeviceNumber)) this.DeviceExecutionReportDeviceAdd(device);
                // Generate reports for discovered devices that were not added.
                foreach (DeviceDiscoveryItem item in this._discoveryItems.Where(i => i.DeviceNumber == DeviceNumber)) this.DeviceExecutionReportDiscoveryAdd(item);
            }
            private void DeviceExecutionReportDeviceAdd(GsmDevice device)
            {
                RuntimeProperties properties = device.PropertiesGet();
                RuntimeFlags flags = device.FlagsGet();
                RuntimeInfo runtimeInfo = device.InfoGet();
                DeviceExecutionReportModel report = new DeviceExecutionReportModel();
                // General device information.
                report.DeviceIndex = device.DeviceIndex >= 0 ? device.DeviceIndex : (int?)null;
                report.DeviceNumber = device.DeviceNumber >= 0 ? device.DeviceNumber : (int?)null;
                report.IMEI = string.IsNullOrWhiteSpace(properties.Hardware.IMEI) ? null : properties.Hardware.IMEI;
                report.Source = DeviceReportSource.DEVICE_LIST;
                switch (device.Status)
                {
                    case GsmDevice.STATUS.INVALID: report.Status = DeviceReportStatus.INVALID; break;
                    case GsmDevice.STATUS.BASIC_LEVEL: report.Status = DeviceReportStatus.BASIC_LEVEL; break;
                    case GsmDevice.STATUS.DISCONNECTED: report.Status = DeviceReportStatus.DISCONNECTED; break;
                    case GsmDevice.STATUS.DEVICE_SELECTED: report.Status = DeviceReportStatus.DEVICE_SELECTED; break;
                    case GsmDevice.STATUS.READY: report.Status = DeviceReportStatus.READY; break;
                    case GsmDevice.STATUS.SMS_BLOCKED: report.Status = DeviceReportStatus.SMS_BLOCKED; break;
                }
                // SMS execution counters.
                report.SmsSendSuccessTodayCount = flags.Sms.SmsSendSuccessToday;
                report.SmsSendFailCount = runtimeInfo.Counters.SmsSendFailTotal;
                report.SmsSendFailConsecutiveCount = flags.Sms.SmsSendFailConsecutive;
                // Refresh execution counters.
                report.RefreshFailCount = runtimeInfo.Counters.RefreshFailTotal;
                report.RefreshFailConsecutiveCount = flags.Refresh.RefreshFailConsecutive;
                // Last operation timestamps.
                report.LastRefreshTime = runtimeInfo.Timestamps.LastRefreshTime != System.DateTime.MinValue ? runtimeInfo.Timestamps.LastRefreshTime : (System.DateTime?)null;
                report.LastSmsSendTime = runtimeInfo.Timestamps.LastSmsSendTime != System.DateTime.MinValue ? runtimeInfo.Timestamps.LastSmsSendTime : (System.DateTime?)null;
                report.LastInboxReadTime = runtimeInfo.Timestamps.LastInboxReadTime != System.DateTime.MinValue ? runtimeInfo.Timestamps.LastInboxReadTime : (System.DateTime?)null;
                this._deviceExecutionReport.Add(report);
            }
            private void DeviceExecutionReportDiscoveryAdd(DeviceDiscoveryItem item)
            {
                // Duplicate devices are reported separately.
                if (item.Status == DEVICE_DETECTION_STATUS.DUPLICATE)
                {
                    this._deviceExecutionReport.Add(new DeviceExecutionReportModel
                    {
                        DeviceIndex = item.DeviceIndex >= 0 ? item.DeviceIndex : (int?)null,
                        DeviceNumber = item.DeviceNumber >= 0 ? item.DeviceNumber : (int?)null,
                        IMEI = string.IsNullOrWhiteSpace(item.IMEI) ? null : item.IMEI,
                        Source = DeviceReportSource.DISCOVERY_DUPLICATE,
                        Status = null
                    });
                    return;
                }
                // Skip devices that already exist in the operational device list.
                if (this._devices.Any(device => device.DeviceIndex == item.DeviceIndex)) return;
                // Add devices that were discovered but not added to the operational list.
                this._deviceExecutionReport.Add(new DeviceExecutionReportModel
                {
                    DeviceIndex = item.DeviceIndex >= 0 ? item.DeviceIndex : (int?)null,
                    DeviceNumber = item.DeviceNumber >= 0 ? item.DeviceNumber : (int?)null,
                    IMEI = string.IsNullOrWhiteSpace(item.IMEI) ? null : item.IMEI,
                    Source = DeviceReportSource.DISCOVERED_NOT_ADDED,
                    Status = null
                });
            }
        }
    }
}

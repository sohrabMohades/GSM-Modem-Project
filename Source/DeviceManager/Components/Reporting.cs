
using System.Collections.Generic;
using System.Linq;
using static GSM.Core.Source.Device.Device;
using GsmDevice = GSM.Core.Source.Device.Device;

namespace GSM.Core.Source.DeviceManager
{
    public partial class DeviceManager
    {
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

            internal Reporting(GsmDevice mainDevice, List<GsmDevice> devices, List<DeviceDiscoveryItem> discoveryItems, List<DeviceReportModel> deviceReport, List<DeviceDetailedReportModel> deviceDetailedReport, List<DeviceExecutionReportModel> deviceExecutionReport, DeviceManagerReportModel deviceManagerReport)
            { this._mainDevice = mainDevice; this._devices = devices; this._discoveryItems = discoveryItems; this._deviceReport = deviceReport; this._deviceDetailedReport = deviceDetailedReport; this._deviceExecutionReport = deviceExecutionReport; this._deviceManagerReport = deviceManagerReport; }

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
                RuntimeProperties properties;
                DeviceReportModel report;
                // Clear the previous report.
                this._deviceReport.Clear();
                // Generate reports for operational devices.
                foreach (GsmDevice device in this._devices)
                {
                    properties = device.PropertiesGet();
                    report = new DeviceReportModel();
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

                // Generate reports for discovered devices that were not added.
                foreach (DeviceDiscoveryItem item in this._discoveryItems)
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
                        continue;
                    }
                    // Skip devices that already exist in the operational device list.
                    if (this._devices.Any(device => device.DeviceIndex == item.DeviceIndex)) continue;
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
            }

            internal void DeviceReportDeviceIndexGet(int DeviceIndex)
            {
                RuntimeProperties properties;
                DeviceReportModel report;
                // Clear the previous report.
                this._deviceReport.Clear();
                // Generate reports for operational devices.
                foreach (GsmDevice device in this._devices.Where(d => d.DeviceIndex == DeviceIndex))
                {
                    properties = device.PropertiesGet();
                    report = new DeviceReportModel();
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
                // Generate reports for discovered devices that were not added.
                foreach (DeviceDiscoveryItem item in this._discoveryItems.Where(i => i.DeviceIndex == DeviceIndex))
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
                        continue;
                    }
                    // Skip devices that already exist in the operational device list.
                    if (this._devices.Any(device => device.DeviceIndex == item.DeviceIndex)) continue;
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
            }
            internal void DeviceReportDeviceNumberGet(int DeviceNumber)
            {
                RuntimeProperties properties;
                DeviceReportModel report;
                // Clear the previous report.
                this._deviceReport.Clear();
                // Generate reports for operational devices.
                foreach (GsmDevice device in this._devices.Where(d => d.DeviceNumber == DeviceNumber))
                {
                    properties = device.PropertiesGet();
                    report = new DeviceReportModel();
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
                // Generate reports for discovered devices that were not added.
                foreach (DeviceDiscoveryItem item in this._discoveryItems.Where(i => i.DeviceNumber == DeviceNumber))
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
                        continue;
                    }
                    // Skip devices that already exist in the operational device list.
                    if (this._devices.Any(device => device.DeviceIndex == item.DeviceIndex)) continue;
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
            }
        }
    }
}

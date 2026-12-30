
using System.Collections.Generic;
using System.Linq;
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
                int duplicateCount = 0, readyCount = 0, disconnectedCount = 0, invalidCount = 0, smsBlockedCount = 0;
                // Reset the previous report values.
                this.DeviceManagerReportResetValue();
                // Get the current connected device count.
                if (this._mainDevice.DeviceCount >= 0) this._deviceManagerReport.DeviceCount = this._mainDevice.DeviceCount; else this._deviceManagerReport.DeviceCount = null;
                // Get discovery statistics.
                this._deviceManagerReport.DiscoveryCount = this._discoveryItems.Count;
                duplicateCount = this._discoveryItems.Count(item => item.Status == DEVICE_DETECTION_STATUS.DUPLICATE);
                if (duplicateCount >= 0) this._deviceManagerReport.DiscoveryDuplicateCount = duplicateCount; else this._deviceManagerReport.DiscoveryDuplicateCount = null;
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
        }
    }
}


using System.Collections.Generic;
using GsmDevice = GSM.Core.Source.Device.Device;

namespace GSM.Core.Source.DeviceManager
{
    public partial class DeviceManager
    {
        internal class Reporting
        {
            // Reporting resources
            private readonly GsmDevice _mainDevices;
            private readonly List<GsmDevice> _devices;
            private readonly List<DeviceDiscoveryItem> _discoveryItems;

            private readonly List<DeviceReportModel> _deviceReport;
            private readonly List<DeviceDetailedReportModel> _deviceDetailedReport;
            private readonly List<DeviceExecutionReportModel> _deviceExecutionReport;
            private readonly DeviceManagerReportModel _deviceManagerReport;

            internal Reporting(GsmDevice mainDevices, List<GsmDevice> devices, List<DeviceDiscoveryItem> discoveryItems, List<DeviceReportModel> deviceReport, List<DeviceDetailedReportModel> deviceDetailedReport, List<DeviceExecutionReportModel> deviceExecutionReport, DeviceManagerReportModel deviceManagerReport)
            { this._mainDevices = mainDevices; this._devices = devices; this._discoveryItems = discoveryItems; this._deviceReport = deviceReport; this._deviceDetailedReport = deviceDetailedReport; this._deviceExecutionReport = deviceExecutionReport; this._deviceManagerReport = deviceManagerReport; }

            internal void DeviceManagerReportGet()
            {

            }
        }
    }
}

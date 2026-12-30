
using System.Collections.Generic;
using GsmDevice = GSM.Core.Source.Device.Device;
using GsmFileManager = GSM.Core.Source.FileManager.FileManager;

namespace GSM.Core.Source.DeviceManager
{
    /// <summary>
    /// Manages the lifecycle and collection of modem devices.
    /// </summary>
    public partial class DeviceManager
    {
        public bool IsReady => this._isReady;

        /// <summary>
        /// Initializes the DeviceManager and its owned resources.
        /// </summary>
        public DeviceManager()
        {
            this._fileManager = new GsmFileManager();
            this._devices = new List<GsmDevice>();
            this._discoveryItems = new List<DeviceDiscoveryItem>();
            this._deviceReport = new List<DeviceReportModel>();
            this._deviceDetailedReport = new List<DeviceDetailedReportModel>();
            this._deviceExecutionReport = new List<DeviceExecutionReportModel>();
            this._deviceManagerReport = new DeviceManagerReportModel();
            if (this._fileManager.IsReady)
            {
                this._mainDevice = new GsmDevice(this._fileManager, GsmDevice.DEVICE_DLL_MODE.MAIN);
                if (this._mainDevice.ErrorCode != GsmDevice.ERROR_CODE.NO_ERROR) { this._mainDevice.Dispose(); this._mainDevice = null; }
                else
                {
                    this._discovery = new Discovery(this._fileManager, this._mainDevice, this._devices, this._discoveryItems);
                    this._operations = new Operations(this._devices);
                    this._reporting = new Reporting(this._mainDevice, this._devices, this._discoveryItems, this._deviceReport, this._deviceDetailedReport, this._deviceExecutionReport, this._deviceManagerReport);
                    this._isReady = true;
                }
            }
            else
                this._mainDevice = null;
        }
    }
}

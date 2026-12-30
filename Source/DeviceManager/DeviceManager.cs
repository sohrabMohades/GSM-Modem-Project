
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GsmDevice = GSM.Core.Source.Device.Device;
using GsmFileManager = GSM.Core.Source.FileManager.FileManager;
using GSM.Core.Source.Common;

namespace GSM.Core.Source.DeviceManager
{
    /// <summary>
    /// Manages the lifecycle and collection of modem devices.
    /// </summary>
    public partial class DeviceManager
    {
        public bool IsReady => this._isReady;
        /// <summary>
        /// Gets the managed devices as a read-only collection.
        /// </summary>
        internal IReadOnlyList<GsmDevice> Devices => this._devices.AsReadOnly();
        public int DeviceCount => this._mainDevice.DeviceCount;
        public IReadOnlyList<DeviceDiscoveryItem> DiscoveryItems => this._discoveryItems.AsReadOnly();
        public IReadOnlyList<DeviceDiscoveryItem> DiscoveryDuplicateItems => this._discoveryDuplicateItems.AsReadOnly();

        /// <summary>
        /// Initializes the DeviceManager and its owned resources.
        /// </summary>
        public DeviceManager()
        {
            this._fileManager = new GsmFileManager();
            this._devices = new List<GsmDevice>();
            this._discoveryItems = new List<DeviceDiscoveryItem>();
            this._discoveryDuplicateItems = new List<DeviceDiscoveryItem>();
            if (this._fileManager.IsReady)
            {
                this._mainDevice = new GsmDevice(this._fileManager, GsmDevice.DEVICE_DLL_MODE.MAIN);
                if (this._mainDevice.ErrorCode != GsmDevice.ERROR_CODE.NO_ERROR) { this._mainDevice.Dispose(); this._mainDevice = null; }
                else
                {
                    this._discovery = new Discovery(this._fileManager, this._mainDevice, this._devices, this._discoveryItems, this._discoveryDuplicateItems);
                    this._operations = new Operations(this._devices);
                    this._reporting = new Reporting();
                    this._isReady = true;
                }
            }
            else
                this._mainDevice = null;
        }


    }
}

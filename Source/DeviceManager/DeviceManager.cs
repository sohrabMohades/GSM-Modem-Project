
using GsmDevice = GSM.Core.Source.Device.Device;
using GsmFileManager = GSM.Core.Source.FileManager.FileManager;
using System.Collections.Generic;

namespace GSM.Core.Source.DeviceManager
{
    /// <summary>
    /// Manages the lifecycle and collection of modem devices.
    /// </summary>
    public class DeviceManager
    {
        // Shared FileManager instance owned by DeviceManager.
        private readonly GsmFileManager _fileManager;
        // Dedicated Device instance used exclusively for modem discovery.
        private readonly GsmDevice _mainDevice;
        // Collection of managed Device instances.
        private readonly List<GsmDevice> _devices;
        // Indicates whether the DeviceManager has been initialized successfully.
        private bool _isReady = false;

        public bool IsReady => this._isReady;
        /// <summary>
        /// Gets the managed devices as a read-only collection.
        /// </summary>
        public IReadOnlyList<GsmDevice> Devices => this._devices.AsReadOnly();

        /// <summary>
        /// Initializes the DeviceManager and its owned resources.
        /// </summary>
        public DeviceManager()
        {
            this._fileManager = new GsmFileManager();
            this._devices = new List<GsmDevice>();
            if (this._fileManager.IsReady)
            {
                this._mainDevice = new GsmDevice(this._fileManager, GsmDevice.DEVICE_DLL_MODE.MAIN);
                if (this._mainDevice.ErrorCode != GsmDevice.ERROR_CODE.NO_ERROR) { this._mainDevice.Dispose(); this._mainDevice = null; }
                else this._isReady = true;
            }
            else
                this._mainDevice = null;
        }

        /// <summary>
        /// Adds a successfully initialized Device to the managed collection.
        /// </summary>
        private bool DeviceAdd(GsmDevice Device)
        {
            if (!this._isReady || Device == null) return false;
            if (Device.ErrorCode != GsmDevice.ERROR_CODE.NO_ERROR) return false;
            if (this._devices.Contains(Device)) return false;
            this._devices.Add(Device);
            return true;
        }
        /// <summary>
        /// Removes a Device from the managed collection and releases its resources.
        /// </summary>
        private bool DeviceRemove(GsmDevice Device)
        {
            if (Device == null) return false;
            if (!this._devices.Remove(Device)) return false;
            Device.Dispose();
            return true;
        }
    }
}

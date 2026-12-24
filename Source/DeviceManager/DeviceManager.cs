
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
        private readonly GsmDevice _mainDevice;
        // Collection of managed Device instances.
        private readonly List<GsmDevice> _devices;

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
        }
    }
}

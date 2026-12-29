using System.Threading.Tasks;

namespace GSM.Core.Source.DeviceManager
{
    public partial class DeviceManager
    {
        /// <summary>
        /// Initializes operational devices by discovering and identifying connected modems.
        /// </summary>
        public bool DeviceInitialize()
        {
            if (!this._isReady) return false;
            if (this._operations.IsRunning) return false;
            // Clear all existing operational devices.
            if (!this._discovery.DeviceListClear()) return false;
            // Remove any remaining DLL copies.
            if (!this._fileManager.DeleteAll()) return false;
            // Discover connected modems and create operational Device instances.
            return this._discovery.DeviceDiscoveryProcess();
        }

        public bool OperationsStart()
        {
            if (!this._isReady) return false;
            return this._operations.DeviceOperationsStart();
        }

        public async Task<bool> OperationsStopAsync()
        {
            if (!this._isReady) return false;
            return await this._operations.DeviceOperationsStopAsync();
        }
    }
}

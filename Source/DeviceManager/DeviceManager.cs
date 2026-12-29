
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
        public IReadOnlyList<GsmDevice> Devices => this._devices.AsReadOnly();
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
            this._deviceTasks = new Dictionary<GsmDevice, Task>();
            this._discoveryItems = new List<DeviceDiscoveryItem>();
            this._discoveryDuplicateItems = new List<DeviceDiscoveryItem>();
            if (this._fileManager.IsReady)
            {
                this._mainDevice = new GsmDevice(this._fileManager, GsmDevice.DEVICE_DLL_MODE.MAIN);
                if (this._mainDevice.ErrorCode != GsmDevice.ERROR_CODE.NO_ERROR) { this._mainDevice.Dispose(); this._mainDevice = null; }
                else
                {
                    this._discovery = new Discovery(this._fileManager, this._mainDevice, this._devices, this._discoveryItems, this._discoveryDuplicateItems);
                    this._isReady = true;
                }
            }
            else
                this._mainDevice = null;
        }


        /// <summary>
        /// Starts an independent operation task for each managed Device.
        /// </summary>
        public bool DeviceOperationsStart()
        {
            if (!this._isReady || this._devices.Count == 0) return false;
            // Prevent starting duplicate operation tasks.
            if (this._cancellationTokenSource != null || this._deviceTasks.Count > 0) return false;
            this._cancellationTokenSource = new CancellationTokenSource();
            CancellationToken cancellationToken = this._cancellationTokenSource.Token;
            // Start an independent operation loop for each Device.
            foreach (GsmDevice device in this._devices)
            {
                Task task = Task.Run(async () =>
                {
                    while (!cancellationToken.IsCancellationRequested)
                    {
                        await device.DeviceOperationAsync(DeviceOperationTypes.DEVICE_OPERATION.BASIC_OPERATIONS);
                        try
                        {
                            await Task.Delay(DEVICE_TASK_WAIT, cancellationToken);
                        }
                        catch (OperationCanceledException)
                        {
                            break;
                        }

                    }
                });
                this._deviceTasks.Add(device, task);
            }
            return true;
        }
        /// <summary>
        /// Stops all device operation tasks and waits for their completion.
        /// </summary>
        public async Task<bool> DeviceOperationsStopAsync()
        {
            if (this._cancellationTokenSource == null) return false;
            // Request cancellation for all device operation tasks.
            this._cancellationTokenSource.Cancel();
            try
            {
                // Wait for all device tasks to complete.
                await Task.WhenAll(this._deviceTasks.Values);
            }
            finally
            {
                // Release task management resources.
                this._deviceTasks.Clear();
                this._cancellationTokenSource.Dispose();
                this._cancellationTokenSource = null;
            }
            return true;
        }
    }
}

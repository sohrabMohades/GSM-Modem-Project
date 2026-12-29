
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
    public class DeviceManager
    {
        /// <summary>
        /// Defines the result status of a discovered modem.
        /// </summary>
        public enum DEVICE_DETECTION_STATUS
        {
            FAIL = 0,
            IMEI_FAIL = 1,
            OK = 2
        }

        /// <summary>
        /// Stores the identification result of one discovered modem.
        /// </summary>
        public class DeviceDiscoveryItem
        {
            public int DeviceIndex { get; private set; }
            public int DeviceNumber { get; private set; }
            public string IMEI { get; private set; }
            public DEVICE_DETECTION_STATUS Status { get; private set; }
            internal DeviceDiscoveryItem(int DeviceIndex, int DeviceNumber, string IMEI, DEVICE_DETECTION_STATUS Status)
            { this.DeviceIndex = DeviceIndex; this.DeviceNumber = DeviceNumber; this.IMEI = IMEI; this.Status = Status; }
        }

        private bool _isReady = false;                                  // Indicates whether the DeviceManager has been initialized successfully.
        private const int DEVICE_TASK_WAIT = 5000;                      // Delay between consecutive device operation cycles (milliseconds).

        private readonly GsmFileManager _fileManager;                   // Shared FileManager instance owned by DeviceManager.
        private readonly GsmDevice _mainDevice;                         // Dedicated Device instance used exclusively for modem discovery.
        private readonly List<GsmDevice> _devices;                      // Collection of managed Device instances.
        private readonly Dictionary<GsmDevice, Task> _deviceTasks;      // Per-device operation tasks.
        private CancellationTokenSource _cancellationTokenSource;       // Cancellation source for device operation tasks.
        private List<DeviceDiscoveryItem> _discoveryItems;
        private List<DeviceDiscoveryItem> _discoveryDuplicateItems;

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
                else this._isReady = true;
            }
            else
                this._mainDevice = null;
        }

        /// <summary>
        /// Initializes operational devices by discovering and identifying connected modems.
        /// </summary>
        public bool DeviceInitialize()
        {
            if (!this._isReady) return false;
            if (this._cancellationTokenSource != null) return false;
            // Clear all existing operational devices.
            if (!this.DeviceListClear()) return false;
            // Remove any remaining DLL copies.
            if (!this._fileManager.DeleteAll()) return false;
            // Discover connected modems and create operational Device instances.
            return this.DeviceDiscoveryProcess();
        }
        /// <summary>
        /// Removes all operational devices and releases their resources.
        /// </summary>
        private bool DeviceListClear()
        {
            this._discoveryItems = new List<DeviceDiscoveryItem>();
            this._discoveryDuplicateItems = new List<DeviceDiscoveryItem>();
            while (this._devices.Count > 0) if (!this.DeviceRemove(this._devices[0])) return false;
            return true;
        }
        /// <summary>
        /// Processes discovery results and creates operational Device instances.
        /// </summary>
        private bool DeviceDiscoveryProcess()
        {
            bool result = false;
            // Discover connected modems.
            if (!this.DeviceDiscovery(out this._discoveryItems)) return false;
            // Remove modems with duplicated DeviceNumbers.
            this.DeviceDiscoveryDuplicateCheck(this._discoveryItems, this._discoveryDuplicateItems);
            // Create an operational Device for each successfully identified modem.
            foreach (DeviceDiscoveryItem item in _discoveryItems)
            {
                if (this.DeviceCreate(item)) result = true;
            }
            return result;
        }
        /// <summary>
        /// Discovers connected modems and records their identification results.
        /// </summary>
        private bool DeviceDiscovery(out List<DeviceDiscoveryItem> DiscoveryItems)
        {
            DiscoveryItems = new List<DeviceDiscoveryItem>();
            if (!this._isReady) return false;
            // Calculate the supported DeviceIndex range.
            int deviceIndexMin = this._mainDevice.DeviceIndexMin, deviceIndexMax = this._mainDevice.DeviceIndexMax, deviceCount = 0, lastDeviceIndex = 0, deviceNumber;
            string imei;
            DEVICE_DETECTION_STATUS status;
            // Get connected device count.
            if (!this._mainDevice.DeviceCountGet(ref deviceCount)) return false;
            if (deviceCount <= 0) return true;
            lastDeviceIndex = Math.Min(deviceIndexMin + deviceCount - 1, deviceIndexMax);
            // Identify each connected modem.
            for (int deviceIndex = deviceIndexMin; deviceIndex <= lastDeviceIndex; deviceIndex++)
            {
                deviceNumber = -1;
                imei = string.Empty;
                bool result = this._mainDevice.DeviceIdentity(deviceIndex, ref deviceNumber, ref imei);
                if (result) status = DEVICE_DETECTION_STATUS.OK;
                else if (deviceNumber == CommonDefinitions.NUMBER_INVALID) status = DEVICE_DETECTION_STATUS.FAIL;
                else status = DEVICE_DETECTION_STATUS.IMEI_FAIL;
                DiscoveryItems.Add(new DeviceDiscoveryItem(deviceIndex, deviceNumber, imei, status));
            }
            this._mainDevice.DeviceUnselect();
            return true;
        }
        /// <summary>
        /// Removes all discovery items that have duplicated valid DeviceNumbers.
        /// </summary>
        private void DeviceDiscoveryDuplicateCheck(List<DeviceDiscoveryItem> DiscoveryItems, List<DeviceDiscoveryItem> DiscoveryDuplicateItems)
        {
            Dictionary<int, int> deviceNumberCounts = new Dictionary<int, int>();
            // Count occurrences of each valid DeviceNumber.
            foreach (DeviceDiscoveryItem item in DiscoveryItems)
            {
                if (item.DeviceNumber == CommonDefinitions.NUMBER_INVALID) continue;
                if (deviceNumberCounts.ContainsKey(item.DeviceNumber)) deviceNumberCounts[item.DeviceNumber]++;
                else deviceNumberCounts.Add(item.DeviceNumber, 1);
            }
            // Remove all items with duplicated DeviceNumbers.
            DiscoveryDuplicateItems.AddRange(DiscoveryItems.FindAll(item => item.DeviceNumber != CommonDefinitions.NUMBER_INVALID && deviceNumberCounts[item.DeviceNumber] > 1));
            DiscoveryItems.RemoveAll(item => item.DeviceNumber != CommonDefinitions.NUMBER_INVALID && deviceNumberCounts[item.DeviceNumber] > 1);
        }
        /// <summary>
        /// Creates and validates an operational Device from a discovery result.
        /// </summary>
        private bool DeviceCreate(DeviceDiscoveryItem DiscoveryItem)
        {
            bool identityResult = false;
            int deviceNumber = CommonDefinitions.NUMBER_INVALID;
            string imei = CommonDefinitions.STRING_INVALID;
            if (!this._isReady || DiscoveryItem == null) return false;
            if (DiscoveryItem.Status != DEVICE_DETECTION_STATUS.OK && DiscoveryItem.Status != DEVICE_DETECTION_STATUS.IMEI_FAIL) return false;
            // Create a new Device using a dedicated DLL copy.
            GsmDevice device = new GsmDevice(this._fileManager, GsmDevice.DEVICE_DLL_MODE.COPY);
            // Check Device constructor result.
            if (device.ErrorCode != GsmDevice.ERROR_CODE.NO_ERROR) { device.Dispose(); return false; }

            // Identify the modem again using the discovered DeviceIndex.
            identityResult = device.DeviceIdentity(DiscoveryItem.DeviceIndex, ref deviceNumber, ref imei);
            // Verify the DeviceNumber.
            if (deviceNumber != DiscoveryItem.DeviceNumber) { device.Dispose(); return false; }
            // Verify the IMEI only when it was successfully identified during discovery.
            if (deviceNumber == CommonDefinitions.NUMBER_INVALID) { device.Dispose(); return false; }

            // Select the modem using its verified DeviceNumber.
            if (!device.DeviceSelect()) { device.Dispose(); return false; }
            // Add the validated Device to the managed collection.
            if (!this.DeviceAdd(device))
            { device.Dispose(); return false; }
            return true;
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

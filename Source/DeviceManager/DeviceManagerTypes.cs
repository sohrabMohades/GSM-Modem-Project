using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GsmDevice = GSM.Core.Source.Device.Device;
using GsmFileManager = GSM.Core.Source.FileManager.FileManager;

namespace GSM.Core.Source.DeviceManager
{
    public partial class DeviceManager
    {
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

        internal bool _isReady = false;                                             // Indicates whether the DeviceManager has been initialized successfully.
        internal const int DEVICE_TASK_WAIT = 5000;                                 // Delay between consecutive device operation cycles (milliseconds).

        internal readonly GsmFileManager _fileManager;                              // Shared FileManager instance owned by DeviceManager.
        internal readonly GsmDevice _mainDevice;                                    // Dedicated Device instance used exclusively for modem discovery.
        internal readonly List<GsmDevice> _devices;                                 // Collection of managed Device instances.
        internal readonly List<DeviceDiscoveryItem> _discoveryItems;
        internal readonly List<DeviceDiscoveryItem> _discoveryDuplicateItems;
        internal CancellationTokenSource _cancellationTokenSource;         // Cancellation source for device operation tasks.
        internal Dictionary<GsmDevice, Task> _deviceTasks;                          // Per-device operation tasks.

        internal readonly Discovery _discovery;
    }
}

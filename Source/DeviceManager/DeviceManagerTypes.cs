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

        private bool _isReady = false;                                              // Indicates whether the DeviceManager has been initialized successfully.
        internal const int DEVICE_TASK_WAIT = 5000;                                 // Delay between consecutive device operation cycles (milliseconds).

        private readonly GsmFileManager _fileManager;                               // Shared FileManager instance owned by DeviceManager.
        private readonly GsmDevice _mainDevice;                                     // Dedicated Device instance used exclusively for modem discovery.
        private readonly List<GsmDevice> _devices;                                  // Collection of managed Device instances.
        private readonly List<DeviceDiscoveryItem> _discoveryItems;
        private readonly List<DeviceDiscoveryItem> _discoveryDuplicateItems;
        private CancellationTokenSource _cancellationTokenSource;                   // Cancellation source for device operation tasks.
        private readonly Dictionary<GsmDevice, Task> _deviceTasks;                  // Per-device operation tasks.

        internal readonly Discovery _discovery;
    }
}

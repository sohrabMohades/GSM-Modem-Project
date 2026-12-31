using GSM.Core.Source.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using GsmDevice = GSM.Core.Source.Device.Device;

namespace GSM.Core.Source.DeviceManager
{
    public partial class DeviceManager
    {
        internal class Operations
        {
            private class DeviceTask
            {
                internal CancellationTokenSource CancellationTokenSource { get; }
                internal Task Task { get; set; }
                internal DeviceTask() => this.CancellationTokenSource = new CancellationTokenSource();
            }
            
            private readonly object _syncLock = new object();
            private readonly Dictionary<GsmDevice, DeviceTask> _deviceTasks;
            private readonly List<GsmDevice> _devices;                                  // Collection of managed Device instances.

            internal bool IsRunning { get { lock (this._syncLock) return this._deviceTasks.Count > 0; } }

            //private CancellationTokenSource _cancellationTokenSource;                   // Cancellation source for device operation tasks.
            //private readonly Dictionary<GsmDevice, Task> _deviceTasks;                  // Per-device operation tasks.

            public Operations(List<GsmDevice> devices) { this._devices = devices; this._deviceTasks = new Dictionary<GsmDevice, Task>(); }

            /// <summary>
            /// Starts an independent operation task for each managed Device.
            /// </summary>
            internal bool DeviceOperationsStart()
            {
                if (this._devices.Count == 0 || this._cancellationTokenSource != null || this._deviceTasks.Count > 0) return false;
                this._cancellationTokenSource = new CancellationTokenSource();
                CancellationToken cancellationToken = this._cancellationTokenSource.Token;
                // Start an independent operation loop for each Device.
                foreach (GsmDevice device in this._devices)
                {
                    Task task = Task.Run(async () =>
                    {
                        while (!cancellationToken.IsCancellationRequested)
                        {
                            await device.OperationAsync();
                            try { await Task.Delay(DEVICE_TASK_WAIT, cancellationToken); } catch (OperationCanceledException) { break; }
                        }
                    }); this._deviceTasks.Add(device, task);
                }
                return true;
            }

            /// <summary>
            /// Stops all device operation tasks and waits for their completion.
            /// </summary>
            internal async Task<bool> DeviceOperationsStopAsync()
            {
                if (this._cancellationTokenSource == null) return false;
                this._cancellationTokenSource.Cancel();
                try { await Task.WhenAll(this._deviceTasks.Values); }
                finally { this._deviceTasks.Clear(); this._cancellationTokenSource.Dispose(); this._cancellationTokenSource = null; }
                return true;
            }
        }
    }
}

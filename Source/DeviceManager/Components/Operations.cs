
using System;
using System.Collections.Generic;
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
            private readonly List<GsmDevice> _devices;

            internal bool IsRunning { get { lock (this._syncLock) return this._deviceTasks.Count > 0; } }

            public Operations(List<GsmDevice> devices) { this._devices = devices; this._deviceTasks = new Dictionary<GsmDevice, DeviceTask>(); }

            /// <summary>
            /// Starts an independent operation task for each managed Device.
            /// </summary>
            internal bool DeviceOperationsStart()
            {
                bool started = false;
                lock (this._syncLock)
                    foreach (GsmDevice device in this._devices)
                    {
                        if (this._deviceTasks.ContainsKey(device)) continue;
                        this.DeviceTaskStart(device);
                        started = true;
                    }
                return started;
            }
            /// <summary>
            /// Starts an operation task for the specified Device.
            /// </summary>
            internal bool DeviceOperationsStart(int DeviceNumber)
            {
                GsmDevice device = this.DeviceGet(DeviceNumber);
                if (device == null) return false;
                lock (this._syncLock)
                {
                    if (this._deviceTasks.ContainsKey(device)) return false;
                    this.DeviceTaskStart(device);
                    return true;
                }
            }
            /// <summary>
            /// Stops all device operation tasks and waits for their completion.
            /// </summary>
            internal async Task<bool> DeviceOperationsStopAsync()
            {
                Task[] tasks;
                lock (this._syncLock)
                {
                    if (this._deviceTasks.Count == 0) return false;
                    foreach (DeviceTask deviceTask in this._deviceTasks.Values) deviceTask.CancellationTokenSource.Cancel();
                    tasks = new Task[this._deviceTasks.Count];
                    int index = 0;
                    foreach (DeviceTask deviceTask in this._deviceTasks.Values) tasks[index++] = deviceTask.Task;
                }
                await Task.WhenAll(tasks);
                return true;
            }
            /// <summary>
            /// Stops the operation task of the specified Device.
            /// </summary>
            internal async Task<bool> DeviceOperationsStopAsync(int DeviceNumber)
            {
                GsmDevice device = this.DeviceGet(DeviceNumber);
                if (device == null) return false;
                DeviceTask deviceTask;
                lock (this._syncLock)
                {
                    if (!this._deviceTasks.TryGetValue(device, out deviceTask)) return false;
                    deviceTask.CancellationTokenSource.Cancel();
                }
                await deviceTask.Task;
                return true;
            }

            /// <summary>
            /// Creates and registers an independent operation task for a Device.
            /// </summary>
            private void DeviceTaskStart(GsmDevice device)
            {
                DeviceTask deviceTask = new DeviceTask();
                TaskCompletionSource<bool> startGate = new TaskCompletionSource<bool>();
                this._deviceTasks.Add(device, deviceTask);
                try
                {
                    deviceTask.Task = Task.Run(async () => { await startGate.Task; await this.DeviceTaskRun(device, deviceTask); });
                    startGate.SetResult(true);
                }
                catch
                {
                    this._deviceTasks.Remove(device);
                    deviceTask.CancellationTokenSource.Dispose();
                    throw;
                }
            }

            /// <summary>
            /// Executes the periodic operation loop for a Device.
            /// </summary>
            private async Task DeviceTaskRun(GsmDevice device, DeviceTask deviceTask)
            {
                CancellationToken cancellationToken = deviceTask.CancellationTokenSource.Token;
                try
                {
                    while (!cancellationToken.IsCancellationRequested)
                    {
                        await device.OperationAsync();
                        try { await Task.Delay(DEVICE_TASK_WAIT, cancellationToken); }
                        catch (OperationCanceledException) { break; }
                    }
                }
                finally
                {
                    lock (this._syncLock)
                    {
                        DeviceTask currentTask;
                        if (this._deviceTasks.TryGetValue(device, out currentTask) && ReferenceEquals(currentTask, deviceTask)) this._deviceTasks.Remove(device);
                        deviceTask.CancellationTokenSource.Dispose();
                    }
                }
            }

            /// <summary>
            /// Finds a managed Device by its USB DeviceIndex.
            /// </summary>
            private GsmDevice DeviceGet(int DeviceNumber)
            {
                GsmDevice foundDevice = null;
                foreach (GsmDevice device in this._devices)
                {
                    if (device.DeviceNumber != DeviceNumber) continue;
                    if (foundDevice != null) return null;
                    foundDevice = device;
                }
                return foundDevice;
            }
        }
    }
}

using System;
using System.Threading;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        /// <summary>
        /// Manages device operation execution state and timeout tracking.
        /// </summary>
        internal sealed class Execution
        {
            private readonly RuntimeExecution _runtimeExecution;
            private readonly RuntimeStateDevice _runtimeStateDevice;
            private readonly ConfigurationExecution _configurationExecution;
            internal Execution(RuntimeExecution runtimeExecution, RuntimeStateDevice runtimeStateDevice, ConfigurationExecution configurationExecution)
            { this._runtimeExecution = runtimeExecution; this._runtimeStateDevice = runtimeStateDevice; this._configurationExecution = configurationExecution; }
            /// <summary>
            /// Attempts to acquire the device Busy state.
            /// </summary>
            /// <returns>
            /// True if the Busy state was acquired; otherwise, false.
            /// </returns>
            internal bool TrySetBusy() { return Interlocked.CompareExchange(ref this._runtimeStateDevice.Busy, 1, 0) == 0; }
            /// <summary>
            /// Releases the device Busy state.
            /// </summary>
            internal void BusyDeactivate() => Interlocked.Exchange(ref this._runtimeStateDevice.Busy, 0);
            /// <summary>
            /// Starts the device operation timeout counter.
            /// </summary>
            internal void TimeOutStart() => this._runtimeExecution.Timeout.TimeOutCounter = DateTime.Now;
            /// <summary>
            /// Checks whether the configured operation timeout has elapsed.
            /// </summary>
            /// <returns>
            /// True if the timeout has elapsed; otherwise, false.
            /// </returns>
            internal bool TimeOutCheck() => (DateTime.Now - this._runtimeExecution.Timeout.TimeOutCounter).TotalMilliseconds >= this._configurationExecution.TimeoutMaxMs;
        }
    }
}
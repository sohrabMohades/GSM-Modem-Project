using System;
using System.Threading;
using System.Diagnostics;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        /// <summary>
        /// Manages device operation execution state and timeout tracking.
        /// </summary>
        internal sealed class Execution
        {
            private readonly ErrorManager _errorManager;
            private readonly RuntimeExecution _runtimeExecution;
            private readonly RuntimeStateDevice _runtimeStateDevice;
            private readonly ConfigurationExecution _configurationExecution;
            internal Execution(ErrorManager errorManager,RuntimeExecution runtimeExecution, RuntimeStateDevice runtimeStateDevice, ConfigurationExecution configurationExecution)
            { this._errorManager = errorManager; this._runtimeExecution = runtimeExecution; this._runtimeStateDevice = runtimeStateDevice; this._configurationExecution = configurationExecution; }
            /// <summary>
            /// Attempts to acquire the device Busy state.
            /// </summary>
            /// <returns>
            /// True if the Busy state was acquired; otherwise, false.
            /// </returns>
            internal bool TrySetBusy(string FuncName) 
            {
                this._errorManager.ErrorReset();
                if (Interlocked.CompareExchange(ref this._runtimeStateDevice.Busy, 1, 0) == 0) { this._errorManager.ErrorSet(ERROR_CODE.BUSY, FuncName); return false; }
                return true; 
            }
            /// <summary>
            /// Releases the device Busy state.
            /// </summary>
            internal void BusyDeactivate() => Interlocked.Exchange(ref this._runtimeStateDevice.Busy, 0);
            /// <summary>
            /// Starts or restarts the device operation timeout timer.
            /// </summary>
            internal void TimeOutStart() => this._runtimeExecution.Timeout.TimeoutTimer.Restart();
            /// <summary>
            /// Checks whether the configured operation timeout has elapsed.
            /// Stops the timer when the timeout occurs.
            /// </summary>
            /// <returns>
            /// True if the timeout has elapsed; otherwise, false.
            /// </returns>
            internal bool TimeOutCheck()
            {
                if (!this._runtimeExecution.Timeout.TimeoutTimer.IsRunning) return true;
                if (this._runtimeExecution.Timeout.TimeoutTimer.ElapsedMilliseconds < this._configurationExecution.TimeoutMaxMs) return false;
                this._runtimeExecution.Timeout.TimeoutTimer.Stop();
                return true;
            }
        }
    }
}
using System;
using System.Threading;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        internal sealed class Execution
        {
            private readonly RuntimeExecution _runtimeExecution;
            private readonly RuntimeStateDevice _runtimeStateDevice;
            private readonly ConfigurationExecution _configurationExecution;
            internal Execution(RuntimeExecution runtimeExecution, RuntimeStateDevice runtimeStateDevice, ConfigurationExecution configurationExecution)
            { this._runtimeExecution = runtimeExecution; this._runtimeStateDevice = runtimeStateDevice; this._configurationExecution = configurationExecution; }
            internal bool TrySetBusy() { return Interlocked.CompareExchange(ref this._runtimeStateDevice.Busy, 1, 0) == 0; }
            internal void BusyDeactivate() => Interlocked.Exchange(ref this._runtimeStateDevice.Busy, 0);
            internal void TimeOutStart() => this._runtimeExecution.Timeout.TimeOutCounter = DateTime.Now;
            internal bool TimeOutCheck() => (DateTime.Now - this._runtimeExecution.Timeout.TimeOutCounter).TotalMilliseconds >= this._configurationExecution.TimeoutMaxMs;
        }
    }
}
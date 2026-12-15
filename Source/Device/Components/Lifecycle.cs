using System;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        /// <summary>
        /// Manages the device lifecycle, including DLL initialization and resource disposal.
        /// </summary>
        internal sealed class Lifecycle
        {
            private readonly DllWrapper.ManshoorGsmDllWrapper _dllWrapper;
            private readonly ErrorManager _errorManager;
            private readonly Logger _logger;
            private readonly RuntimeStateDevice _runtimeStateDevice;
            private readonly DeviceLifecycle _deviceLifecycle;
            internal Lifecycle(DllWrapper.ManshoorGsmDllWrapper dllWrapper, ErrorManager errorManager, Logger logger, RuntimeStateDevice runtimeStateDevice, DeviceLifecycle deviceLifecycle) { this._dllWrapper = dllWrapper; this._errorManager = errorManager; this._logger = logger; this._runtimeStateDevice = runtimeStateDevice; this._deviceLifecycle = deviceLifecycle; }

            /// <summary>
            /// Checks whether the DLL Wrapper was successfully initialized and loaded.
            /// </summary>
            /// <returns>
            /// True if the DLL Wrapper is ready; otherwise, false.
            /// </returns>
            internal bool DllLoadCheck()
            {
                bool result = false;
                try
                {
                    if (this._dllWrapper.ErrorCode == DllWrapper.ERROR_CODE.NO_ERROR) return result = true;
                    else return result = this._errorManager.ErrorSet(ERROR_CODE.DLL_WRAPPER, $"DllWrapper ErrorCode = {this._dllWrapper.ErrorCode.ToString()} - ErrorMessage = {this._dllWrapper.ErrorMessage}");
                }
                catch (Exception ex) { return result = this._errorManager.ErrorSet(ERROR_CODE.DLL_WRAPPER, $"Device Constructor Error : {ex.Message}", ex); }
            }
            /// <summary>
            /// Sets the initial device status based on the constructor execution result.
            /// </summary>
            /// <param name="Result">Indicates whether device initialization was successful.</param>
            internal void ConstructorStatusSet(bool Result)
            {
                if (Result) this._runtimeStateDevice.Status = STATUS.BASIC_LEVEL;
                else this._runtimeStateDevice.Status = STATUS.INVALID;
            }
            /// <summary>
            /// Releases the resources owned by the device lifecycle.
            /// </summary>
            internal void Dispose()
            {
                if (this._deviceLifecycle._disposed) return;
                if (this._dllWrapper != null) this._dllWrapper.Dispose();
                this._logger.Dispose();
                this._deviceLifecycle._disposed = true;
            }
        }
    }
}

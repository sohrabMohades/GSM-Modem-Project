using System;

namespace GSM.Core.Source.Device
{
    internal partial class Device : IDisposable
    {
        /// <summary>
        /// Manages the device lifecycle, including DLL initialization and resource disposal.
        /// </summary>
        internal sealed class Lifecycle
        {
            private readonly DllWrapper.ManshoorGsmDllWrapper _dllWrapper;
            private readonly FileManager.FileManager _fileManager;
            private readonly ErrorManager _errorManager;
            private readonly Logger _logger;
            private readonly RuntimeStateDevice _runtimeStateDevice;
            private readonly DeviceLifecycle _deviceLifecycle;
            internal Lifecycle(DllWrapper.ManshoorGsmDllWrapper dllWrapper, FileManager.FileManager fileManager, ErrorManager errorManager, Logger logger, RuntimeStateDevice runtimeStateDevice, DeviceLifecycle deviceLifecycle) 
            { this._dllWrapper = dllWrapper;this._fileManager = fileManager; this._errorManager = errorManager; this._logger = logger; this._runtimeStateDevice = runtimeStateDevice; this._deviceLifecycle = deviceLifecycle; }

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
            /// Releases the resources owned by the device lifecycle.
            /// </summary>
            internal void Dispose()
            {
                this._runtimeStateDevice.Status = STATUS.INVALID;
                if (this._deviceLifecycle._disposed) return;
                if (this._dllWrapper != null) this._dllWrapper.Dispose();
                this._logger.Dispose();
                if(this._fileManager != null) this._fileManager.DeleteFile(this._deviceLifecycle._dllFileName);
                this._deviceLifecycle._disposed = true;
            }
        }
    }
}

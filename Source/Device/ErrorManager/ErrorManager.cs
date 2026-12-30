

using System;
using GSM.Core.Source.DllWrapper;

namespace GSM.Core.Source.Device
{
    internal partial class Device : IDisposable
    {
        /// <summary>
        /// Manages Device runtime errors and DLL Wrapper errors.
        /// </summary>
        internal sealed class ErrorManager
        {
            private readonly RuntimeStateError _error;
            private readonly Logger _logger;
            private readonly ManshoorGsmDllWrapper _dllWrapper;
            private readonly ErrorTracer _errorTracer;
            /// <summary>
            /// Initializes a new instance of ErrorManager.
            /// </summary>
            /// <param name="error">Device runtime error state.</param>
            /// <param name="logger">Device logger instance.</param>
            /// <param name="errorTracer">Device error history tracker.</param>
            /// <param name="dllWrapper">DLL Wrapper instance; can be null during initialization.</param>
            internal ErrorManager(RuntimeStateError error, Logger logger, ManshoorGsmDllWrapper dllWrapper, ErrorTracer errorTracer)
            { this._error = error; this._logger = logger; this._dllWrapper = dllWrapper; this._errorTracer = errorTracer; }
            /// <summary>
            /// Clears the current Device runtime error code and message.
            /// Does not reset the DLL Wrapper error state.
            /// </summary>
            internal void ErrorReset() { this._error.ErrorCode = ERROR_CODE.NO_ERROR; this._error.ErrorMessage = string.Empty; }
            /// <summary>
            /// Checks the DLL Wrapper error state.
            /// </summary>
            /// <param name="funcResult">The original operation result.</param>
            /// <returns>
            /// The original result if no Wrapper error exists;
            /// otherwise MAJOR_ERROR.
            /// </returns>
            internal FUNC_RESULT DllWrapperHasError(FUNC_RESULT funcResult = FUNC_RESULT.SUCCESS)
            {
                if (this._dllWrapper == null) { this.DllErrorSet("DLL Wrapper is not initialized."); return FUNC_RESULT.MAJOR_ERROR; }
                string errorMessage;
                try
                {
                    if (this._dllWrapper.ErrorCode == DllWrapper.ERROR_CODE.NO_ERROR) return funcResult;
                    errorMessage = this._dllWrapper.ErrorMessage;
                }
                catch (Exception ex)
                {
                    this.DllErrorSet(ex.Message, ex);
                    return FUNC_RESULT.MAJOR_ERROR;
                }
                this.DllErrorSet(errorMessage);
                return FUNC_RESULT.MAJOR_ERROR;
            }
            /// <summary>
            /// Sets the Device runtime error and records it in the log and error history.
            /// </summary>
            /// <param name="ErrorCode">The error code.</param>
            /// <param name="ErrorMessage">The error description.</param>
            /// <returns>Always returns false.</returns>
            internal bool ErrorSet(ERROR_CODE ErrorCode, string ErrorMessage, Exception exception = null)
            {
                this._error.ErrorCode = ErrorCode;
                this._error.ErrorMessage = ErrorMessage;
                this._logger.LogError(this._errorTracer, this._error.ErrorCode, this._error.ErrorMessage, exception);
                return false;
            }
            /// <summary>
            /// Sets a DLL Wrapper error and records it in the log and error history.
            /// </summary>
            /// <param name="error">The error description.</param>
            /// <param name="exception">The exception associated with the error, if any.</param>
            private void DllErrorSet(string error, Exception exception = null)
            {
                this._error.ErrorCode = ERROR_CODE.DLL_WRAPPER;
                this._error.ErrorMessage = error;
                this._logger.LogError(this._errorTracer, this._error.ErrorCode, this._error.ErrorMessage, exception);
            }
        }
    }
}
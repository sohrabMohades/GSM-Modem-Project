using System;

namespace GSM.Core.Source.Device
{
    internal partial class Device : IDisposable
    {
        /// <summary>
        /// Manages Device status evaluation, status updates, and operational flags.
        /// </summary>
        internal sealed class StateManager
        {
            private readonly ErrorManager _errorManager;
            private readonly RuntimeStateError _runtimeStateError;
            private readonly RuntimeStateDevice _runtimeStateDevice;
            private readonly RuntimeFlags _runtimeFlags;
            private readonly RuntimeInfo _runtimeInfo;
            private readonly ConfigurationSMS _configurationSMS;

            // ================== Constructor ==========================
            /// <summary>
            /// Initializes the StateManager with the Device runtime state.
            /// </summary>
            /// <param name="RuntimeStateDevice">The runtime state owned by the Device.</param>
            internal StateManager(ErrorManager errorManager,RuntimeStateDevice RuntimeStateDevice, RuntimeFlags runtimeFlags, RuntimeInfo runtimeInfo, ConfigurationSMS configurationSMS, RuntimeStateError runtimeStateError)
            { this._errorManager = errorManager; this._runtimeStateDevice = RuntimeStateDevice; this._runtimeFlags = runtimeFlags; this._runtimeInfo = runtimeInfo; this._configurationSMS = configurationSMS; this._runtimeStateError = runtimeStateError; }

            // ================== USB Selection State ==================
            #region USB Selection State
            /// <summary>
            /// Updates the USB selection state based on the result of selection by DeviceIndex.
            /// </summary>
            internal void USBSelectedByIndex(FUNC_RESULT Result) 
            { if (Result == FUNC_RESULT.SUCCESS) this.USBSelectionSet(USB_SELECTION_STATE.INDEX); else this.USBSelectionSet(USB_SELECTION_STATE.FAILED); }
            /// <summary>
            /// Updates the USB selection state based on the result of selection by DeviceNumber.
            /// </summary>
            internal void USBSelectedByDeviceNumber(FUNC_RESULT Result)
            { if (Result == FUNC_RESULT.SUCCESS) this.USBSelectionSet(USB_SELECTION_STATE.DEVICE_NUMBER); else this.USBSelectionSet(USB_SELECTION_STATE.FAILED); }
            /// <summary>
            /// Updates the USB selection state based on the result of the unselection operation.
            /// </summary>
            internal void USBNotSelected(FUNC_RESULT Result)
            { 
                if (Result == FUNC_RESULT.SUCCESS) this.USBSelectionSet(this._runtimeStateDevice.USBSelection == USB_SELECTION_STATE.UNKNOWN ? USB_SELECTION_STATE.UNKNOWN : USB_SELECTION_STATE.NOT_SELECTED);
                else this.USBSelectionSet(USB_SELECTION_STATE.FAILED);
            }
            internal void USBSelectionNotCheck() => this.USBSelectionSet(USB_SELECTION_STATE.UNKNOWN);
            internal USB_SELECTION_STATE USBSelection() => this._runtimeStateDevice.USBSelection;
            /// <summary>
            /// Sets the current USB selection state.
            /// </summary>
            /// <param name="SelectionState">The new USB selection state.</param>
            private void USBSelectionSet(USB_SELECTION_STATE SelectionState) => this._runtimeStateDevice.USBSelection = SelectionState;
            #endregion

            // ================== Refresh State ========================
            #region Refresh State
            internal void RefreshStatusSet(FUNC_RESULT FuncResult)
            {
                this._runtimeInfo.Timestamps.LastRefreshTime = DateTime.Now;
                if (FuncResult == FUNC_RESULT.SUCCESS) 
                { 
                    this._runtimeFlags.Refresh.Status = REFRESH_STATUS.REFRESH_SUCCESS;
                    this._runtimeFlags.Refresh.RefreshFailConsecutive = 0; 
                }
                else 
                { 
                    this._runtimeFlags.Refresh.Status = REFRESH_STATUS.REFRESH_FAIL; 
                    this._runtimeFlags.Refresh.RefreshFailConsecutive++;
                    this._runtimeInfo.Counters.RefreshFailTotal++;
                }
            }
            #endregion

            // ===================== SMS Send ==========================
            #region SMS Send
            internal void SmsSendFlagsUpdate(FUNC_RESULT Result)
            {
                if (Result == FUNC_RESULT.SUCCESS)
                {
                    this._runtimeFlags.Sms.SmsSendFailConsecutive = 0;
                    this._runtimeFlags.Sms.SmsSendSuccessToday++;
                }
                else
                {
                    this._runtimeFlags.Sms.SmsSendFailConsecutive++;
                    this._runtimeInfo.Counters.SmsSendFailTotal++;
                }
                if (this._runtimeFlags.Sms.SmsSendFailConsecutive > this._configurationSMS.SmsSendFailConsecutiveMax)
                {
                    this._runtimeFlags.Refresh.Status = REFRESH_STATUS.REFRESH_NEED;
                }
            }
            #endregion

            // =========== USB Select By Device Number ================
            #region USB Select By Device Number
            internal void USBSelectedByDeviceNumberFlagsUpdate(FUNC_RESULT Result) => 
                this._runtimeFlags.USBInterface.DeviceSelectFailConsecutive = Result == FUNC_RESULT.SUCCESS ? 0 : this._runtimeFlags.USBInterface.DeviceSelectFailConsecutive + 1;
            #endregion

            // ================== Device Status =========================
            #region Device Status
            /// <summary>
            /// Sets the initial device status based on the constructor execution result.
            /// </summary>
            /// <param name="Result">Indicates whether device initialization was successful.</param>
            internal void ConstructorStatusUpdate(bool Result) => this._runtimeStateDevice.Status = Result ? STATUS.BASIC_LEVEL : STATUS.INVALID;
            /// <summary>
            /// Evaluates the current Device runtime conditions and updates its operational status.
            /// </summary>
            internal void StatusUpdate()
            {
                if (this._runtimeStateError.ErrorCode == ERROR_CODE.DLL_WRAPPER) { this._runtimeStateDevice.Status = STATUS.INVALID; return; }
                if (this._runtimeStateError.ErrorCode == ERROR_CODE.DEVICE_NUMBER_MISMATCH) { this._runtimeStateDevice.Status = STATUS.INVALID; return; }
                switch (this._runtimeStateDevice.Status)
                {
                    case STATUS.INVALID:
                        break;
                    case STATUS.BASIC_LEVEL:
                        if (this._runtimeStateDevice.USBSelection == USB_SELECTION_STATE.DEVICE_NUMBER) this._runtimeStateDevice.Status = STATUS.DEVICE_SELECTED;
                        break;
                    case STATUS.DEVICE_SELECTED:
                        if (this._runtimeStateDevice.USBSelection != USB_SELECTION_STATE.DEVICE_NUMBER) { this._runtimeStateDevice.Status = STATUS.DISCONNECTED; break; }
                        if (this._runtimeFlags.Refresh.Status == REFRESH_STATUS.REFRESH_SUCCESS) 
                            if (this._runtimeFlags.Sms.SmsSendFailConsecutive <= this._configurationSMS.SmsSendFailConsecutiveMax) this._runtimeStateDevice.Status = STATUS.READY;
                            else this._runtimeStateDevice.Status = STATUS.SMS_BLOCKED;
                        break;
                    case STATUS.READY:
                        if (this._runtimeStateDevice.USBSelection != USB_SELECTION_STATE.DEVICE_NUMBER) { this._runtimeStateDevice.Status = STATUS.DISCONNECTED; break; }
                        if (this._runtimeFlags.Refresh.Status != REFRESH_STATUS.REFRESH_SUCCESS) this._runtimeStateDevice.Status = STATUS.DEVICE_SELECTED;
                        break;
                    case STATUS.DISCONNECTED:
                        if (this._runtimeStateDevice.USBSelection == USB_SELECTION_STATE.DEVICE_NUMBER) { this._runtimeStateDevice.Status = STATUS.DEVICE_SELECTED; break; }
                        break;
                    case STATUS.SMS_BLOCKED:
                        if (this._runtimeStateDevice.USBSelection != USB_SELECTION_STATE.DEVICE_NUMBER) { this._runtimeStateDevice.Status = STATUS.DISCONNECTED; break; }
                        break;
                }
            }
            /// <summary>
            /// Checks whether the specified Device API is allowed in the current Device status.
            /// </summary>
            /// <param name="FuncName">
            /// The name of the Device API to check.
            /// </param>
            /// <returns>
            /// <see langword="true"/> if the specified API is allowed in the current Device status;
            /// otherwise, <see langword="false"/>.
            /// </returns>
            /// <remarks>
            /// API permissions are defined centrally according to the Device API permission matrix.
            /// The INVALID status and unknown API names are always rejected.
            /// This method does not modify the Device status.
            /// An INTERNAL_STATUS error is recorded when the specified API is rejected.
            /// </remarks>
            internal bool StatusCheck(string FuncName, bool ErrorSet = true)
            {
                bool result = false;
                STATUS status = this._runtimeStateDevice.Status;
                if (status == STATUS.INVALID) result = false;
                else
                    switch (FuncName)
                    {
                        case nameof(Device.DeviceCountGet):
                        case nameof(Device.DeviceSelect):
                            result = (status == STATUS.BASIC_LEVEL || status == STATUS.DISCONNECTED || status == STATUS.DEVICE_SELECTED || status == STATUS.READY || status == STATUS.SMS_BLOCKED); break;

                        case nameof(Device.DeviceNumberChange):
                        case nameof(Device.DeviceIdentity):
                            result = (status == STATUS.BASIC_LEVEL); break;

                        case nameof(Device.DeviceUnselect):
                            result = (status == STATUS.BASIC_LEVEL || status == STATUS.DISCONNECTED || status == STATUS.DEVICE_SELECTED || status == STATUS.READY || status == STATUS.SMS_BLOCKED); break;

                        case nameof(Device.OperationAsync):
                            result = (status == STATUS.DISCONNECTED || status == STATUS.DEVICE_SELECTED || status == STATUS.READY || status == STATUS.SMS_BLOCKED); break;
                            
                        case nameof(Device.DeviceRefresh):
                            result = (status == STATUS.DEVICE_SELECTED || status == STATUS.READY || status == STATUS.SMS_BLOCKED); break;

                        case nameof(Device.SmsSend):
                        case nameof(Device.SmsSendRetry):
                            result = (status == STATUS.READY); break;

                        default:
                            result = false; break;
                    }
                if (!result && ErrorSet) this._errorManager.ErrorSet(ERROR_CODE.INTERNAL_STATUS, FuncName);
                return result;
            }
            #endregion

            // ================== Operational Flags =====================
            #region Operational Flags
            // توابع مدیریت Flags عملیاتی
            #endregion
        }
    }
}
using System;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        /// <summary>
        /// Manages Device status evaluation, status updates, and operational flags.
        /// </summary>
        internal sealed class StateManager
        {
            private readonly RuntimeStateDevice _runtimeStateDevice;
            private readonly RuntimeFlags _runtimeFlags;

            // ================== Constructor ==========================
            /// <summary>
            /// Initializes the StateManager with the Device runtime state.
            /// </summary>
            /// <param name="RuntimeStateDevice">The runtime state owned by the Device.</param>
            internal StateManager(RuntimeStateDevice RuntimeStateDevice, RuntimeFlags runtimeFlags) { this._runtimeStateDevice = RuntimeStateDevice; this._runtimeFlags = runtimeFlags; }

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

            // ================== Refresh State ==================
            #region Refresh State
            internal void RefreshStatusSet(FUNC_RESULT FuncResult)
            {
                if (FuncResult == FUNC_RESULT.SUCCESS) this._runtimeFlags.Refresh.RefreshResult = true;
                else { this._runtimeFlags.Refresh.RefreshResult = false; this._runtimeFlags.Refresh.RefreshFailConsecutive++; }
            }
            #endregion

            // ================== Device Status =========================
            #region Device Status
            // Status Check
            // Status Update
            #endregion

            // ================== Operational Flags =====================
            #region Operational Flags
            // توابع مدیریت Flags عملیاتی
            #endregion
        }
    }
}
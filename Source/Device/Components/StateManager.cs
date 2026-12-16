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
            internal StateManager(RuntimeStateDevice RuntimeStateDevice)
            { this._runtimeStateDevice = RuntimeStateDevice; }

            internal void USBSelectedByIndex()
            {
                this.USBSelectionSet(USB_SELECTION_STATE.SELECTED_BY_INDEX);
            }
            internal void USBSelectedByDeviceNumber()
            {
                this.USBSelectionSet(USB_SELECTION_STATE.SELECTED_BY_DEVICE_NUMBER);
            }
            internal void USBNotSelected()
            {
                this.USBSelectionSet(USB_SELECTION_STATE.NOT_SELECTED);
            }
            private void USBSelectionSet(USB_SELECTION_STATE SelectionState)
            {
                this._runtimeStateDevice.USBSelection = SelectionState;
            }

            // INCOMPLETE
            // Status Check

            // INCOMPLETE
            // Status Update

            // INCOMPLETE
            // Flag Control
        }
    }
}
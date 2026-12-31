using GSM.Core.Source.Common;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GSM.Core.Source.Device
{
    internal partial class Device : IDisposable
    {

        /*
        ================================================================================
        1. DEVICE STATUS DEFINITIONS
        ================================================================================
        INVALID
        -------
        The Device instance is no longer operational. This is a terminal state.

        Causes:
            - DLL_WRAPPER error.
            - Device identity conflict (unexpected DeviceNumber).

        Allowed operations:
            - Dispose.
            - Recreate Device instance.

        No recovery is allowed within the same instance.


        BASIC_LEVEL
        -----------
        The Device instance has been constructed successfully but has not yet been bound to a specific DeviceNumber.

        Purpose:
            - Initial device discovery.
            - Device identification.
            - Initial device selection.

        Allowed operations:
            - DeviceCountGet
            - DeviceIdentity
            - DeviceNumberChange (subject to its own operational requirements)
            - DeviceSelect (after successful identification)


        DISCONNECTED
        ------------
        The Device was previously bound to a specific DeviceNumber but currently does not have a valid USB selection. The Device identity must be preserved.

        Allowed operation:
            - DeviceSelect
            - DeviceUnselect

        DeviceSelect is responsible for attempting to select the previously assigned DeviceNumber and restore the connection.
        DeviceIdentity and selection by DeviceIndex are not allowed. The Device must not be rebound to another physical modem.


        DEVICE_SELECTED
        ---------------
        The Device has been successfully selected and verified using its assigned DeviceNumber.
        The device is selected, but a successful Refresh has not yet established the READY condition.

        Allowed operations:
            - DeviceSelect
            - DeviceUnselect
            - DeviceRefresh

        Normal operational functions must wait until READY.


        READY
        -----
        The Device is selected and its latest Refresh operation completed successfully. Normal device operations are allowed.

        Allowed operations:
            - DeviceSelect
            - DeviceUnselect
            - DeviceRefresh
            - SmsSend
            - Other normal device operations


        SMS_BLOCKED
        -----------
        The Device is connected and selected, but SMS transmission is blocked because the consecutive SMS failure counter exceeded its configured limit.

        Allowed operations:
            - DeviceSelect
            - DeviceUnselect
            - DeviceRefresh
            - Non-SMS Send operations

        SmsSend is prohibited.

        The current StatusUpdate implementation does not define an automatic transition from SMS_BLOCKED to READY. An explicit recovery policy must be agreed before implementing such a transition.

        ================================================================================
        2. STATUS TRANSITION RULES
        ================================================================================
        The Device status is managed exclusively by StateManager.

        Constructor result:
            SUCCESS     -> BASIC_LEVEL
            FAILURE     -> INVALID

        Global rule:
            ERROR_CODE.DLL_WRAPPER -> INVALID

        StatusUpdate evaluates the current status and runtime conditions.

        BASIC_LEVEL:
            USBSelection == DEVICE_NUMBER -> DEVICE_SELECTED

        DEVICE_SELECTED:
            USBSelection != DEVICE_NUMBER -> DISCONNECTED
            USBSelection == DEVICE_NUMBER AND Refresh.Status == REFRESH_SUCCESS AND SmsSendFailConsecutive <= SmsSendFailConsecutiveMax -> READY
            USBSelection == DEVICE_NUMBER AND Refresh.Status == REFRESH_SUCCESS AND SmsSendFailConsecutive > SmsSendFailConsecutiveMax -> SMS_BLOCKED

        READY:
            USBSelection != DEVICE_NUMBER -> DISCONNECTED
            USBSelection == DEVICE_NUMBER AND Refresh.Status != REFRESH_SUCCESS -> DEVICE_SELECTED

        DISCONNECTED:
            USBSelection == DEVICE_NUMBER -> DEVICE_SELECTED

        SMS_BLOCKED:
            USBSelection != DEVICE_NUMBER -> DISCONNECTED

        INVALID:
            No outgoing transition.
            Dispose and recreate the Device instance.

        ================================================================================
        3. STATUS TRANSITION DIAGRAM
        ================================================================================
                            Constructor SUCCESS
                                    |
                                    v
                              BASIC_LEVEL
                                    |
                         USB DEVICE_NUMBER
                                    |
                                    v
             +---------------->DEVICE_SELECTED
             |                 /       \
             |                /         \
             |    USB selection lost    Refresh SUCCESS
             |              /                 |
             |             v                  |
             |       DISCONNECTED             |
             |             |                  |
             |    USB DEVICE_NUMBER           |
             |             |                  |
              -------------+--------------> READY
                                              |
                                 +------------+------------+
                                 |                         |
                         SMS failures <= Max       SMS failures > Max
                                 |                         |
                                 v                         v
                               READY                  SMS_BLOCKED
                                 |                         |
                       Refresh not successful     USB selection lost
                                 |                         |
                                 v                         v
                          DEVICE_SELECTED             DISCONNECTED

        ================================================================================
        4. API EXECUTION PERMISSIONS
        ================================================================================
        API permissions are evaluated according to the Device status.

        API                 INVALID    BASIC   DISCONNECTED   SELECTED   READY   SMS_BLOCKED
        -------------------------------------------------------------------------------------
        DeviceIdentity         N          Y          N             N        N         N
        DeviceNumberChange     N          Y          N             N        N         N
        DeviceCountGet         N          Y          Y             Y        Y         Y
        DeviceSelect           N          Y          Y             Y        Y         Y
        DeviceUnselect         N          N          Y             Y        Y         Y
        DeviceRefresh          N          N          N             Y        Y         Y
        SmsSend                N          N          N             N        Y         N

        ================================================================================
        5. RECOVERY RULES
        ================================================================================
        DISCONNECTED:
            DeviceManager calls DeviceSelect. -> DeviceSelect attempts selection using the stored DeviceNumber. -> Successful selection moves the Device to DEVICE_SELECTED.
            If recovery fails, the Device remains DISCONNECTED

        DEVICE_SELECTED:
            DeviceManager calls DeviceRefresh to complete initialization
            or restore runtime properties.

        READY:
            If Refresh fails, the Device returns to DEVICE_SELECTED
            or DISCONNECTED depending on USB selection state.

        SMS_BLOCKED:
            SmsSend must remain prohibited.
            Refresh may be executed, but the current StatusUpdate logic does not
            automatically clear SMS_BLOCKED.
            Recovery behavior requires a separate decision.

        INVALID:
            Dispose the instance and create a new Device instance.
            Do not attempt to recover the existing instance.

        ================================================================================
        6. IMPORTANT DESIGN CONSTRAINTS
        ================================================================================
        1. USBSelection == DEVICE_NUMBER means that selection by the assigned DeviceNumber has been successfully verified.
        2. DeviceIdentity is an initial identification operation. It must not be used to change the identity of an already-bound Device.
        3. A DeviceNumber mismatch is a critical identity conflict and must invalidate the Device instance.
        4. StatusUpdate is the central status transition mechanism.
        5. StatusCheck is responsible for validating whether an API is allowed in the current status.
        6. StatusUpdate is responsible for evaluating runtime conditions and updating Device.Status.
        7. Status transitions must not be inferred only from API return values. USB selection state and Refresh flags must also be considered.
        8. SMS_BLOCKED recovery semantics must be explicitly defined before implementing automatic transition back to READY.

        ================================================================================
        7. IMPLEMENTATION STATUS
        ================================================================================
        The following items are design requirements and are not yet fully integrated into the public API execution flow:
            - StatusUpdate integration.
            - SMS_BLOCKED recovery policy.
        ================================================================================
        */

        //Device Operation
        internal Task<bool> OperationAsync()
        {
            if (!this._execution.TrySetBusy()) return Task.FromResult(false);
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.OperationAsync), FUNC_TYPE.UNCLASSIFIED);
                if (!this._stateManager.StatusCheck(nameof(this.OperationAsync))) { result = FUNC_RESULT.FAIL; return Task.FromResult(false); }
                switch (this.Status)
                {
                    case STATUS.SMS_BLOCKED:
                    case STATUS.READY:
                        result = FUNC_RESULT.SUCCESS; break;
                    case STATUS.DISCONNECTED:
                        result = this._usbInterface.SelectByDeviceNumber(this._runtime.Properties.USBInterface.DeviceNumber); break;
                    case STATUS.DEVICE_SELECTED:
                        result = this._maintenance.DeviceRefresh(PowerOnAllow: true); break;
                    default:
                        result = FUNC_RESULT.FAIL; break;
                }
            }
            finally
            {
                this._stateManager.StatusUpdate();
                this._logger.FuncEnd(result);
                this._execution.BusyDeactivate();
            }
            return Task.FromResult(this.DeviceIsOperational);
        }
        internal Task<bool> SmsSendRetry(string PhoneNumber, string SmsText, ref List<string> SMSReference)
        {
            if (!this._execution.TrySetBusy()) return Task.FromResult(false);
            int tryTime = 0;
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.SmsSendRetry), FUNC_TYPE.UNCLASSIFIED);
                if (!this._stateManager.StatusCheck(nameof(this.SmsSendRetry))) { result = FUNC_RESULT.FAIL; return Task.FromResult(false); }
                tryTime = this._configuration.SMS.SendTryTimes;
                while (tryTime-- > 0 && result != FUNC_RESULT.SUCCESS && this._runtime.State.Error.ErrorCode != ERROR_CODE.INVALID_INPUT)
                {
                    result = this._smsSend.Send(PhoneNumber, SmsText, ref SMSReference);
                    if (result != FUNC_RESULT.SUCCESS && tryTime > 0) Task.Delay((int)OPERATION_DELAY_MS.LONG).Wait();
                }
                return Task.FromResult(Helper.FuncResult(result));
            }
            finally
            {
                this._stateManager.StatusUpdate();
                this._logger.FuncEnd(result);
                this._execution.BusyDeactivate();
            }
        }

        //Device Count
        internal bool DeviceCountGet() { int deviceCount = CommonDefinitions.NUMBER_INVALID; return this.DeviceCountGet(ref deviceCount); }
        internal bool DeviceCountGet(ref int DeviceCount)
        {
            if (!this._execution.TrySetBusy()) return false;
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.DeviceCountGet), FUNC_TYPE.UNCLASSIFIED);
                if (!this._stateManager.StatusCheck(nameof(this.DeviceCountGet))) { result = FUNC_RESULT.FAIL; return false; }
                result = this._usbInterface.DeviceCount(ref DeviceCount, InternalValueSet: true);
                return Helper.FuncResult(result);
            }
            finally
            {
                this._stateManager.StatusUpdate();
                this._logger.FuncEnd(result, DeviceCount);
                this._execution.BusyDeactivate();
                //------------OperationCompleted Event
            }
        }

        //Device Identity
        internal bool DeviceIdentity(int DeviceIndex)
        {
            int DeviceNumber = CommonDefinitions.NUMBER_INVALID;
            string IMEI = CommonDefinitions.STRING_INVALID;
            return this.DeviceIdentity(DeviceIndex, ref DeviceNumber, ref IMEI);
        }
        internal bool DeviceIdentity(int DeviceIndex, ref int DeviceNumber, ref string IMEI)
        {
            if (!this._execution.TrySetBusy()) return false;
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.DeviceIdentity), FUNC_TYPE.UNCLASSIFIED);
                if (!this._stateManager.StatusCheck(nameof(this.DeviceIdentity))) { result = FUNC_RESULT.FAIL; return false; }
                result = this._maintenance.DeviceIdentity(DeviceIndex, ref DeviceNumber, ref IMEI);
                return Helper.FuncResult(result);
            }
            finally
            {
                this._stateManager.StatusUpdate();
                this._logger.FuncEnd(result, new { DeviceIndex = DeviceIndex, DeviceNumber = DeviceNumber, IMEI = IMEI });
                this._execution.BusyDeactivate();
                //------------OperationCompleted Event
            }
        }

        //-------------------------Incomplete----------------------------------
        //Device Number Change
        internal bool DeviceNumberChange(int DeviceNumberNew)
        {
            if (!this._execution.TrySetBusy()) return false;
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.DeviceNumberChange), FUNC_TYPE.UNCLASSIFIED);
                if (!this._stateManager.StatusCheck(nameof(this.DeviceNumberChange))) { result = FUNC_RESULT.FAIL; return false; }
                result = this._usbInterface.DeviceNumberSet(DeviceNumberNew);
                return Helper.FuncResult(result);
            }
            finally
            {
                this._stateManager.StatusUpdate();
                this._logger.FuncEnd(result, new { DeviceNumberNew = DeviceNumberNew });
                this._execution.BusyDeactivate();
                //------------OperationCompleted Event
            }
        }

        //Device Number Select
        /// <summary>
        /// Selects and verifies the device using its assigned DeviceNumber.
        /// </summary>
        /// <returns>
        /// <see langword="true"/> if the device is successfully selected and verified;
        /// otherwise, <see langword="false"/>.
        /// </returns>
        internal bool DeviceSelect()
        {
            if (!this._execution.TrySetBusy()) return false;
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.DeviceSelect), FUNC_TYPE.UNCLASSIFIED);
                if (!this._stateManager.StatusCheck(nameof(this.DeviceSelect))) { result = FUNC_RESULT.FAIL; return false; }
                result = this._usbInterface.SelectByDeviceNumber(this._runtime.Properties.USBInterface.DeviceNumber);
                return Helper.FuncResult(result);
            }
            finally
            {
                this._stateManager.StatusUpdate();
                this._logger.FuncEnd(result, new { DeviceNumber = this._runtime.Properties.USBInterface.DeviceNumber });
                this._execution.BusyDeactivate();
                //------------OperationCompleted Event
            }
        }

        //Device Index Unselect
        internal bool DeviceUnselect()
        {
            if (!this._execution.TrySetBusy()) return false;
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.DeviceUnselect), FUNC_TYPE.UNCLASSIFIED);
                if (!this._stateManager.StatusCheck(nameof(this.DeviceUnselect))) { result = FUNC_RESULT.FAIL; return false; }
                result = this._usbInterface.DeviceUnselect();
                return Helper.FuncResult(result);
            }
            finally
            {
                this._stateManager.StatusUpdate();
                this._logger.FuncEnd(result, new { DeviceNumber = DeviceNumber });
                this._execution.BusyDeactivate();
                //------------OperationCompleted Event
            }
        }

        //Refresh
        internal bool DeviceRefresh(bool PowerOnAllow = true)
        {
            if (!this._execution.TrySetBusy()) return false;
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.DeviceRefresh), FUNC_TYPE.UNCLASSIFIED);
                if (!this._stateManager.StatusCheck(nameof(this.DeviceRefresh))) { result = FUNC_RESULT.FAIL; return false; }
                result = this._maintenance.DeviceRefresh(PowerOnAllow);
                return Helper.FuncResult(result);
            }
            finally
            {
                this._stateManager.StatusUpdate();
                this._logger.FuncEnd(result, new { DeviceNumber = DeviceNumber });
                this._execution.BusyDeactivate();
                //------------OperationCompleted Event
            }
        }

        //SMS Send
        internal bool SmsSend(string PhoneNumber, string SmsText, ref List<string> SMSReference)
        {
            if (!this._execution.TrySetBusy()) return false;
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.SmsSend), FUNC_TYPE.UNCLASSIFIED);
                if (!this._stateManager.StatusCheck(nameof(this.SmsSend))) { result = FUNC_RESULT.FAIL; return false; }
                result = this._smsSend.Send(PhoneNumber, SmsText, ref SMSReference);
                return Helper.FuncResult(result);
            }
            finally
            {
                this._stateManager.StatusUpdate();
                this._logger.FuncEnd(result, new { DeviceNumber = DeviceNumber });
                this._execution.BusyDeactivate();
                //------------OperationCompleted Event
            }
        }
    }
}

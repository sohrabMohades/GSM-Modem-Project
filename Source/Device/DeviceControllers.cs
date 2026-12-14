using GSM.Core.Source.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        //Device Count
        public bool DeviceCountGet() { int deviceCount = CommonDefinitions.NUMBER_INVALID; return this.DeviceCountGet(ref deviceCount); }
        public bool DeviceCountGet(ref int DeviceCount)
        {
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.DeviceCountGet), FUNC_TYPE.UNCLASSIFIED);
                if (!this._execution.TrySetBusy()) return this._errorManager.ErrorSet(ERROR_CODE.BUSY, nameof(this.DeviceCountGet));
                //------------Status Check
                this._errorManager.ErrorReset();
                result = this._usbInterface.DeviceCount(ref DeviceCount, InternalValueSet: true);
                //------------Flags and Info Updates
                //------------Status Updates
                return Helper.FuncResult(result);
            }
            finally
            {
                this._logger.FuncEnd(result, DeviceCount);
                this._execution.BusyDeactivate();
                //------------OperationCompleted Event
            }
        }

        //Device Identity
        public bool DeviceIdentity(int DeviceIndex)
        {
            int DeviceNumber = CommonDefinitions.NUMBER_INVALID;
            string IMEI = CommonDefinitions.STRING_INVALID;
            return this.DeviceIdentity(DeviceIndex, ref DeviceNumber, ref IMEI);
        }
        public bool DeviceIdentity(int DeviceIndex, ref int DeviceNumber, ref string IMEI)
        {
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.DeviceCountGet), FUNC_TYPE.UNCLASSIFIED);
                if (!this._execution.TrySetBusy()) return this._errorManager.ErrorSet(ERROR_CODE.BUSY, nameof(this.DeviceCountGet));
                //------------Status Check
                this._errorManager.ErrorReset();
                result = this._maintenance.DeviceIdentity(DeviceIndex, ref DeviceNumber, ref IMEI);
                //------------Flags and Info Updates
                //------------Status Updates
                return Helper.FuncResult(result);
            }
            finally
            {
                this._logger.FuncEnd(result, new { DeviceIndex = DeviceIndex, DeviceNumber = DeviceNumber, IMEI = IMEI });
                this._execution.BusyDeactivate();
                //------------OperationCompleted Event
            }
        }

        //Device Number Change
        public bool DeviceNumberChange(int DeviceNumberNew)
        {
            FUNC_RESULT funcResult = FUNC_RESULT.UNKNOWN;
            if (!this.TrySetBusy()) return this.ErrorSet(ERROR_CODE.BUSY, nameof(this.DeviceNumberChange));
            try
            {
                if (!this.InternalStatusCheck(STATUS.BASIC_LEVEL, nameof(this.DeviceNumberChange))) return this.ErrorSet(ERROR_CODE.INTERNAL_STATUS, nameof(this.DeviceNumberChange));
                this.ErrorReset();
                //funcResult = this.DeviceNumberChangeComplexWorkflow(DeviceIndex, DeviceNumberNew);
                ////////_runtimeFlags Updates
                ////////_runtimeInfo Updates
                this.InternalStatusUpdate();
                return this.FuncResult(funcResult);
            }
            finally
            {
                this.DeviceBusyDeactive();
                //this.OnOperationCompleted(DEVICE_OPERATION.UNKNOWN, funcResult);
            }
        }
        //End : Device Number Change

        //Device Index Unselect
        public bool DeviceUnselect()
        {
            FUNC_RESULT funcResult = FUNC_RESULT.UNKNOWN;
            if (!this.TrySetBusy()) return this.ErrorSet(ERROR_CODE.BUSY, nameof(this.DeviceUnselect));
            try
            {
                if (!this.InternalStatusCheck(STATUS.BASIC_LEVEL, nameof(this.DeviceUnselect))) return this.ErrorSet(ERROR_CODE.INTERNAL_STATUS, nameof(this.DeviceUnselect));
                this.ErrorReset();
                funcResult = this.DeviceUnselectComplexWorkflow();
                ////////_runtimeFlags Updates
                ////////_runtimeInfo Updates
                this.InternalStatusUpdate();
                return this.FuncResult(funcResult);
            }
            finally
            {
                this.DeviceBusyDeactive();
                //this.OnOperationCompleted(DEVICE_OPERATION.UNKNOWN, funcResult);
            }
        }
        //End : Device Index Unselect
        
        //Refresh
        public bool DeviceRefresh()
        {
            return this.DeviceRefresh(true);
        }
        public bool DeviceRefresh(bool PowerRestartAllow)
        {
            FUNC_RESULT funcResult = FUNC_RESULT.UNKNOWN;
            if (!this.TrySetBusy()) return this.ErrorSet(ERROR_CODE.BUSY, nameof(this.DeviceRefresh));
            try
            {
                if (!this.InternalStatusCheck(STATUS.SINGLE_DEVICE, nameof(this.DeviceRefresh))) return this.ErrorSet(ERROR_CODE.INTERNAL_STATUS, nameof(this.DeviceRefresh));
                funcResult = this.DeviceRefreshComplexWorkFlow(PowerRestartAllow);
                ////////_runtimeFlags Updates
                ////////_runtimeInfo Updates
                this.InternalStatusUpdate();
                return this.FuncResult(funcResult);
            }
            finally
            {
                this.DeviceBusyDeactive();
                //this.OnOperationCompleted(DEVICE_OPERATION.UNKNOWN, funcResult);
            }
        }
        //End : Refresh

        //SMS Send
        public bool SmsSend(string PhoneNumber, string SmsText, ref List<string> SMSReference)
        {
            FUNC_RESULT funcResult = FUNC_RESULT.UNKNOWN;
            if (!this.TrySetBusy()) return this.ErrorSet(ERROR_CODE.BUSY, nameof(this.SmsSend));
            try
            {
                if (!this.InternalStatusCheck(STATUS.SINGLE_DEVICE, nameof(this.SmsSend))) return this.ErrorSet(ERROR_CODE.INTERNAL_STATUS, nameof(this.SmsSend));
                SmsSendData smsSendData = null;
                funcResult = this.SmsSendDataInitial(ref smsSendData, PhoneNumber, SmsText);
                if (funcResult == FUNC_RESULT.SUCCESS) funcResult = this.SendConfigurationSetComplexWorkflow(CommonDefinitions.SMS_CHAR_MODE.UCS2, CommonDefinitions.SMS_TYPE.PERSIAN);
                if (funcResult == FUNC_RESULT.SUCCESS) funcResult = this.SMSSendWorkflow(smsSendData, ref SMSReference);
                ////////_runtimeFlags Updates
                ////////_runtimeInfo Updates
                this.InternalStatusUpdate();
                return this.FuncResult(funcResult);
            }
            finally
            {
                this.DeviceBusyDeactive();
                //this.OnOperationCompleted(DEVICE_OPERATION.UNKNOWN, funcResult);
            }
        }
        //SMS Send

        //Helper
        private bool FuncResult(FUNC_RESULT funcResult)
        {
            if (funcResult == FUNC_RESULT.SUCCESS) return true;
            else return false;
        }
        //Helper
    }
}

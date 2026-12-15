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

        //-------------------------Incomplete----------------------------------
        //Device Number Change
        public bool DeviceNumberChange(int DeviceNumberNew)
        {
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.DeviceCountGet), FUNC_TYPE.UNCLASSIFIED);
                if (!this._execution.TrySetBusy()) return this._errorManager.ErrorSet(ERROR_CODE.BUSY, nameof(this.DeviceCountGet));
                //------------Status Check
                this._errorManager.ErrorReset();
                result = this._usbInterface.DeviceNumberSet(DeviceNumber);
                //------------Flags and Info Updates
                //------------Status Updates
                return Helper.FuncResult(result);
            }
            finally
            {
                this._logger.FuncEnd(result, new {DeviceNumber = DeviceNumber});
                this._execution.BusyDeactivate();
                //------------OperationCompleted Event
            }
        }

        //Device Index Unselect
        public bool DeviceUnselect()
        {
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.DeviceCountGet), FUNC_TYPE.UNCLASSIFIED);
                if (!this._execution.TrySetBusy()) return this._errorManager.ErrorSet(ERROR_CODE.BUSY, nameof(this.DeviceCountGet));
                //------------Status Check
                this._errorManager.ErrorReset();
                result = this._usbInterface.DeviceUnselect();
                //------------Flags and Info Updates
                //------------Status Updates
                return Helper.FuncResult(result);
            }
            finally
            {
                this._logger.FuncEnd(result, new { DeviceNumber = DeviceNumber });
                this._execution.BusyDeactivate();
                //------------OperationCompleted Event
            }
        }

        //Refresh
        public bool DeviceRefresh(bool PowerOnAllow = true)
        {
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.DeviceCountGet), FUNC_TYPE.UNCLASSIFIED);
                if (!this._execution.TrySetBusy()) return this._errorManager.ErrorSet(ERROR_CODE.BUSY, nameof(this.DeviceCountGet));
                //------------Status Check
                this._errorManager.ErrorReset();
                result = this._maintenance.DeviceRefresh(PowerOnAllow);
                //------------Flags and Info Updates
                //------------Status Updates
                return Helper.FuncResult(result);
            }
            finally
            {
                this._logger.FuncEnd(result, new { DeviceNumber = DeviceNumber });
                this._execution.BusyDeactivate();
                //------------OperationCompleted Event
            }
        }

        //SMS Send
        public bool SmsSend(string PhoneNumber, string SmsText, ref List<string> SMSReference)
        {
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.DeviceCountGet), FUNC_TYPE.UNCLASSIFIED);
                if (!this._execution.TrySetBusy()) return this._errorManager.ErrorSet(ERROR_CODE.BUSY, nameof(this.DeviceCountGet));
                //------------Status Check
                this._errorManager.ErrorReset();
                result = this._smsSend.Send(PhoneNumber, SmsText, ref SMSReference);
                //------------Flags and Info Updates
                //------------Status Updates
                return Helper.FuncResult(result);
            }
            finally
            {
                this._logger.FuncEnd(result, new { DeviceNumber = DeviceNumber });
                this._execution.BusyDeactivate();
                //------------OperationCompleted Event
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

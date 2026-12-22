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
            if (!this._execution.TrySetBusy()) return this._errorManager.ErrorSet(ERROR_CODE.BUSY, nameof(this.DeviceCountGet));
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.DeviceCountGet), FUNC_TYPE.UNCLASSIFIED);
                this._errorManager.ErrorReset();
                result = this._usbInterface.DeviceCount(ref DeviceCount, InternalValueSet: true);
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
            if (!this._execution.TrySetBusy()) return this._errorManager.ErrorSet(ERROR_CODE.BUSY, nameof(this.DeviceIdentity));
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.DeviceIdentity), FUNC_TYPE.UNCLASSIFIED);
                this._errorManager.ErrorReset();
                result = this._maintenance.DeviceIdentity(DeviceIndex, ref DeviceNumber, ref IMEI);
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
            if (!this._execution.TrySetBusy()) return this._errorManager.ErrorSet(ERROR_CODE.BUSY, nameof(this.DeviceNumberChange));
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.DeviceNumberChange), FUNC_TYPE.UNCLASSIFIED);
                this._errorManager.ErrorReset();
                result = this._usbInterface.DeviceNumberSet(DeviceNumberNew);
                return Helper.FuncResult(result);
            }
            finally
            {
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
        public bool DeviceSelect() => this.DeviceSelect(this._runtime.Properties.USBInterface.DeviceNumber);
        public bool DeviceSelect(int DeviceNumber)
        {
            if (!this._execution.TrySetBusy()) return this._errorManager.ErrorSet(ERROR_CODE.BUSY, nameof(this.DeviceSelect));
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.DeviceSelect), FUNC_TYPE.UNCLASSIFIED);
                this._errorManager.ErrorReset();
                result = this._usbInterface.SelectByDeviceNumber(DeviceNumber);
                return Helper.FuncResult(result);
            }
            finally
            {
                this._logger.FuncEnd(result, new { DeviceNumber = DeviceNumber});
                this._execution.BusyDeactivate();
                //------------OperationCompleted Event
            }
        }

        //Device Index Unselect
        public bool DeviceUnselect()
        {
            if (!this._execution.TrySetBusy()) return this._errorManager.ErrorSet(ERROR_CODE.BUSY, nameof(this.DeviceUnselect));
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.DeviceUnselect), FUNC_TYPE.UNCLASSIFIED);
                this._errorManager.ErrorReset();
                result = this._usbInterface.DeviceUnselect();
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
            if (!this._execution.TrySetBusy()) return this._errorManager.ErrorSet(ERROR_CODE.BUSY, nameof(this.DeviceRefresh));
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.DeviceRefresh), FUNC_TYPE.UNCLASSIFIED);
                this._errorManager.ErrorReset();
                result = this._maintenance.DeviceRefresh(PowerOnAllow);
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
            if (!this._execution.TrySetBusy()) return this._errorManager.ErrorSet(ERROR_CODE.BUSY, nameof(this.SmsSend));
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.SmsSend), FUNC_TYPE.UNCLASSIFIED);
                this._errorManager.ErrorReset();
                result = this._smsSend.Send(PhoneNumber, SmsText, ref SMSReference);
                return Helper.FuncResult(result);
            }
            finally
            {
                this._logger.FuncEnd(result, new { DeviceNumber = DeviceNumber });
                this._execution.BusyDeactivate();
                //------------OperationCompleted Event
            }
        }
    }
}

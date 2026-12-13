using GSM.Core.Source.Common;
using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {


        //Refresh
        private FUNC_RESULT DeviceRefreshComplexWorkFlow(bool PowerOnAllow)
        {
            bool MajorErrorStop = true, power = true, powerCheck = true, internalValueSet = true;
            REFRESH_RESULT refreshResult = REFRESH_RESULT.UNKNOWN_ERROR;
            refreshResult = this.DeviceRefreshComplexWorkFlowHelper(MajorErrorStop);
            if (refreshResult == REFRESH_RESULT.POWER_OFF_AND_RESTART && PowerOnAllow) 
                if (this.GSMPowerSetWorkflow(power, powerCheck, internalValueSet) == FUNC_RESULT.SUCCESS) refreshResult = this.DeviceRefreshComplexWorkFlowHelper(true);
            return this.DeviceRefreshComplexWorkFlowCheck(refreshResult);
        }
        private FUNC_RESULT DeviceRefreshComplexWorkFlowCheck(REFRESH_RESULT RefreshResult)
        {
            if (RefreshResult == REFRESH_RESULT.SUCCEED) return FUNC_RESULT.SUCCESS;
            else if (RefreshResult == REFRESH_RESULT.POWER_OFF_AND_RESTART || RefreshResult == REFRESH_RESULT.SIM_NOT_READY) return FUNC_RESULT.FAIL;
            else return FUNC_RESULT.MAJOR_ERROR;
        }
        private REFRESH_RESULT DeviceRefreshComplexWorkFlowHelper(bool ErrorStop = true , bool InternalValueSet = true)
        {
            bool tempBool = false;
            int tempInt = CommonDefinitions.NUMBER_INVALID;
            string tempStr = CommonDefinitions.STRING_INVALID;
            CommonDefinitions.SIM_STATUS tempSimStatus = CommonDefinitions.SIM_STATUS.UNKNOWN;
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            REFRESH_RESULT refreshResult = REFRESH_RESULT.SUCCEED;
            
            //Device Selection check
            result = this.DeviceNumberGetWorkflow(ref tempInt, false);
            if (result == FUNC_RESULT.MAJOR_ERROR) return REFRESH_RESULT.DEVICE_NOT_SELECT;
            if (result != FUNC_RESULT.SUCCESS)
            {
                result = this.DeviceSelectByDeviceNumberWorkflow(this._runtime.Properties.USBInterface.DeviceNumber, true, false);
                if (result != FUNC_RESULT.SUCCESS) return REFRESH_RESULT.DEVICE_NOT_SELECT;
            }
            else if (tempInt != this._runtime.Properties.USBInterface.DeviceNumber) return REFRESH_RESULT.DEVICE_NUMBER_CHANGED;
            //End : Device Selection check

            //Reset internal value
            this.InternalValueReset();
            //End : Reset internal value
            
            //Hardware Check
            //Power ON Check
            result = this.GSMPowerGetWorkflow(ref tempBool, InternalValueSet);
            refreshResult = this.DeviceRefreshComplexWorkFlowHelperCheck(result, refreshResult, REFRESH_RESULT.POWER_OFF_AND_RESTART);
            if ((result == FUNC_RESULT.FAIL && ErrorStop) || result == FUNC_RESULT.MAJOR_ERROR) return refreshResult;
            //End : Power ON Check
            //GSM Is Ready
            result = this.GSMIsConnectWorkflow(ref tempBool, InternalValueSet);
            refreshResult = this.DeviceRefreshComplexWorkFlowHelperCheck(result, refreshResult);
            //End : GSM Is Ready
            //End : Hardware Check

            //Hardware Data Get
            //IMEI Get
            result = this.IMEIGetWorkflow(ref tempStr, InternalValueSet);
            refreshResult = this.DeviceRefreshComplexWorkFlowHelperCheck(result, refreshResult, REFRESH_RESULT.POWER_OFF_AND_RESTART);
            if ((result == FUNC_RESULT.FAIL && ErrorStop) || result == FUNC_RESULT.MAJOR_ERROR) return refreshResult;
            //End : IMEI Get
            //Software Version Get
            result = this.SoftwareVersionGetWorkflow(ref tempStr, true);
            refreshResult = this.DeviceRefreshComplexWorkFlowHelperCheck(result, refreshResult);
            //End : Software Version Get
            //Device Information Get
            result = this.HardwareModelGetWorkflow(ref tempStr, true);
            refreshResult = this.DeviceRefreshComplexWorkFlowHelperCheck(result, refreshResult);
            //End : Device Information Get
            //End : Hardware Data Get

            //SIM Data
            //SIM ID Get
            result = this.SimIDGetWorkflow(ref tempStr, true);
            refreshResult = this.DeviceRefreshComplexWorkFlowHelperCheck(result, refreshResult, REFRESH_RESULT.POWER_OFF_AND_RESTART);
            if ((result == FUNC_RESULT.FAIL && ErrorStop) || result == FUNC_RESULT.MAJOR_ERROR) return refreshResult;
            //End : SIM ID Get
            //SIM Status Get
            result = this.SimStatusGetWorkflow(ref tempSimStatus, true);
            refreshResult = this.DeviceRefreshComplexWorkFlowHelperCheck(result, refreshResult, REFRESH_RESULT.SIM_NOT_READY);
            if ((result == FUNC_RESULT.FAIL && ErrorStop) || result == FUNC_RESULT.MAJOR_ERROR) return refreshResult;
            //End : SIM Status Get
            //National Mobile ID Get
            result = this.NationalMobileIDGetWorkflow(ref tempStr, true);
            refreshResult = this.DeviceRefreshComplexWorkFlowHelperCheck(result, refreshResult);
            //End : National Mobile ID Get
            //End : SIM Data

            //Network Data
            //Signal Get
            result = this.SignalGetWorkflow(ref tempInt, true);
            refreshResult = this.DeviceRefreshComplexWorkFlowHelperCheck(result, refreshResult, REFRESH_RESULT.POWER_OFF_AND_RESTART);
            if ((result == FUNC_RESULT.FAIL && ErrorStop) || result == FUNC_RESULT.MAJOR_ERROR) return refreshResult;
            //End : Signal Get
            //Network Name Get
            result = this.NetworkNameGetWorkflow(ref tempStr, true);
            refreshResult = this.DeviceRefreshComplexWorkFlowHelperCheck(result, refreshResult, REFRESH_RESULT.POWER_OFF_AND_RESTART);
            if ((result == FUNC_RESULT.FAIL && ErrorStop) || result == FUNC_RESULT.MAJOR_ERROR) return refreshResult;
            //End : Network Name Get
            //SMS Center Get
            result = this.SMSCenterGetWorkflow(ref tempStr, true);
            refreshResult = this.DeviceRefreshComplexWorkFlowHelperCheck(result, refreshResult);
            //GSM DateTime Get -> GSMDateTime NOT important so NOT allow change Refresh Result, only update
            result = this.GSMDateTimeGetWorkflow(ref tempStr, true);
            //End : GSM DateTime Get
            //End : Network Data

            return refreshResult;
        }
        private REFRESH_RESULT DeviceRefreshComplexWorkFlowHelperCheck(FUNC_RESULT Result, REFRESH_RESULT RefreshResult)
        {
            //Note : bigger RefreshResult number say Problem is Major from less number, So NEVER Bigger number replace with Smaller number
            if (Result == FUNC_RESULT.SUCCESS || (int)RefreshResult > (int)REFRESH_RESULT.MINOR_ERROR) return RefreshResult;
            else return REFRESH_RESULT.MINOR_ERROR;
        }
        private REFRESH_RESULT DeviceRefreshComplexWorkFlowHelperCheck(FUNC_RESULT Result, REFRESH_RESULT RefreshResult, REFRESH_RESULT RefreshResultNew)
        {
            //Note : bigger RefreshResult number say Problem is Major from less number, So NEVER Bigger number replace with Smaller number
            if (Result == FUNC_RESULT.SUCCESS || (int)RefreshResult > (int)RefreshResultNew) return RefreshResult;
            else return RefreshResultNew;
        }

        //End : Refresh

        //Helper
        private void InternalValueReset()
        {
            this._runtime.Properties.Hardware.IMEI = CommonDefinitions.STRING_INVALID;
            this._runtime.Properties.Hardware.GsmPower = GSM_POWER_STATUS.UNKNOWN;
            this._runtime.Properties.Hardware.GsmConnectionTest = GSM_CONNECTION_STATUS.UNKNOWN;
            this._runtime.Properties.SIM.SIMStatus = CommonDefinitions.SIM_STATUS.UNKNOWN;
            this._runtime.Properties.SIM.MobileNumber = CommonDefinitions.STRING_INVALID;
            this._runtime.Properties.SIM.SIMID = CommonDefinitions.STRING_INVALID;
            this._runtime.Properties.Network.ModemSignal = CommonDefinitions.NUMBER_INVALID;
            this._runtime.Properties.Hardware.SoftwareVersion = CommonDefinitions.STRING_INVALID;
            this._runtime.Properties.Hardware.HardwareModel = CommonDefinitions.STRING_INVALID;
            this._runtime.Properties.Hardware.GsmDateTime = CommonDefinitions.STRING_INVALID;
            this._runtime.Properties.Network.SMSCenter = CommonDefinitions.STRING_INVALID;
            this._runtime.Properties.Network.NetworkName = CommonDefinitions.STRING_INVALID;
            this._runtime.Properties.SIM.NationalMobileID = CommonDefinitions.STRING_INVALID;
            this._runtime.Properties.Inbox.TotalSpace = CommonDefinitions.NUMBER_INVALID;
            this._runtime.Properties.Inbox.SMSNumber = CommonDefinitions.NUMBER_INVALID;
        }
        //End : Helper

    }
}

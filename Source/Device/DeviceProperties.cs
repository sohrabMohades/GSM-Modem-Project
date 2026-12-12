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
        //Hardware Status

        //SIM Property
        //SimID Get
        private FUNC_RESULT SimIDGetWorkflow(ref string SimID, bool InternalValueSet)
        {
            FUNC_RESULT result = this.SimIDGetExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.NORMAL, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref SimID);
            this.XXXSetValue(result, SimID, CommonDefinitions.STRING_INVALID, ref SimID, ref this._runtime.Properties.SIM.SIMID, InternalValueSet);
            return result;
        }
        private FUNC_RESULT SimIDGetExecute(FUNC_RESULT Result, int loopCount, int Delay, ref string SimID)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
            string simID = CommonDefinitions.STRING_INVALID;
            int resultCount = (int)FAIL_LIMIT.NUM_ERROR;
            while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS))
            {
                Thread.Sleep(Delay);
                if (funcResult1 != FUNC_RESULT.SUCCESS) { funcResult1 = this.SimIDGetBase(ref SimID); if (funcResult1 != FUNC_RESULT.SUCCESS && --resultCount <= 0) break; }
                else if (this._configuration.Execution.EnableDoubleReadValidation) funcResult2 = this.SimIDGetBase(ref simID);
                else break;
                if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult1 == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
            }
            return this.XXXExecuteReturn(this._configuration.Execution.EnableDoubleReadValidation, funcResult1, funcResult2, ref SimID, simID, CommonDefinitions.STRING_INVALID);
        }
        private FUNC_RESULT SimIDGetBase(ref string SimID)
        {
            FUNC_RESULT result = this.SimIDGetBaseDll(FUNC_RESULT.SUCCESS, ref SimID);
            result = this.SimIDGetBaseCheck(result, SimID);
            this.XXXBaseSetValue(result, SimID, CommonDefinitions.STRING_INVALID, ref SimID);
            return result;
        }
        private FUNC_RESULT SimIDGetBaseDll(FUNC_RESULT Result, ref string SimID)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            if (this._dllWrapper.SimID(out SimID)) return FUNC_RESULT.SUCCESS;
            if (this.DllWrapperHasError(FUNC_RESULT.SUCCESS) == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
            this.ErrorSet(ERROR_CODE.SIM_ID, "SIM ID = " + SimID); return FUNC_RESULT.FAIL;
        }
        private FUNC_RESULT SimIDGetBaseCheck(FUNC_RESULT Result, string SimID)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            if (SimID.Length < SIM_ID_LEN_MIN || SimID.Length > SIM_ID_LEN_MAX) { this.ErrorSet(ERROR_CODE.SIM_ID, "SIM ID = " + SimID + " , SIM ID Len = " + SimID.Length); return FUNC_RESULT.FAIL; }
            return FUNC_RESULT.SUCCESS;
        }
        //End : SimID Get
        //National Mobile ID Get
        private FUNC_RESULT NationalMobileIDGetWorkflow(ref string NationalMobileID, bool InternalValueSet)
        {
            FUNC_RESULT result = this.NationalMobileIDGetExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.FAST, (int)OPERATION_DELAY_MS.SHORT, ref NationalMobileID);
            this.XXXSetValue(result, NationalMobileID, CommonDefinitions.STRING_INVALID, ref NationalMobileID, ref this._runtime.Properties.SIM.NationalMobileID, InternalValueSet);
            return result;
        }
        private FUNC_RESULT NationalMobileIDGetExecute(FUNC_RESULT Result, int loopCount, int Delay, ref string NationalMobileID)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
            string nationalMobileID = CommonDefinitions.STRING_INVALID;
            int resultCount = (int)FAIL_LIMIT.NUM_ERROR;
            while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS))
            {
                Thread.Sleep(Delay);
                if (funcResult1 != FUNC_RESULT.SUCCESS) { funcResult1 = this.NationalMobileIDGetBase(ref NationalMobileID); if (funcResult1 != FUNC_RESULT.SUCCESS && --resultCount <= 0) break; }
                else if (this._configuration.Execution.EnableDoubleReadValidation) funcResult2 = this.NationalMobileIDGetBase(ref nationalMobileID);
                else break;
                if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult1 == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
            }
            return this.XXXExecuteReturn(this._configuration.Execution.EnableDoubleReadValidation, funcResult1, funcResult2, ref NationalMobileID, nationalMobileID, CommonDefinitions.STRING_INVALID);
        }
        private FUNC_RESULT NationalMobileIDGetBase(ref string NationalMobileID)
        {
            FUNC_RESULT result = this.NationalMobileIDGetBaseDll(FUNC_RESULT.SUCCESS, ref NationalMobileID);
            result = this.NationalMobileIDGetBaseCheck(result, NationalMobileID);
            this.XXXBaseSetValue(result, NationalMobileID, CommonDefinitions.STRING_INVALID, ref NationalMobileID);
            return result;
        }
        private FUNC_RESULT NationalMobileIDGetBaseDll(FUNC_RESULT Result, ref string NationalMobileID)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            if (this._dllWrapper.NationalMobileID(out NationalMobileID)) return FUNC_RESULT.SUCCESS;
            if (this.DllWrapperHasError(FUNC_RESULT.SUCCESS) == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
            this.ErrorSet(ERROR_CODE.NATIONAL_MOBILE_ID, "National Mobile ID = " + NationalMobileID); return FUNC_RESULT.FAIL;
        }
        private FUNC_RESULT NationalMobileIDGetBaseCheck(FUNC_RESULT Result, string NationalMobileID)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            if (NationalMobileID.Length < NATIONAL_MOBILE_ID_LEN_MIN || NationalMobileID.Length > NATIONAL_MOBILE_ID_LEN_MAX)
            { this.ErrorSet(ERROR_CODE.NATIONAL_MOBILE_ID, "National Mobile ID = " + NationalMobileID + " , National Mobile ID Len = " + NationalMobileID.Length); return FUNC_RESULT.FAIL; }
            return FUNC_RESULT.SUCCESS;
        }
        //End : National Mobile ID Get
        //Sim Status Get
        private FUNC_RESULT SimStatusGetWorkflow(ref CommonDefinitions.SIM_STATUS SimStatus, bool InternalValueSet)
        {
            FUNC_RESULT result = this.SimStatusGetExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.FAST, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref SimStatus);
            this.XXXSetValue(result, SimStatus, CommonDefinitions.SIM_STATUS.IDENTITY_ERROR, ref SimStatus, ref this._runtime.Properties.SIM.SIMStatus, InternalValueSet);
            return result;
        }
        private FUNC_RESULT SimStatusGetExecute(FUNC_RESULT Result, int loopCount, int Delay, ref CommonDefinitions.SIM_STATUS SimStatus)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
            CommonDefinitions.SIM_STATUS simStatus = CommonDefinitions.SIM_STATUS.UNKHOWN;
            int resultCount = (int)FAIL_LIMIT.NUM_ERROR;
            while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS))
            {
                Thread.Sleep(Delay);
                if (funcResult1 != FUNC_RESULT.SUCCESS) { funcResult1 = this.SimStatusGetBase(ref SimStatus); if (funcResult1 != FUNC_RESULT.SUCCESS && --resultCount <= 0) break; }
                else if (this._configuration.Execution.EnableDoubleReadValidation) funcResult2 = this.SimStatusGetBase(ref simStatus);
                else break;
                if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult1 == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
            }
            return this.XXXExecuteReturn(this._configuration.Execution.EnableDoubleReadValidation, funcResult1, funcResult2, ref SimStatus, simStatus, CommonDefinitions.SIM_STATUS.IDENTITY_ERROR);
        }
        private FUNC_RESULT SimStatusGetBase(ref CommonDefinitions.SIM_STATUS SimStatus)
        {
            FUNC_RESULT result = this.SimStatusGetBaseDll(FUNC_RESULT.SUCCESS, ref SimStatus);
            result = this.SimStatusGetBaseCheck(result, SimStatus);
            this.XXXBaseSetValue(result, SimStatus, CommonDefinitions.SIM_STATUS.IDENTITY_ERROR, ref SimStatus);
            return result;
        }
        private FUNC_RESULT SimStatusGetBaseDll(FUNC_RESULT Result, ref CommonDefinitions.SIM_STATUS SimStatus)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            if (this._dllWrapper.SimStatus(ref SimStatus)) return FUNC_RESULT.SUCCESS;
            if (this.DllWrapperHasError(FUNC_RESULT.SUCCESS) == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
            this.ErrorSet(ERROR_CODE.SIM_STATUS, "SIM Status = " + SimStatus.ToString()); return FUNC_RESULT.FAIL;
        }
        private FUNC_RESULT SimStatusGetBaseCheck(FUNC_RESULT Result, CommonDefinitions.SIM_STATUS SimStatus)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            if (SimStatus != CommonDefinitions.SIM_STATUS.READY) { this.ErrorSet(ERROR_CODE.SIM_STATUS, "SIM Status = " + SimStatus.ToString()); return FUNC_RESULT.FAIL; }
            return FUNC_RESULT.SUCCESS;
        }
        //End : Sim Status Get
        //SIM Property

        //Network Property
        //Signal Get
        private FUNC_RESULT SignalGetWorkflow(ref int Signal, bool InternalValueSet)
        {
            FUNC_RESULT result = this.SignalGetExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.NETWORK_DATA, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref Signal);
            this.XXXSetValue(result, Signal, CommonDefinitions.NUMBER_INVALID, ref Signal, ref this._runtime.Properties.Network.ModemSignal, InternalValueSet);
            return result;
        }
        private FUNC_RESULT SignalGetExecute(FUNC_RESULT Result, int loopCount, int Delay, ref int Signal)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            FUNC_RESULT funcResult = FUNC_RESULT.UNKNOWN;
            while (loopCount-- > 0 && funcResult != FUNC_RESULT.SUCCESS)
            {
                Thread.Sleep(Delay);
                funcResult = this.SignalGetBase(ref Signal);
                if (funcResult == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
            }
            return funcResult;
        }
        private FUNC_RESULT SignalGetBase(ref int Signal)
        {
            FUNC_RESULT result = this.SignalGetBaseDll(FUNC_RESULT.SUCCESS, ref Signal);
            result = SignalGetBaseCheck(result, Signal);
            this.XXXBaseSetValue(result, Signal, CommonDefinitions.NUMBER_INVALID, ref Signal);
            return result;
        }
        private FUNC_RESULT SignalGetBaseDll(FUNC_RESULT Result, ref int Signal)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            if (this._dllWrapper.ModemSignal(ref Signal)) return FUNC_RESULT.SUCCESS;
            if (this.DllWrapperHasError(FUNC_RESULT.SUCCESS) == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
            this.ErrorSet(ERROR_CODE.GSM_SIGNAL, "Signal = " + Signal.ToString()); return FUNC_RESULT.FAIL;
        }
        private FUNC_RESULT SignalGetBaseCheck(FUNC_RESULT Result, int Signal)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            if (Signal < SIGNAL_MIN || Signal > SIGNAL_MAX || Signal < this._configuration.Network.SignalMinAcceptableValue) { this.ErrorSet(ERROR_CODE.GSM_SIGNAL, "Signal = " + Signal); return FUNC_RESULT.FAIL; }
            return FUNC_RESULT.SUCCESS;
        }
        //End : Siganl Get
        //SMS Center Get
        private FUNC_RESULT SMSCenterGetWorkflow(ref string SMSCenter, bool InternalValueSet)
        {
            FUNC_RESULT result = this.SMSCenterGetExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.NETWORK_DATA, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref SMSCenter);
            this.XXXSetValue(result, SMSCenter, CommonDefinitions.STRING_INVALID, ref SMSCenter, ref this._runtime.Properties.Network.SMSCenter, InternalValueSet);
            return result;
        }
        private FUNC_RESULT SMSCenterGetExecute(FUNC_RESULT Result, int loopCount, int Delay, ref string SmsCenter)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
            string smsCenter = CommonDefinitions.STRING_INVALID;
            int resultCount = (int)FAIL_LIMIT.NUM_ERROR;
            while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS))
            {
                Thread.Sleep(Delay);
                if (funcResult1 != FUNC_RESULT.SUCCESS) { funcResult1 = this.SMSCenterGetBase(ref SmsCenter); if (funcResult1 != FUNC_RESULT.SUCCESS && --resultCount <= 0) break; }
                else if (this._configuration.Execution.EnableDoubleReadValidation) funcResult2 = this.SMSCenterGetBase(ref smsCenter);
                else break;
                if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult1 == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
            }
            return this.XXXExecuteReturn(this._configuration.Execution.EnableDoubleReadValidation, funcResult1, funcResult2, ref SmsCenter, smsCenter, CommonDefinitions.STRING_INVALID);
        }
        private FUNC_RESULT SMSCenterGetBase(ref string SMSCenter)
        {
            FUNC_RESULT result = this.SMSCenterGetBaseDll(FUNC_RESULT.SUCCESS, ref SMSCenter);
            this.XXXBaseSetValue(result, SMSCenter, CommonDefinitions.STRING_INVALID, ref SMSCenter);
            return result;
        }
        private FUNC_RESULT SMSCenterGetBaseDll(FUNC_RESULT Result, ref string SMSCenter)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            if (this._dllWrapper.SmsCenterGet(out SMSCenter)) return FUNC_RESULT.SUCCESS;
            if (this.DllWrapperHasError(FUNC_RESULT.SUCCESS) == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
            this.ErrorSet(ERROR_CODE.SMS_CENTER_GET, "SMS Center = " + SMSCenter); return FUNC_RESULT.FAIL;
        }
        //End : SMS Center Get
        //SMS Center Get
        private FUNC_RESULT SMSCenterSetWorkflow(string SMSCenter, bool SMSCenterCheck, bool InternalValueSet)
        {
            FUNC_RESULT result = this.SMSCenterSetExecute(FUNC_RESULT.SUCCESS, SMSCenter, (int)OPERATION_DELAY_MS.NORMAL_SHORT);
            if (SMSCenterCheck)
            {
                string smsCenter = CommonDefinitions.STRING_INVALID;
                result = this.SMSCenterGetExecute(result, (int)TRY_COUNT.NETWORK_DATA, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref smsCenter);
                if (SMSCenter != smsCenter)  result = FUNC_RESULT.MAJOR_ERROR;
            }
            this.XXXSetValue(result, SMSCenter, CommonDefinitions.STRING_INVALID, ref SMSCenter, ref this._runtime.Properties.Network.SMSCenter, InternalValueSet);
            return result;
        }
        private FUNC_RESULT SMSCenterSetExecute(FUNC_RESULT Result, string SMSCenter, int Delay)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            Thread.Sleep(Delay);
            return this.SMSCenterSetBase(SMSCenter);
        }
        private FUNC_RESULT SMSCenterSetBase(string SMSCenter)
        {
            return this.SMSCenterSetBaseDll(FUNC_RESULT.SUCCESS, SMSCenter);
        }
        private FUNC_RESULT SMSCenterSetBaseDll(FUNC_RESULT Result, string SMSCenter)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            this._dllWrapper.SmsCenterSet(SMSCenter);
            return this.DllWrapperHasError(FUNC_RESULT.SUCCESS);
        }
        //End : SMS Center Set
        //Network Name Get
        private FUNC_RESULT NetworkNameGetWorkflow(ref string NetworkName, bool InternalValueSet)
        {
            FUNC_RESULT result = this.NetworkNameGetExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.NETWORK_DATA, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref NetworkName);
            this.XXXSetValue(result, NetworkName, CommonDefinitions.STRING_INVALID, ref NetworkName, ref this._runtime.Properties.Network.NetworkName, InternalValueSet);
            return result;
        }
        private FUNC_RESULT NetworkNameGetExecute(FUNC_RESULT Result, int loopCount, int Delay, ref string NetworkName)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
            string networkName = CommonDefinitions.STRING_INVALID;
            while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS))
            {
                Thread.Sleep(Delay);
                if (funcResult1 != FUNC_RESULT.SUCCESS) funcResult1 = this.NetworkNameGetBase(ref NetworkName);
                else if (this._configuration.Execution.EnableDoubleReadValidation) funcResult2 = this.NetworkNameGetBase(ref networkName);
                else break;
                if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult1 == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
            }
            return this.XXXExecuteReturn(this._configuration.Execution.EnableDoubleReadValidation, funcResult1, funcResult2, ref NetworkName, networkName, CommonDefinitions.STRING_INVALID);
        }
        private FUNC_RESULT NetworkNameGetBase(ref string NetworkName)
        {
            FUNC_RESULT result = this.NetworkNameGetBaseDll(FUNC_RESULT.SUCCESS, ref NetworkName);
            this.XXXBaseSetValue(result, NetworkName, CommonDefinitions.STRING_INVALID, ref NetworkName);
            return result;
        }
        private FUNC_RESULT NetworkNameGetBaseDll(FUNC_RESULT Result, ref string NetworkName)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            if (this._dllWrapper.SimNetworkGet(out NetworkName)) return FUNC_RESULT.SUCCESS;
            if (this.DllWrapperHasError(FUNC_RESULT.SUCCESS) == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
            this.ErrorSet(ERROR_CODE.NETWORK_NAME_GET, "Network Name = " + NetworkName); return FUNC_RESULT.FAIL;
        }
        //End : Network Name Get
        //Network Name Set
        private FUNC_RESULT NetworkNameSetWorkflow(bool NetworkCheck, bool InternalValueSet)
        {
            string networkName = CommonDefinitions.STRING_INVALID;
            FUNC_RESULT result = this.NetworkNameSetExecute(FUNC_RESULT.SUCCESS, (int)OPERATION_DELAY_MS.NORMAL_SHORT);
            if (NetworkCheck)
            {
                result = this.NetworkNameGetExecute(result, (int)TRY_COUNT.NETWORK_DATA, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref networkName);
                this.XXXSetValue(result, networkName, CommonDefinitions.STRING_INVALID, ref networkName, ref this._runtime.Properties.Network.NetworkName, InternalValueSet);
            }
            return result;
        }
        private FUNC_RESULT NetworkNameSetExecute(FUNC_RESULT Result, int Delay)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            Thread.Sleep(Delay);
            return this.NetworkNameSetBase();
        }
        private FUNC_RESULT NetworkNameSetBase()
        {
            return this.NetworkNameSetBaseDll(FUNC_RESULT.SUCCESS);
        }
        private FUNC_RESULT NetworkNameSetBaseDll(FUNC_RESULT Result)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            this._dllWrapper.SIMNetworkSelect();
            return this.DllWrapperHasError(FUNC_RESULT.SUCCESS);
        }
        //End : Network Name Get
        //Network Property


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
            CommonDefinitions.SIM_STATUS tempSimStatus = CommonDefinitions.SIM_STATUS.UNKHOWN;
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
            this._runtime.Properties.Hardware.GsmIsConnect = GSM_STATUS.UNKNOWN;
            this._runtime.Properties.SIM.SIMStatus = CommonDefinitions.SIM_STATUS.UNKHOWN;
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

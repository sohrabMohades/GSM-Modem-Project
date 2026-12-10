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
        //GSM Power Get
        private FUNC_RESULT GSMPowerGetWorkflow(ref bool Result, bool InternalValueSet)
        {
            GSM_POWER_TYPE resultPower = GSM_POWER_TYPE.UNKNOWN;
            FUNC_RESULT result = this.GSMPowerGetExecute(FUNC_RESULT.SUCCESS, !this._configuration.Buffer.BufferCheck ? (int)TRY_COUNT.POWER : (int)TRY_COUNT.BUFFER_CHECK, (int)OPERATION_DELAY_MS.SHORT, ref resultPower);
            this.XXXSetValue(result, resultPower, GSM_POWER_TYPE.OFF, ref resultPower, ref this._runtime.Properties.Hardware.GsmPower, InternalValueSet);
            Result = this.XXXOutput(resultPower);
            return result;
        }
        private FUNC_RESULT GSMPowerGetExecute(FUNC_RESULT Result, int loopCount, int Delay, ref GSM_POWER_TYPE ResultPower)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            return this.GSMPowerGetExecuteNormal(loopCount, Delay, ref ResultPower);
        }
        private FUNC_RESULT GSMPowerGetExecuteNormal(int loopCount, int Delay, ref GSM_POWER_TYPE ResultPower)
        {
            FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
            GSM_POWER_TYPE resultPower = GSM_POWER_TYPE.UNKNOWN; ResultPower = GSM_POWER_TYPE.UNKNOWN;
            while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS || ResultPower != GSM_POWER_TYPE.ON || resultPower != GSM_POWER_TYPE.ON))
            {
                Thread.Sleep(Delay);
                if (funcResult1 != FUNC_RESULT.SUCCESS || ResultPower != GSM_POWER_TYPE.ON) funcResult1 = this.GSMPowerGetBase(ref ResultPower);
                else if (this._configuration.Execution.PowerONDoubleCheck) funcResult2 = this.GSMPowerGetBase(ref resultPower);
                else break;
                if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult2 == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
            }
            return this.XXXExecuteReturn(this._configuration.Execution.PowerONDoubleCheck, funcResult1, funcResult2, ref ResultPower, resultPower, GSM_POWER_TYPE.FAIL);
        }
        private FUNC_RESULT GSMPowerGetBase(ref GSM_POWER_TYPE ResultPower)
        {
            bool result = false;
            GSM_POWER_TYPE gsmPower = GSM_POWER_TYPE.UNKNOWN;
            FUNC_RESULT funcResult = this.GSMPowerGetBaseDll(FUNC_RESULT.SUCCESS, ref result);
            funcResult = this.GSMPowerGetBaseCheck(funcResult, result, ref gsmPower);
            this.XXXBaseSetValue(funcResult, gsmPower, GSM_POWER_TYPE.FAIL, ref ResultPower);
            return funcResult;
        }
        private FUNC_RESULT GSMPowerGetBaseDll(FUNC_RESULT FuncResult, ref bool Result)
        {
            if (FuncResult != FUNC_RESULT.SUCCESS) return FuncResult;
            Result = this._dllWrapper.GsmPowerGet();
            return this.DllWrapperHasError(FUNC_RESULT.SUCCESS);
        }
        private FUNC_RESULT GSMPowerGetBaseCheck(FUNC_RESULT FuncResult, bool Result, ref GSM_POWER_TYPE GsmPower)
        {
            if (FuncResult != FUNC_RESULT.SUCCESS) { GsmPower = GSM_POWER_TYPE.FAIL; return FuncResult; }
            if (Result) { GsmPower = GSM_POWER_TYPE.ON; return FUNC_RESULT.SUCCESS; }
            else { GsmPower = GSM_POWER_TYPE.OFF; return FUNC_RESULT.FAIL; }
        }

        //End : GSM Power Get
        //GSM Power Set
        private FUNC_RESULT GSMPowerSetWorkflow(bool PowerSet, bool PowerCheck, bool InternalValueSet)
        {
            FUNC_RESULT result = this.GSMPowerSetExecute(FUNC_RESULT.SUCCESS, PowerSet, (int)TRY_COUNT.BUFFER_CHECK, (int)OPERATION_DELAY_MS.SHORT);
            GSM_POWER_TYPE resultBool = this.BoolType(result, PowerSet);
            if (PowerCheck && !this._configuration.Buffer.BufferCheck)
            {
                if (PowerSet) Thread.Sleep((int)OPERATION_DELAY_MS.AFTER_DEVICE_POWER_ON);
                result = this.GSMPowerGetExecute(result, (int)TRY_COUNT.POWER, (int)OPERATION_DELAY_MS.SHORT, ref resultBool);
            }
            this.XXXSetValue(result, resultBool, GSM_POWER_TYPE.OFF, ref resultBool, ref this._runtime.Properties.Hardware.GsmPower, InternalValueSet);
            return result;
        }
        private FUNC_RESULT GSMPowerSetExecute(FUNC_RESULT Result, bool Power, int loopCount, int Delay)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            return this.GSMPowerSetExecuteNormal(Power, Delay);
        }
        private FUNC_RESULT GSMPowerSetExecuteNormal(bool Power, int Delay)
        {
            Thread.Sleep(Delay);
            return this.GSMPowerSetBase(Power);
        }
        private FUNC_RESULT GSMPowerSetBase(bool Power)
        {
            return this.GSMPowerSetBaseDll(FUNC_RESULT.SUCCESS, Power);
        }
        private FUNC_RESULT GSMPowerSetBaseDll(FUNC_RESULT Result, bool Power)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            this._dllWrapper.GsmPowerSet(Power);
            return this.DllWrapperHasError(FUNC_RESULT.SUCCESS);
        }
        //End : GSM Power Set
        //GSM Is Connect
        private FUNC_RESULT GSMIsConnectWorkflow(ref bool Result, bool InternalValueSet)
        {
            GSM_STATUS resultGsmStatus = GSM_STATUS.UNKNOWN;
            FUNC_RESULT result = this.GSMIsConnectExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.FAST, (int)OPERATION_DELAY_MS.SHORT, ref resultGsmStatus);
            this.XXXSetValue(result, resultGsmStatus, GSM_STATUS.OFF, ref resultGsmStatus, ref this._runtime.Properties.Hardware.GsmIsConnect, InternalValueSet);
            Result = this.XXXOutput(resultGsmStatus);
            return result;
        }
        private FUNC_RESULT GSMIsConnectExecute(FUNC_RESULT Result, int loopCount, int Delay, ref GSM_STATUS ResultGsmStatus)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
            GSM_STATUS resultGsmStatus = GSM_STATUS.UNKNOWN; ResultGsmStatus = GSM_STATUS.UNKNOWN;
            while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS || ResultGsmStatus != GSM_STATUS.READY || resultGsmStatus != GSM_STATUS.READY))
            {
                Thread.Sleep(Delay);
                if (funcResult1 != FUNC_RESULT.SUCCESS || ResultGsmStatus != GSM_STATUS.READY) funcResult1 = this.GSMIsConnectBase(ref ResultGsmStatus);
                else if (this._configuration.Execution.EnableDoubleReadValidation) funcResult2 = this.GSMIsConnectBase(ref resultGsmStatus);
                else break;
                if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult2 == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
            }
            return this.XXXExecuteReturn(this._configuration.Execution.EnableDoubleReadValidation, funcResult1, funcResult2, ref ResultGsmStatus, resultGsmStatus, GSM_STATUS.OFF);
        }
        private FUNC_RESULT GSMIsConnectBase(ref GSM_STATUS ResultGsmStatus)
        {
            bool result = false;
            GSM_STATUS resultGsmStatus = GSM_STATUS.UNKNOWN;
            FUNC_RESULT funcResult = this.GSMIsConnectBaseDll(FUNC_RESULT.SUCCESS, ref result);
            funcResult = this.GSMIsConnectBaseCheck(funcResult, result, ref resultGsmStatus);
            this.XXXBaseSetValue(funcResult, resultGsmStatus, GSM_STATUS.OFF, ref ResultGsmStatus);
            return funcResult;
        }
        private FUNC_RESULT GSMIsConnectBaseDll(FUNC_RESULT FuncResult, ref bool Result)
        {
            if (FuncResult != FUNC_RESULT.SUCCESS) return FuncResult;
            Result = this._dllWrapper.GsmIsConnect();
            return this.DllWrapperHasError(FUNC_RESULT.SUCCESS);
        }
        private FUNC_RESULT GSMIsConnectBaseCheck(FUNC_RESULT FuncResult, bool Result, ref GSM_STATUS ResultGsmStatus)
        {
            if (FuncResult != FUNC_RESULT.SUCCESS) { ResultGsmStatus = GSM_STATUS.OFF; return FuncResult; }
            if (Result) { ResultGsmStatus = GSM_STATUS.READY; return FUNC_RESULT.SUCCESS; }
            else { ResultGsmStatus = GSM_STATUS.OFF; return FUNC_RESULT.FAIL; }
        }
        //End : GSM Is Connect
        //End : Hardware Status

        //Hardware Property
        //IMEI Get
        private FUNC_RESULT IMEIGetWorkflow(ref string IMEI, bool InternalValueSet)
        {
            FUNC_RESULT result = this.IMEIGetExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.NORMAL, (int)OPERATION_DELAY_MS.NORMAL_LONG, ref IMEI);
            this.XXXSetValue(result, IMEI, CommonDefinitions.STRING_INVALID, ref IMEI, ref this._runtime.Properties.Hardware.IMEI, InternalValueSet);
            return result;
        }
        private FUNC_RESULT IMEIGetExecute(FUNC_RESULT Result, int loopCount, int Delay, ref string IMEI)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
            string imei = CommonDefinitions.STRING_INVALID;
            int resultCount = (int)FAIL_LIMIT.NUM_ERROR;
            while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS))
            {
                Thread.Sleep(Delay);
                if (funcResult1 != FUNC_RESULT.SUCCESS) { funcResult1 = this.IMEIGetBase(ref IMEI); if (funcResult1 != FUNC_RESULT.SUCCESS && --resultCount <= 0) break; }
                else if (this._configuration.Execution.EnableDoubleReadValidation) funcResult2 = this.IMEIGetBase(ref imei);
                else break;
                if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult2 == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
            }
            return this.XXXExecuteReturn(this._configuration.Execution.EnableDoubleReadValidation, funcResult1, funcResult2, ref IMEI, imei, CommonDefinitions.STRING_INVALID);
        }
        private FUNC_RESULT IMEIGetBase(ref string IMEI)
        {
            FUNC_RESULT result = this.IMEIGetBaseDll(FUNC_RESULT.SUCCESS, ref IMEI);
            result = this.IMEIGetBaseCheck(result, IMEI);
            this.XXXBaseSetValue(result, IMEI, CommonDefinitions.STRING_INVALID, ref IMEI);
            return result;
        }
        private FUNC_RESULT IMEIGetBaseDll(FUNC_RESULT Result, ref string IMEI)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            if (this._dllWrapper.IMEI(out IMEI)) return FUNC_RESULT.SUCCESS;
            if (this.DllWrapperHasError(FUNC_RESULT.SUCCESS) == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
            this.ErrorSet(ERROR_CODE.IMEI, "IMEI = " + IMEI); return FUNC_RESULT.FAIL;
        }
        private FUNC_RESULT IMEIGetBaseCheck(FUNC_RESULT Result, string IMEI)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            if (IMEI.Length < IMEI_LEN_MIN || IMEI.Length > IMEI_LEN_MAX) { this.ErrorSet(ERROR_CODE.IMEI, "IMEI = " + IMEI + " -> Invalid"); return FUNC_RESULT.FAIL; }
            return FUNC_RESULT.SUCCESS;
        }
        //End : IMEI Get
        //Software Version Get
        private FUNC_RESULT SoftwareVersionGetWorkflow(ref string SoftwareVersion, bool InternalValueSet)
        {
            FUNC_RESULT result = this.SoftwareVersionGetExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.FAST, (int)OPERATION_DELAY_MS.SHORT, ref SoftwareVersion);
            this.XXXSetValue(result, SoftwareVersion, CommonDefinitions.STRING_INVALID, ref SoftwareVersion, ref this._runtime.Properties.Hardware.SoftwareVersion, InternalValueSet);
            return result;
        }
        private FUNC_RESULT SoftwareVersionGetExecute(FUNC_RESULT Result, int loopCount, int Delay, ref string SoftwareVersion)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
            string softwareVersion = CommonDefinitions.STRING_INVALID;
            int resultCount = (int)FAIL_LIMIT.NUM_ERROR;
            while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS))
            {
                Thread.Sleep(Delay);
                if (funcResult1 != FUNC_RESULT.SUCCESS) { funcResult1 = this.SoftwareVersionGetBase(ref SoftwareVersion); if (funcResult1 != FUNC_RESULT.SUCCESS && --resultCount <= 0) break; }
                else if (this._configuration.Execution.EnableDoubleReadValidation) funcResult2 = this.SoftwareVersionGetBase(ref softwareVersion);
                else break;
                if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult2 == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
            }
            return this.XXXExecuteReturn(this._configuration.Execution.EnableDoubleReadValidation, funcResult1, funcResult2, ref SoftwareVersion, softwareVersion, CommonDefinitions.STRING_INVALID);
        }
        private FUNC_RESULT SoftwareVersionGetBase(ref string SoftwareVersion)
        {
            FUNC_RESULT result = this.SoftwareVersionGetBaseDll(FUNC_RESULT.SUCCESS, ref SoftwareVersion);
            this.XXXBaseSetValue(result, SoftwareVersion, CommonDefinitions.STRING_INVALID, ref SoftwareVersion);
            return result;
        }
        private FUNC_RESULT SoftwareVersionGetBaseDll(FUNC_RESULT Result, ref string SoftwareVersion)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            if (this._dllWrapper.SoftwareVersion(out SoftwareVersion)) return FUNC_RESULT.SUCCESS;
            if (this.DllWrapperHasError(FUNC_RESULT.SUCCESS) == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
            this.ErrorSet(ERROR_CODE.SOFTWARE_VERSION, "Software Version = " + SoftwareVersion); return FUNC_RESULT.FAIL;
        }
        //End : Software Version Get
        //Device Information Get
        private FUNC_RESULT HardwareModelGetWorkflow(ref string HardwareModel, bool InternalValueSet)
        {
            FUNC_RESULT result = this.HardwareModelGetExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.FAST, (int)OPERATION_DELAY_MS.SHORT, ref HardwareModel);
            this.XXXSetValue(result, HardwareModel, CommonDefinitions.STRING_INVALID, ref HardwareModel, ref this._runtime.Properties.Hardware.HardwareModel, InternalValueSet);
            return result;
        }
        private FUNC_RESULT HardwareModelGetExecute(FUNC_RESULT Result, int loopCount, int Delay, ref string HardwareModel)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
            string hardwareModel = CommonDefinitions.STRING_INVALID;
            int resultCount = (int)FAIL_LIMIT.NUM_ERROR;
            while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS))
            {
                Thread.Sleep(Delay);
                if (funcResult1 != FUNC_RESULT.SUCCESS) { funcResult1 = this.HardwareModelGetBase(ref HardwareModel); if (funcResult1 != FUNC_RESULT.SUCCESS && --resultCount <= 0) break; }
                else if (this._configuration.Execution.EnableDoubleReadValidation) funcResult2 = this.HardwareModelGetBase(ref hardwareModel);
                else break;
                if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult1 == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
            }
            return this.XXXExecuteReturn(this._configuration.Execution.EnableDoubleReadValidation, funcResult1, funcResult2, ref HardwareModel, hardwareModel, CommonDefinitions.STRING_INVALID);
        }
        private FUNC_RESULT HardwareModelGetBase(ref string HardwareModel)
        {
            FUNC_RESULT result = this.HardwareModelGetBaseDll(FUNC_RESULT.SUCCESS, ref HardwareModel);
            this.XXXBaseSetValue(result, HardwareModel, CommonDefinitions.STRING_INVALID, ref HardwareModel);
            return result;
        }
        private FUNC_RESULT HardwareModelGetBaseDll(FUNC_RESULT Result, ref string HardwareModel)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            if (this._dllWrapper.DeviceInfo(out HardwareModel)) return FUNC_RESULT.SUCCESS;
            if (this.DllWrapperHasError(FUNC_RESULT.SUCCESS) == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
            this.ErrorSet(ERROR_CODE.HARDWARE_MODEL, "Hardware Moedel = " + HardwareModel); return FUNC_RESULT.FAIL;
        }
        //End : Device Information Get
        //GSMDateTime Get
        private FUNC_RESULT GSMDateTimeGetWorkflow(ref string GSMDateTime, bool InternalValueSet)
        {
            FUNC_RESULT result = this.GSMDateTimeGetExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.FAST, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref GSMDateTime);
            this.XXXSetValue(result, GSMDateTime, CommonDefinitions.STRING_INVALID, ref GSMDateTime, ref this._runtime.Properties.Hardware.GsmDateTime, InternalValueSet);
            return result;
        }
        private FUNC_RESULT GSMDateTimeGetExecute(FUNC_RESULT Result, int loopCount, int Delay, ref string DateTime)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
            string dateTime = CommonDefinitions.STRING_INVALID;
            int resultCount = (int)FAIL_LIMIT.NUM_ERROR;
            while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS))
            {
                Thread.Sleep(Delay);
                if (funcResult1 != FUNC_RESULT.SUCCESS) { funcResult1 = this.GSMDateTimeGetBase(ref DateTime); if (funcResult1 != FUNC_RESULT.SUCCESS && --resultCount <= 0) break; }
                else if (this._configuration.Execution.EnableDoubleReadValidation) funcResult2 = this.GSMDateTimeGetBase(ref dateTime);
                else break;
                if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult1 == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
            }
            //dateTime2 = dateTime1 + x , because we read new data after delay and time increase
            return this.XXXExecuteReturn(this._configuration.Execution.EnableDoubleReadValidation, funcResult1, funcResult2, ref DateTime, DateTime, CommonDefinitions.STRING_INVALID);
        }
        private FUNC_RESULT GSMDateTimeGetBase(ref string GSMDateTime)
        {
            FUNC_RESULT result = FUNC_RESULT.SUCCESS;
            result = this.GSMDateTimeGetBaseDll(result, ref GSMDateTime);
            this.XXXBaseSetValue(result, GSMDateTime, CommonDefinitions.STRING_INVALID, ref GSMDateTime);
            return result;
        }
        private FUNC_RESULT GSMDateTimeGetBaseDll(FUNC_RESULT Result, ref string GSMDateTime)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            if (this._dllWrapper.GsmDateTimeGet(out GSMDateTime)) return FUNC_RESULT.SUCCESS;
            if (this.DllWrapperHasError(FUNC_RESULT.SUCCESS) == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
            this.ErrorSet(ERROR_CODE.GSM_DATE_TIME_GET, "GSM Date Time = " + GSMDateTime); return FUNC_RESULT.FAIL;
        }
        //End : GSMDateTime Get
        //GSMDateTime Set
        /*
        public bool GSMDateTimeSet()
        {
            //set current date time in persian calender
            return this.GSMDateTimeSet(GSM_Year, GSM_Month, GSM_Day, GSM_Hour, GSM_Minute, GSM_Second, true, true);
        }
        */
        private FUNC_RESULT GSMDateTimeSetWorkflow(int GSM_Year, int GSM_Month, int GSM_Day, int GSM_Hour, int GSM_Minute, int GSM_Second, bool CheckDateTime,
                                                   bool InternalValueSet)
        {
            FUNC_RESULT result = this.GSMDateTimeSetExecute(FUNC_RESULT.SUCCESS, GSM_Year, GSM_Month, GSM_Day, GSM_Hour, GSM_Minute, GSM_Second, (int)OPERATION_DELAY_MS.NORMAL_SHORT);
            if (CheckDateTime)
            {
                string dateTime = CommonDefinitions.STRING_INVALID;
                result = this.GSMDateTimeGetExecute(result, (int)TRY_COUNT.FAST, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref dateTime);
                this.XXXSetValue(result, dateTime, CommonDefinitions.STRING_INVALID, ref dateTime, ref this._runtime.Properties.Hardware.GsmDateTime, InternalValueSet);
            }
            return result;
        }
        private FUNC_RESULT GSMDateTimeSetExecute(FUNC_RESULT Result, int GSM_Year, int GSM_Month, int GSM_Day, int GSM_Hour, int GSM_Minute, int GSM_Second, int Delay)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            Thread.Sleep(Delay);
            return this.GSMDateTimeSetBase(GSM_Year, GSM_Month, GSM_Day, GSM_Hour, GSM_Minute, GSM_Second);
        }
        private FUNC_RESULT GSMDateTimeSetBase(int GSM_Year, int GSM_Month, int GSM_Day, int GSM_Hour, int GSM_Minute, int GSM_Second)
        {
            FUNC_RESULT result = this.GSMDateTimeSetBaseInputCheck(FUNC_RESULT.SUCCESS, GSM_Year, GSM_Month, GSM_Day, GSM_Hour, GSM_Minute, GSM_Second);
            result = this.GSMDateTimeSetBaseDll(result, GSM_Year, GSM_Month, GSM_Day, GSM_Hour, GSM_Minute, GSM_Second);
            return result;
        }
        private FUNC_RESULT GSMDateTimeSetBaseInputCheck(FUNC_RESULT Result, int GSM_Year, int GSM_Month, int GSM_Day, int GSM_Hour, int GSM_Minute, int GSM_Second)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            if (this.DateTimeCheck(GSM_Year, GSM_Month, GSM_Day, GSM_Hour, GSM_Minute, GSM_Second)) return FUNC_RESULT.SUCCESS;
            this.ErrorSet(ERROR_CODE.INVALID_INPUT, "Year = " + GSM_Year + " , Month = " + GSM_Month + " , Day = " + GSM_Day + " , Hour = " + GSM_Hour + ", Min = " +
                          GSM_Minute + " , Sec = " + GSM_Second); return FUNC_RESULT.MAJOR_ERROR;
        }
        private FUNC_RESULT GSMDateTimeSetBaseDll(FUNC_RESULT Result, int GSM_Year, int GSM_Month, int GSM_Day, int GSM_Hour, int GSM_Minute, int GSM_Second)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            this._dllWrapper.GSMDateTimeSet(Convert.ToInt16(GSM_Year), Convert.ToInt16(GSM_Month), Convert.ToInt16(GSM_Day), Convert.ToInt16(GSM_Hour),
                                            Convert.ToInt16(GSM_Minute), Convert.ToInt16(GSM_Second));
            return this.DllWrapperHasError(FUNC_RESULT.SUCCESS);
        }
        //End : GSMDateTime Set
        //End : Hardware Property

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
            this._runtime.Properties.Hardware.GsmPower = GSM_POWER_TYPE.UNKNOWN;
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
        private string BuildGsmDateTime(int year, int month, int day, int hour, int minute, int second)
        {
            if (this.DateTimeCheck(year, month, day, hour, minute, second)) return $"{year:D2}/{month:D2}/{day:D2} {hour:D2}:{minute:D2}:{second:D2}";
            else return string.Empty;
        }
        private bool DateTimeCheck(int GSM_Year, int GSM_Month, int GSM_Day, int GSM_Hour, int GSM_Minute, int GSM_Second)
        {
            if (GSM_Year >= DATETIME_YEAR_MIN && GSM_Year <= DATETIME_YEAR_MAX &&
                GSM_Month >= DATETIME_MON_MIN && GSM_Month <= DATETIME_MON_MAX &&
                GSM_Day >= DATETIME_DAY_MIN && GSM_Day <= DATETIME_DAY_MAX &&
                GSM_Hour >= DATETIME_HOUR_MIN && GSM_Hour <= DATETIME_HOUR_MAX &&
                GSM_Minute >= DATETIME_MINUTE_MIN && GSM_Minute <= DATETIME_MINUTE_MAX &&
                GSM_Second >= DATETIME_SECOND_MIN && GSM_Second <= DATETIME_SECOND_MAX)
                return true;
            else return false;
        }
        private GSM_POWER_TYPE BoolType(FUNC_RESULT FuncResult, bool ResultBool) { if (FuncResult == FUNC_RESULT.SUCCESS && ResultBool) return GSM_POWER_TYPE.ON; else return GSM_POWER_TYPE.OFF; }
        //End : Helper

    }
}

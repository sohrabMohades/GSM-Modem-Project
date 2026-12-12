using GSM.Core.Source.Common;
using GSM.Core.Source.DllWrapper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static GSM.Core.Source.Device.Device;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        /// <summary>
        /// Definitions
        /// </summary>
        internal sealed partial class Properties
        {
            private readonly Logger _logger;
            private readonly ManshoorGsmDllWrapper _dllWrapper;
            private readonly ErrorManager _errorManager;
            private readonly RuntimePropertiesHardware _runtimeProperties;
            private readonly ConfigurationBuffer _configurationBuffer;
            private readonly ConfigurationExecution _configurationExecution;
            internal Properties(Logger logger, ErrorManager errorManager, ManshoorGsmDllWrapper dllWrapper, RuntimePropertiesHardware runtimePropertiesHardware, ConfigurationBuffer configurationBuffer, ConfigurationExecution configurationExecution)
            { this._dllWrapper = dllWrapper; this._logger = logger; this._errorManager = errorManager; this._runtimeProperties = runtimePropertiesHardware; this._configurationBuffer = configurationBuffer; this._configurationExecution = configurationExecution; }
        }

        /// <summary>
        /// Hardware Methods
        /// </summary>
        internal sealed partial class Properties
        {
            /// <summary>
            /// return GSM Power Status
            /// </summary>
            internal FUNC_RESULT GSMPowerGet() { GSM_POWER_STATUS result = GSM_POWER_STATUS.UNKNOWN; return this.GSMPowerGet(ref result, InternalValueSet: true); }
            internal FUNC_RESULT GSMPowerGet(ref GSM_POWER_STATUS Result, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMPowerGet), FUNC_TYPE.UNCLASSIFIED);
                    result = this.GSMPowerGetExecute(FUNC_RESULT.SUCCESS, !this._configurationBuffer.BufferCheck ? (int)TRY_COUNT.POWER : (int)TRY_COUNT.BUFFER_CHECK, (int)OPERATION_DELAY_MS.SHORT, ref Result);
                    Result = Helper.SetValue(result, Result, GSM_POWER_STATUS.OFF);
                    this._runtimeProperties.GsmPower = Helper.SetInternalValue(result, InternalValueSet, Result, GSM_POWER_STATUS.OFF, this._runtimeProperties.GsmPower);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { Power = Result }); }
            }
            private FUNC_RESULT GSMPowerGetExecute(FUNC_RESULT Result, int loopCount, int Delay, ref GSM_POWER_STATUS ResultPower)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMPowerGetExecute), FUNC_TYPE.UNCLASSIFIED);
                    return result = this.GSMPowerGetExecuteNormal(loopCount, Delay, ref ResultPower);
                }
                finally { this._logger.FuncEnd(result); }
            }
            private FUNC_RESULT GSMPowerGetExecuteNormal(int loopCount, int Delay, ref GSM_POWER_STATUS ResultPower)
            {
                FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
                GSM_POWER_STATUS resultPower = GSM_POWER_STATUS.UNKNOWN; ResultPower = GSM_POWER_STATUS.UNKNOWN;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMPowerGetExecuteNormal), FUNC_TYPE.UNCLASSIFIED);
                    while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS || ResultPower != GSM_POWER_STATUS.ON || resultPower != GSM_POWER_STATUS.ON))
                    {
                        Thread.Sleep(Delay);
                        if (funcResult1 != FUNC_RESULT.SUCCESS || ResultPower != GSM_POWER_STATUS.ON) funcResult1 = this.GSMPowerGetBase(ref ResultPower);
                        else if (this._configurationExecution.PowerONDoubleCheck) funcResult2 = this.GSMPowerGetBase(ref resultPower);
                        else break;
                        if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult2 == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    }
                    return result = Helper.ExecuteReturn(this._configurationExecution.PowerONDoubleCheck, funcResult1, funcResult2, ref ResultPower, resultPower, GSM_POWER_STATUS.FAIL);
                }
                finally { this._logger.FuncEnd(result, new { PowerONDoubleCheck = this._configurationExecution.PowerONDoubleCheck, ExecuteResult1 = funcResult1, ExecutePower1 = ResultPower, ExecuteResult2 = funcResult2, ExecutePower2 = resultPower }); }
            }
            //---------------------------------------------------------------
            //Old code -> need reflection
            //---------------------------------------------------------------
            private FUNC_RESULT GSMPowerGetExecuteBufferCheck(int loopCount, int Delay, ref GSM_POWER_STATUS ResultPower)
            {
                return FUNC_RESULT.FAIL;
            }
            //---------------------------------------------------------------
            //End : Old code -> need reflection
            //---------------------------------------------------------------
            private FUNC_RESULT GSMPowerGetBase(ref GSM_POWER_STATUS ResultPower)
            {
                bool result = false;
                GSM_POWER_STATUS gsmPower = GSM_POWER_STATUS.UNKNOWN;
                FUNC_RESULT funcResult = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMPowerGetBase), FUNC_TYPE.UNCLASSIFIED);
                    funcResult = this.GSMPowerGetBaseDll(FUNC_RESULT.SUCCESS, ref result);
                    funcResult = this.GSMPowerGetBaseCheck(funcResult, result, ref gsmPower);
                    ResultPower = Helper.SetValue(funcResult, gsmPower, GSM_POWER_STATUS.FAIL);
                    return funcResult;
                }
                finally { this._logger.FuncEnd(funcResult, new { }); }
            }
            private FUNC_RESULT GSMPowerGetBaseDll(FUNC_RESULT FuncResult, ref bool Result)
            {
                if (FuncResult != FUNC_RESULT.SUCCESS) return FuncResult;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMPowerGetBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    Result = this._dllWrapper.GsmPowerGet();
                    return result = this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS);
                }
                finally { this._logger.FuncEnd(result, new { PowerResult = Result }); }
            }
            private FUNC_RESULT GSMPowerGetBaseCheck(FUNC_RESULT FuncResult, bool Result, ref GSM_POWER_STATUS GsmPower)
            {
                if (FuncResult != FUNC_RESULT.SUCCESS) { GsmPower = GSM_POWER_STATUS.FAIL; return FuncResult; }
                if (Result) { GsmPower = GSM_POWER_STATUS.ON; return FUNC_RESULT.SUCCESS; }
                else { GsmPower = GSM_POWER_STATUS.OFF; return FUNC_RESULT.FAIL; }
            }

            /// <summary>
            /// Set GSM Power
            /// </summary>
            internal FUNC_RESULT GSMPowerSet(bool PowerSet = true, bool PowerCheck = true, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMPowerSet), FUNC_TYPE.UNCLASSIFIED);
                    result = this.GSMPowerSetExecute(FUNC_RESULT.SUCCESS, PowerSet, (int)TRY_COUNT.BUFFER_CHECK, (int)OPERATION_DELAY_MS.SHORT);
                    GSM_POWER_STATUS resultBool = Helper.PowerType(result, PowerSet);
                    if (PowerCheck && !this._configurationBuffer.BufferCheck)
                    {
                        if (PowerSet) Thread.Sleep((int)OPERATION_DELAY_MS.AFTER_DEVICE_POWER_ON);
                        result = this.GSMPowerGetExecute(result, (int)TRY_COUNT.POWER, (int)OPERATION_DELAY_MS.SHORT, ref resultBool);
                    }
                    this._runtimeProperties.GsmPower = Helper.SetInternalValue(result, InternalValueSet, resultBool, GSM_POWER_STATUS.OFF, this._runtimeProperties.GsmPower);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { Power = PowerSet }); }
            }
            private FUNC_RESULT GSMPowerSetExecute(FUNC_RESULT Result, bool Power, int loopCount, int Delay)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMPowerSetExecute), FUNC_TYPE.UNCLASSIFIED);
                    return result = this.GSMPowerSetExecuteNormal(Power, Delay);
                }
                finally { this._logger.FuncEnd(result); }
            }
            private FUNC_RESULT GSMPowerSetExecuteNormal(bool Power, int Delay)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMPowerSetExecuteNormal), FUNC_TYPE.UNCLASSIFIED);
                    Thread.Sleep(Delay);
                    return result = this.GSMPowerSetBase(Power);
                }
                finally { this._logger.FuncEnd(result); }
            }
            private FUNC_RESULT GSMPowerSetBase(bool Power)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMPowerSetBase), FUNC_TYPE.UNCLASSIFIED);
                    return result = this.GSMPowerSetBaseDll(FUNC_RESULT.SUCCESS, Power);
                }
                finally { this._logger.FuncEnd(result); }
            }
            private FUNC_RESULT GSMPowerSetBaseDll(FUNC_RESULT Result, bool Power)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMPowerSetBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    this._dllWrapper.GsmPowerSet(Power);
                    return result = this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS);
                }
                finally { this._logger.FuncEnd(result); }
            }

            /// <summary>
            /// return GSM Status
            /// <remarks>
            /// Startup, Ready, AT
            /// </remarks>
            /// </summary>
            internal FUNC_RESULT GSMStatus() { GSM_STATUS Result = GSM_STATUS.UNKNOWN; return this.GSMStatus(ref Result, InternalValueSet: true); }
            internal FUNC_RESULT GSMStatus(ref GSM_STATUS Result, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMStatus), FUNC_TYPE.UNCLASSIFIED);
                    result = this.GSMStatusExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.FAST, (int)OPERATION_DELAY_MS.SHORT, ref Result);
                    Result = Helper.SetValue(result, Result, GSM_STATUS.OFF);
                    this._runtimeProperties.GsmIsConnect = Helper.SetInternalValue(result, InternalValueSet, Result, GSM_STATUS.OFF, this._runtimeProperties.GsmIsConnect);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { GSMStatus = Result }); }
            }
            private FUNC_RESULT GSMStatusExecute(FUNC_RESULT Result, int loopCount, int Delay, ref GSM_STATUS ResultGsmStatus)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
                GSM_STATUS resultGsmStatus = GSM_STATUS.UNKNOWN; ResultGsmStatus = GSM_STATUS.UNKNOWN;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMStatusExecute), FUNC_TYPE.UNCLASSIFIED);
                    while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS || ResultGsmStatus != GSM_STATUS.READY || resultGsmStatus != GSM_STATUS.READY))
                    {
                        Thread.Sleep(Delay);
                        if (funcResult1 != FUNC_RESULT.SUCCESS || ResultGsmStatus != GSM_STATUS.READY) funcResult1 = this.GSMStatusBase(ref ResultGsmStatus);
                        else if (this._configurationExecution.EnableDoubleReadValidation) funcResult2 = this.GSMStatusBase(ref resultGsmStatus);
                        else break;
                        if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult2 == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    }
                    return result = Helper.ExecuteReturn(this._configurationExecution.EnableDoubleReadValidation, funcResult1, funcResult2, ref ResultGsmStatus, resultGsmStatus, GSM_STATUS.OFF);
                }
                finally { this._logger.FuncEnd(result, new { DoubleReadValidation = this._configurationExecution.EnableDoubleReadValidation, ExecuteResult1 = funcResult1, GsmStatus1 = ResultGsmStatus, ExecuteResult2 = funcResult2, GsmStatus2 = resultGsmStatus }); }
            }
            private FUNC_RESULT GSMStatusBase(ref GSM_STATUS ResultGsmStatus)
            {
                bool result = false;
                FUNC_RESULT funcResult = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMStatusBase), FUNC_TYPE.UNCLASSIFIED);
                    funcResult = this.GSMStatusBaseDll(FUNC_RESULT.SUCCESS, ref result);
                    funcResult = this.GSMStatusBaseCheck(funcResult, result, ref ResultGsmStatus);
                    ResultGsmStatus = Helper.SetValue(funcResult, ResultGsmStatus, GSM_STATUS.OFF);
                    return funcResult;
                }
                finally { this._logger.FuncEnd(funcResult, new { GSMStatus = ResultGsmStatus }); }
            }
            private FUNC_RESULT GSMStatusBaseDll(FUNC_RESULT FuncResult, ref bool Result)
            {
                if (FuncResult != FUNC_RESULT.SUCCESS) return FuncResult;
                FUNC_RESULT funcResult = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMStatusBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    Result = this._dllWrapper.GsmIsConnect();
                    return funcResult = this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS);
                }
                finally { this._logger.FuncEnd(funcResult, new { GSMStatusResult = Result }); }
            }
            private FUNC_RESULT GSMStatusBaseCheck(FUNC_RESULT FuncResult, bool Result, ref GSM_STATUS ResultGsmStatus)
            {
                if (FuncResult != FUNC_RESULT.SUCCESS) { ResultGsmStatus = GSM_STATUS.OFF; return FuncResult; }
                if (Result) { ResultGsmStatus = GSM_STATUS.READY; return FUNC_RESULT.SUCCESS; }
                else { ResultGsmStatus = GSM_STATUS.OFF; return FUNC_RESULT.FAIL; }
            }

            /// <summary>
            /// return IMEI
            /// </summary>
            internal FUNC_RESULT IMEI() { string IMEI = CommonDefinitions.STRING_INVALID; return this.IMEI(ref IMEI, InternalValueSet: true); }
            internal FUNC_RESULT IMEI(ref string IMEI, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.IMEI), FUNC_TYPE.UNCLASSIFIED);
                    result = this.IMEIExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.NORMAL, (int)OPERATION_DELAY_MS.NORMAL_LONG, ref IMEI);
                    IMEI = Helper.SetValue(result, IMEI, CommonDefinitions.STRING_INVALID);
                    this._runtimeProperties.IMEI = Helper.SetInternalValue(result, InternalValueSet, IMEI, CommonDefinitions.STRING_INVALID, this._runtimeProperties.IMEI);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { IMEI = IMEI }); }
            }
            private FUNC_RESULT IMEIExecute(FUNC_RESULT Result, int loopCount, int Delay, ref string IMEI)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
                string imei = CommonDefinitions.STRING_INVALID;
                int resultCount = (int)FAIL_LIMIT.NUM_ERROR;
                try
                {
                    this._logger.FuncStart(nameof(this.IMEIExecute), FUNC_TYPE.UNCLASSIFIED);
                    while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS))
                    {
                        Thread.Sleep(Delay);
                        if (funcResult1 != FUNC_RESULT.SUCCESS) { funcResult1 = this.IMEIBase(ref IMEI); if (funcResult1 != FUNC_RESULT.SUCCESS && --resultCount <= 0) break; }
                        else if (this._configurationExecution.EnableDoubleReadValidation) funcResult2 = this.IMEIBase(ref imei);
                        else break;
                        if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult2 == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    }
                    return result = Helper.ExecuteReturn(this._configurationExecution.EnableDoubleReadValidation, funcResult1, funcResult2, ref IMEI, imei, CommonDefinitions.STRING_INVALID);
                }
                finally { this._logger.FuncEnd(result, new { DoubleReadValidation = this._configurationExecution.EnableDoubleReadValidation, ExecuteResult1 = funcResult1, IMEI1 = IMEI, ExecuteResult2 = funcResult2, IMEI2 = imei }); }
            }
            private FUNC_RESULT IMEIBase(ref string IMEI)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.IMEIBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.IMEIBaseDll(FUNC_RESULT.SUCCESS, ref IMEI);
                    result = this.IMEIBaseCheck(result, IMEI);
                    IMEI = Helper.SetValue(result, IMEI, CommonDefinitions.STRING_INVALID);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { IMEI = IMEI }); }
            }
            private FUNC_RESULT IMEIBaseDll(FUNC_RESULT Result, ref string IMEI)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.IMEIBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    if (this._dllWrapper.IMEI(out IMEI)) return result = FUNC_RESULT.SUCCESS;
                    if (this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS) == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    this._errorManager.ErrorSet(ERROR_CODE.IMEI, "IMEI = " + IMEI); return result = FUNC_RESULT.FAIL;
                }
                finally { this._logger.FuncEnd(result, new { IMEI = IMEI }); }
            }
            private FUNC_RESULT IMEIBaseCheck(FUNC_RESULT Result, string IMEI)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                if (IMEI.Length < IMEI_LEN_MIN || IMEI.Length > IMEI_LEN_MAX) { this._errorManager.ErrorSet(ERROR_CODE.IMEI, "IMEI = " + IMEI + " -> Invalid"); return FUNC_RESULT.FAIL; }
                return FUNC_RESULT.SUCCESS;
            }

            /// <summary>
            /// return Software Version
            /// </summary>
            internal FUNC_RESULT SoftwareVersion() { string SoftwareVersion = CommonDefinitions.STRING_INVALID; return this.SoftwareVersion(ref SoftwareVersion, InternalValueSet: true); }
            internal FUNC_RESULT SoftwareVersion(ref string SoftwareVersion, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SoftwareVersion), FUNC_TYPE.UNCLASSIFIED);
                    result = this.SoftwareVersionExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.FAST, (int)OPERATION_DELAY_MS.SHORT, ref SoftwareVersion);
                    SoftwareVersion = Helper.SetValue(result, SoftwareVersion, CommonDefinitions.STRING_INVALID);
                    this._runtimeProperties.SoftwareVersion = Helper.SetInternalValue(result, InternalValueSet, SoftwareVersion, CommonDefinitions.STRING_INVALID, this._runtimeProperties.SoftwareVersion);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { SoftwareVersion = SoftwareVersion }); }
            }
            private FUNC_RESULT SoftwareVersionExecute(FUNC_RESULT Result, int loopCount, int Delay, ref string SoftwareVersion)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
                string softwareVersion = CommonDefinitions.STRING_INVALID;
                int resultCount = (int)FAIL_LIMIT.NUM_ERROR;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SoftwareVersionExecute), FUNC_TYPE.UNCLASSIFIED);
                    while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS))
                    {
                        Thread.Sleep(Delay);
                        if (funcResult1 != FUNC_RESULT.SUCCESS) { funcResult1 = this.SoftwareVersionBase(ref SoftwareVersion); if (funcResult1 != FUNC_RESULT.SUCCESS && --resultCount <= 0) break; }
                        else if (this._configurationExecution.EnableDoubleReadValidation) funcResult2 = this.SoftwareVersionBase(ref softwareVersion);
                        else break;
                        if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult2 == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    }
                    return result = Helper.ExecuteReturn(this._configurationExecution.EnableDoubleReadValidation, funcResult1, funcResult2, ref SoftwareVersion, softwareVersion, CommonDefinitions.STRING_INVALID);
                }
                finally { this._logger.FuncEnd(result, new { DoubleReadValidation = this._configurationExecution.EnableDoubleReadValidation, ExecuteResult1 = funcResult1, SoftwareVersion1 = SoftwareVersion, ExecuteResult2 = funcResult2, SoftwareVersion2 = softwareVersion }); }
            }
            private FUNC_RESULT SoftwareVersionBase(ref string SoftwareVersion)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SoftwareVersionBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.SoftwareVersionBaseDll(FUNC_RESULT.SUCCESS, ref SoftwareVersion);
                    SoftwareVersion = Helper.SetValue(result, SoftwareVersion, CommonDefinitions.STRING_INVALID);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { SoftwareVersion = SoftwareVersion }); }
            }
            private FUNC_RESULT SoftwareVersionBaseDll(FUNC_RESULT Result, ref string SoftwareVersion)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SoftwareVersionBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    if (this._dllWrapper.SoftwareVersion(out SoftwareVersion)) return result = FUNC_RESULT.SUCCESS;
                    if (this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS) == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    this._errorManager.ErrorSet(ERROR_CODE.SOFTWARE_VERSION, "Software Version = " + SoftwareVersion); return result = FUNC_RESULT.FAIL;
                }
                finally { this._logger.FuncEnd(result, new { SoftwareVersion = SoftwareVersion }); }
            }

            /// <summary>
            /// return Hardware Model
            /// </summary>
            internal FUNC_RESULT HardwareModel() { string HardwareModel = CommonDefinitions.STRING_INVALID; return this.HardwareModel(ref HardwareModel, InternalValueSet: true); }
            internal FUNC_RESULT HardwareModel(ref string HardwareModel, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.HardwareModel), FUNC_TYPE.UNCLASSIFIED);
                    result = this.HardwareModelExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.FAST, (int)OPERATION_DELAY_MS.SHORT, ref HardwareModel);
                    HardwareModel = Helper.SetValue(result, HardwareModel, CommonDefinitions.STRING_INVALID);
                    this._runtimeProperties.HardwareModel = Helper.SetInternalValue(result, InternalValueSet, HardwareModel, CommonDefinitions.STRING_INVALID, this._runtimeProperties.HardwareModel);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { HardwareModel = HardwareModel }); }
            }
            private FUNC_RESULT HardwareModelExecute(FUNC_RESULT Result, int loopCount, int Delay, ref string HardwareModel)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
                string hardwareModel = CommonDefinitions.STRING_INVALID;
                int resultCount = (int)FAIL_LIMIT.NUM_ERROR;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.HardwareModelExecute), FUNC_TYPE.UNCLASSIFIED);
                    while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS))
                    {
                        Thread.Sleep(Delay);
                        if (funcResult1 != FUNC_RESULT.SUCCESS) { funcResult1 = this.HardwareModelBase(ref HardwareModel); if (funcResult1 != FUNC_RESULT.SUCCESS && --resultCount <= 0) break; }
                        else if (this._configurationExecution.EnableDoubleReadValidation) funcResult2 = this.HardwareModelBase(ref hardwareModel);
                        else break;
                        if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult1 == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    }
                    return result = Helper.ExecuteReturn(this._configurationExecution.EnableDoubleReadValidation, funcResult1, funcResult2, ref HardwareModel, hardwareModel, CommonDefinitions.STRING_INVALID);
                }
                finally { this._logger.FuncEnd(result, new { DoubleReadValidation = this._configurationExecution.EnableDoubleReadValidation, ExecuteResult1 = funcResult1, HardwareModel1 = HardwareModel, ExecuteResult2 = funcResult2, HardwareModel2 = hardwareModel }); }
            }
            private FUNC_RESULT HardwareModelBase(ref string HardwareModel)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.HardwareModelBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.HardwareModelBaseDll(FUNC_RESULT.SUCCESS, ref HardwareModel);
                    HardwareModel = Helper.SetValue(result, HardwareModel, CommonDefinitions.STRING_INVALID);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { HardwareModel = HardwareModel }); }
            }
            private FUNC_RESULT HardwareModelBaseDll(FUNC_RESULT Result, ref string HardwareModel)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.HardwareModelBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    if (this._dllWrapper.DeviceInfo(out HardwareModel)) return result = FUNC_RESULT.SUCCESS;
                    if (this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS) == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    this._errorManager.ErrorSet(ERROR_CODE.HARDWARE_MODEL, "Hardware Moedel = " + HardwareModel); return result = FUNC_RESULT.FAIL;
                }
                finally { this._logger.FuncEnd(result, new { HardwareModel = HardwareModel }); }
            }

            /// <summary>
            /// return GSM DateTime
            /// </summary>
            internal FUNC_RESULT GSMDateTimeGet() { string GSMDateTime = CommonDefinitions.STRING_INVALID; return this.GSMDateTimeGet(ref GSMDateTime, InternalValueSet: true); }
            internal FUNC_RESULT GSMDateTimeGet(ref string GSMDateTime, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMDateTimeGet), FUNC_TYPE.UNCLASSIFIED);
                    result = this.GSMDateTimeGetExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.FAST, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref GSMDateTime);
                    GSMDateTime = Helper.SetValue(result, GSMDateTime, CommonDefinitions.STRING_INVALID);
                    this._runtimeProperties.GsmDateTime = Helper.SetInternalValue(result, InternalValueSet, GSMDateTime, CommonDefinitions.STRING_INVALID, this._runtimeProperties.GsmDateTime);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { GSMDateTime = GSMDateTime }); }
            }
            private FUNC_RESULT GSMDateTimeGetExecute(FUNC_RESULT Result, int loopCount, int Delay, ref string DateTime)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
                string dateTime = CommonDefinitions.STRING_INVALID;
                int resultCount = (int)FAIL_LIMIT.NUM_ERROR;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMDateTimeGetExecute), FUNC_TYPE.UNCLASSIFIED);
                    while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS))
                    {
                        Thread.Sleep(Delay);
                        if (funcResult1 != FUNC_RESULT.SUCCESS) { funcResult1 = this.GSMDateTimeGetBase(ref DateTime); if (funcResult1 != FUNC_RESULT.SUCCESS && --resultCount <= 0) break; }
                        else if (this._configurationExecution.EnableDoubleReadValidation) funcResult2 = this.GSMDateTimeGetBase(ref dateTime);
                        else break;
                        if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult1 == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    }
                    //dateTime2 = dateTime1 + x , because we read new data after delay and time increase
                    return result = Helper.ExecuteReturn(this._configurationExecution.EnableDoubleReadValidation, funcResult1, funcResult2, ref DateTime, DateTime, CommonDefinitions.STRING_INVALID);
                }
                finally { this._logger.FuncEnd(result, new { DoubleReadValidation = this._configurationExecution.EnableDoubleReadValidation, ExecuteResult1 = funcResult1, GSMDateTime1 = DateTime, ExecuteResult2 = funcResult2, GSMDateTime2 = dateTime }); }
            }
            private FUNC_RESULT GSMDateTimeGetBase(ref string GSMDateTime)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMDateTimeGetBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.GSMDateTimeGetBaseDll(result, ref GSMDateTime);
                    GSMDateTime = Helper.SetValue(result, GSMDateTime, CommonDefinitions.STRING_INVALID);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { GSMDateTime = GSMDateTime }); }
            }
            private FUNC_RESULT GSMDateTimeGetBaseDll(FUNC_RESULT Result, ref string GSMDateTime)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMDateTimeGetBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    if (this._dllWrapper.GsmDateTimeGet(out GSMDateTime)) return result = FUNC_RESULT.SUCCESS;
                    if (this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS) == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    this._errorManager.ErrorSet(ERROR_CODE.GSM_DATE_TIME_GET, "GSM Date Time = " + GSMDateTime); return result = FUNC_RESULT.FAIL;
                }
                finally { this._logger.FuncEnd(result, new { GSMDateTime = GSMDateTime }); }
            }

            /// <summary>
            /// Set GSM DateTime
            /// <remarks>
            /// future => ADD Persian Calendar conver to Gregorian Calendar and Reverse (next version)
            /// </remarks>
            /// </summary>
            internal FUNC_RESULT GSMDateTimeSet(int GSM_Year, int GSM_Month, int GSM_Day, int GSM_Hour, int GSM_Minute, int GSM_Second, bool CheckDateTime = true, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMDateTimeSet), FUNC_TYPE.UNCLASSIFIED);
                    result = this.GSMDateTimeSetExecute(FUNC_RESULT.SUCCESS, GSM_Year, GSM_Month, GSM_Day, GSM_Hour, GSM_Minute, GSM_Second, (int)OPERATION_DELAY_MS.NORMAL_SHORT);
                    if (CheckDateTime)
                    {
                        string dateTime = CommonDefinitions.STRING_INVALID;
                        result = this.GSMDateTimeGetExecute(result, (int)TRY_COUNT.FAST, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref dateTime);
                        this._runtimeProperties.GsmDateTime = Helper.SetInternalValue(result, InternalValueSet, dateTime, CommonDefinitions.STRING_INVALID, this._runtimeProperties.GsmDateTime);
                    }
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { Year = GSM_Year, Month = GSM_Month, Day = GSM_Day, Hour = GSM_Hour, Minute = GSM_Minute, Second = GSM_Second }); }
            }
            private FUNC_RESULT GSMDateTimeSetExecute(FUNC_RESULT Result, int GSM_Year, int GSM_Month, int GSM_Day, int GSM_Hour, int GSM_Minute, int GSM_Second, int Delay)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMDateTimeSetExecute), FUNC_TYPE.UNCLASSIFIED);
                    Thread.Sleep(Delay);
                    return result = this.GSMDateTimeSetBase(GSM_Year, GSM_Month, GSM_Day, GSM_Hour, GSM_Minute, GSM_Second);
                }
                finally { this._logger.FuncEnd(result, new { Year = GSM_Year, Month = GSM_Month, Day = GSM_Day, Hour = GSM_Hour, Minute = GSM_Minute, Second = GSM_Second }); }
            }
            private FUNC_RESULT GSMDateTimeSetBase(int GSM_Year, int GSM_Month, int GSM_Day, int GSM_Hour, int GSM_Minute, int GSM_Second)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMDateTimeSetBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.GSMDateTimeSetBaseInputCheck(FUNC_RESULT.SUCCESS, GSM_Year, GSM_Month, GSM_Day, GSM_Hour, GSM_Minute, GSM_Second);
                    result = this.GSMDateTimeSetBaseDll(result, GSM_Year, GSM_Month, GSM_Day, GSM_Hour, GSM_Minute, GSM_Second);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { Year = GSM_Year, Month = GSM_Month, Day = GSM_Day, Hour = GSM_Hour, Minute = GSM_Minute, Second = GSM_Second }); }
            }
            private FUNC_RESULT GSMDateTimeSetBaseInputCheck(FUNC_RESULT Result, int GSM_Year, int GSM_Month, int GSM_Day, int GSM_Hour, int GSM_Minute, int GSM_Second)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                if (DateTimeCheck(GSM_Year, GSM_Month, GSM_Day, GSM_Hour, GSM_Minute, GSM_Second)) return FUNC_RESULT.SUCCESS;
                this._errorManager.ErrorSet(ERROR_CODE.INVALID_INPUT, $"Year = {GSM_Year} , Month = {GSM_Month} , Day = {GSM_Day} , Hour = {GSM_Hour} , Min = {GSM_Minute} , Sec = {GSM_Second}");
                return FUNC_RESULT.FAIL;
            }
            private FUNC_RESULT GSMDateTimeSetBaseDll(FUNC_RESULT Result, int GSM_Year, int GSM_Month, int GSM_Day, int GSM_Hour, int GSM_Minute, int GSM_Second)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMDateTimeSetBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    this._dllWrapper.GSMDateTimeSet(Convert.ToInt16(GSM_Year), Convert.ToInt16(GSM_Month), Convert.ToInt16(GSM_Day), Convert.ToInt16(GSM_Hour), Convert.ToInt16(GSM_Minute), Convert.ToInt16(GSM_Second));
                    return result = this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS);
                }
                finally { this._logger.FuncEnd(result, new { Year = GSM_Year, Month = GSM_Month, Day = GSM_Day, Hour = GSM_Hour, Minute = GSM_Minute, Second = GSM_Second }); }
            }

            //-----------------------------------------------------
            //Helper
            //-----------------------------------------------------
            private static string BuildGsmDateTime(int year, int month, int day, int hour, int minute, int second) => DateTimeCheck(year, month, day, hour, minute, second) ? $"{year:D2}/{month:D2}/{day:D2} {hour:D2}:{minute:D2}:{second:D2}" : CommonDefinitions.STRING_INVALID;
            private static bool DateTimeCheck(int GSM_Year, int GSM_Month, int GSM_Day, int GSM_Hour, int GSM_Minute, int GSM_Second) => (GSM_Year >= DATETIME_YEAR_MIN && GSM_Year <= DATETIME_YEAR_MAX && GSM_Month >= DATETIME_MON_MIN && GSM_Month <= DATETIME_MON_MAX && GSM_Day >= DATETIME_DAY_MIN &&
                GSM_Day <= DATETIME_DAY_MAX && GSM_Hour >= DATETIME_HOUR_MIN && GSM_Hour <= DATETIME_HOUR_MAX && GSM_Minute >= DATETIME_MINUTE_MIN && GSM_Minute <= DATETIME_MINUTE_MAX && GSM_Second >= DATETIME_SECOND_MIN && GSM_Second <= DATETIME_SECOND_MAX) ? true : false;

        }
    }
}

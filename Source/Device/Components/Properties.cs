using GSM.Core.Source.Common;
using GSM.Core.Source.DllWrapper;
using System;
using System.Threading;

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
            private readonly RuntimePropertiesHardware _runtimeHardware;
            private readonly RuntimePropertiesSIM _runtimeSIM;
            private readonly RuntimePropertiesNetwork _runtimeNetwork;
            private readonly ConfigurationBuffer _configurationBuffer;
            private readonly ConfigurationExecution _configurationExecution;
            private readonly ConfigurationNetwork _configurationNetwork;
            internal Properties(Logger logger, ErrorManager errorManager, ManshoorGsmDllWrapper dllWrapper, RuntimePropertiesHardware runtimePropertiesHardware, RuntimePropertiesSIM runtimeSIM,
                RuntimePropertiesNetwork runtimeNetwork, ConfigurationBuffer configurationBuffer, ConfigurationExecution configurationExecution, ConfigurationNetwork configurationNetwork)
            {
                this._dllWrapper = dllWrapper;
                this._logger = logger;
                this._errorManager = errorManager;
                this._runtimeHardware = runtimePropertiesHardware;
                this._runtimeSIM = runtimeSIM; this._runtimeNetwork = runtimeNetwork;
                this._configurationBuffer = configurationBuffer;
                this._configurationExecution = configurationExecution;
                this._configurationNetwork = configurationNetwork;
            }
        }

        /// <summary>
        /// Hardware Methods
        /// </summary>
        internal sealed partial class Properties
        {
            /// <summary>
            /// Gets the current power state of the GSM modem.
            /// </summary>
            /// <returns>
            /// SUCCESS if the modem power state was retrieved successfully; otherwise, the corresponding failure result.
            /// </returns>
            /// <remarks>
            /// Calls GSMPowerGet(ref GSM_POWER_STATUS, bool) with:
            /// - Result: Initialized to GSM_POWER_STATUS.UNKNOWN.
            /// - InternalValueSet: true. Updates Runtime.Properties.Hardware.GsmPower
            ///   with the retrieved value. On failure, the Runtime value is set to GSM_POWER_STATUS.OFF.
            /// </remarks>
            internal FUNC_RESULT GSMPowerGet() { GSM_POWER_STATUS result = GSM_POWER_STATUS.UNKNOWN; return this.GSMPowerGet(ref result, InternalValueSet: true); }
            /// <summary>
            /// Gets the current power state of the GSM modem.
            /// </summary>
            /// <param name="Result">
            /// Receives the modem power state. The value is set to GSM_POWER_STATUS.OFF on failure.
            /// </param>
            /// <param name="InternalValueSet">
            /// Determines whether Runtime.Properties.Hardware.GsmPower is updated.
            /// When true, the Runtime property is updated according to the operation result.
            /// When false, its existing value is retained.
            /// </param>
            /// <returns>
            /// SUCCESS if the modem power state was retrieved successfully; otherwise, the corresponding failure result.
            /// </returns>
            internal FUNC_RESULT GSMPowerGet(ref GSM_POWER_STATUS Result, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMPowerGet), FUNC_TYPE.UNCLASSIFIED);
                    result = this.GSMPowerGetExecute(FUNC_RESULT.SUCCESS, !this._configurationBuffer.BufferCheck ? (int)TRY_COUNT.POWER : (int)TRY_COUNT.BUFFER_CHECK, (int)OPERATION_DELAY_MS.SHORT, ref Result);
                    Result = Helper.SetValue(result, Result, GSM_POWER_STATUS.OFF);
                    this._runtimeHardware.GsmPower = Helper.SetInternalValue(result, InternalValueSet, Result, GSM_POWER_STATUS.OFF, this._runtimeHardware.GsmPower);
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
            /// Sets the power state of the GSM modem.
            /// </summary>
            /// <param name="PowerSet">
            /// The requested power state. True turns the modem on; false turns it off.
            /// </param>
            /// <param name="PowerCheck">
            /// Determines whether the modem power state is verified after the operation.
            /// When enabled, verification is performed through GSMPowerGet,
            /// except when BufferCheck is enabled in the current configuration.
            /// </param>
            /// <param name="InternalValueSet">
            /// Determines whether Runtime.Properties.Hardware.GsmPower is updated.
            /// When true, the Runtime property is updated according to the operation result.
            /// When false, its existing value is retained.
            /// </param>
            /// <returns>
            /// SUCCESS if the requested operation and any enabled verification succeed;
            /// otherwise, the corresponding failure result.
            /// </returns>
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
                    this._runtimeHardware.GsmPower = Helper.SetInternalValue(result, InternalValueSet, resultBool, GSM_POWER_STATUS.OFF, this._runtimeHardware.GsmPower);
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
            /// Tests whether the GSM modem is connected and communicating with its DLL interface.
            /// </summary>
            /// <returns>
            /// SUCCESS if the connection test succeeds; otherwise, the corresponding failure result.
            /// </returns>
            /// <remarks>
            /// Calls GSMConnectionTest(ref GSM_CONNECTION_STATUS, bool) with:
            /// - Result: Initialized to GSM_CONNECTION_STATUS.UNKNOWN.
            /// - InternalValueSet: true. Updates Runtime.Properties.Hardware.GsmConnectionTest
            ///   with the connection result. On failure, the Runtime value is set to GSM_CONNECTION_STATUS.OFF.
            ///
            /// This operation only tests the connection reported by the DLL.
            /// GSM startup, ready and AT states are determined separately through Buffer analysis.
            /// </remarks>
            internal FUNC_RESULT GSMConnectionTest() { GSM_CONNECTION_STATUS Result = GSM_CONNECTION_STATUS.UNKNOWN; return this.GSMConnectionTest(ref Result, InternalValueSet: true); }
            /// <summary>
            /// Tests whether the GSM modem is connected and communicating with its DLL interface.
            /// </summary>
            /// <param name="Result">
            /// Receives the connection state: UNKNOWN, OFF or ON.
            /// The value is set to GSM_CONNECTION_STATUS.OFF on failure.
            /// </param>
            /// <param name="InternalValueSet">
            /// Determines whether Runtime.Properties.Hardware.GsmConnectionTest is updated.
            /// When true, the Runtime property is updated according to the operation result.
            /// When false, its existing value is retained.
            /// </param>
            /// <returns>
            /// SUCCESS if the connection test succeeds; otherwise, the corresponding failure result.
            /// </returns>
            /// <remarks>
            /// This operation does not determine GSM startup, ready or AT states.
            /// Those states are identified through Buffer analysis.
            /// </remarks>
            internal FUNC_RESULT GSMConnectionTest(ref GSM_CONNECTION_STATUS Result, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMConnectionTest), FUNC_TYPE.UNCLASSIFIED);
                    result = this.GSMConnectionTestExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.FAST, (int)OPERATION_DELAY_MS.SHORT, ref Result);
                    Result = Helper.SetValue(result, Result, GSM_CONNECTION_STATUS.OFF);
                    this._runtimeHardware.GsmConnectionTest = Helper.SetInternalValue(result, InternalValueSet, Result, GSM_CONNECTION_STATUS.OFF, this._runtimeHardware.GsmConnectionTest);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { GSMStatus = Result }); }
            }
            private FUNC_RESULT GSMConnectionTestExecute(FUNC_RESULT Result, int loopCount, int Delay, ref GSM_CONNECTION_STATUS ResultGsmStatus)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
                GSM_CONNECTION_STATUS resultGsmStatus = GSM_CONNECTION_STATUS.UNKNOWN; ResultGsmStatus = GSM_CONNECTION_STATUS.UNKNOWN;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMConnectionTestExecute), FUNC_TYPE.UNCLASSIFIED);
                    while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS || ResultGsmStatus != GSM_CONNECTION_STATUS.ON || resultGsmStatus != GSM_CONNECTION_STATUS.ON))
                    {
                        Thread.Sleep(Delay);
                        if (funcResult1 != FUNC_RESULT.SUCCESS || ResultGsmStatus != GSM_CONNECTION_STATUS.ON) funcResult1 = this.GSMConnectionTestBase(ref ResultGsmStatus);
                        else if (this._configurationExecution.EnableDoubleReadValidation) funcResult2 = this.GSMConnectionTestBase(ref resultGsmStatus);
                        else break;
                        if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult2 == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    }
                    return result = Helper.ExecuteReturn(this._configurationExecution.EnableDoubleReadValidation, funcResult1, funcResult2, ref ResultGsmStatus, resultGsmStatus, GSM_CONNECTION_STATUS.OFF);
                }
                finally { this._logger.FuncEnd(result, new { DoubleReadValidation = this._configurationExecution.EnableDoubleReadValidation, ExecuteResult1 = funcResult1, GsmStatus1 = ResultGsmStatus, ExecuteResult2 = funcResult2, GsmStatus2 = resultGsmStatus }); }
            }
            private FUNC_RESULT GSMConnectionTestBase(ref GSM_CONNECTION_STATUS ResultGsmStatus)
            {
                bool result = false;
                FUNC_RESULT funcResult = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMConnectionTestBase), FUNC_TYPE.UNCLASSIFIED);
                    funcResult = this.GSMConnectionTestBaseDll(FUNC_RESULT.SUCCESS, ref result);
                    funcResult = this.GSMConnectionTestBaseCheck(funcResult, result, ref ResultGsmStatus);
                    ResultGsmStatus = Helper.SetValue(funcResult, ResultGsmStatus, GSM_CONNECTION_STATUS.OFF);
                    return funcResult;
                }
                finally { this._logger.FuncEnd(funcResult, new { GSMStatus = ResultGsmStatus }); }
            }
            private FUNC_RESULT GSMConnectionTestBaseDll(FUNC_RESULT FuncResult, ref bool Result)
            {
                if (FuncResult != FUNC_RESULT.SUCCESS) return FuncResult;
                FUNC_RESULT funcResult = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMConnectionTestBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    Result = this._dllWrapper.GsmIsConnect();
                    return funcResult = this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS);
                }
                finally { this._logger.FuncEnd(funcResult, new { GSMStatusResult = Result }); }
            }
            private FUNC_RESULT GSMConnectionTestBaseCheck(FUNC_RESULT FuncResult, bool Result, ref GSM_CONNECTION_STATUS ResultGsmStatus)
            {
                if (FuncResult != FUNC_RESULT.SUCCESS) { ResultGsmStatus = GSM_CONNECTION_STATUS.OFF; return FuncResult; }
                if (Result) { ResultGsmStatus = GSM_CONNECTION_STATUS.ON; return FUNC_RESULT.SUCCESS; }
                else { ResultGsmStatus = GSM_CONNECTION_STATUS.OFF; return FUNC_RESULT.FAIL; }
            }

            /// <summary>
            /// Gets the modem IMEI.
            /// </summary>
            /// <returns>
            /// SUCCESS if the IMEI was retrieved and validated successfully; otherwise, the corresponding failure result.
            /// </returns>
            /// <remarks>
            /// Calls IMEI(ref string, bool) with:
            /// - IMEI: Initialized to CommonDefinitions.STRING_INVALID.
            /// - InternalValueSet: true. Updates Runtime.Properties.Hardware.IMEI
            ///   with the retrieved value. On failure, the Runtime value is set to STRING_INVALID.
            /// </remarks>
            internal FUNC_RESULT IMEI() { string IMEI = CommonDefinitions.STRING_INVALID; return this.IMEI(ref IMEI, InternalValueSet: true); }
            /// <summary>
            /// Gets the modem IMEI.
            /// </summary>
            /// <param name="IMEI">
            /// Receives the retrieved IMEI. The value is set to STRING_INVALID on failure.
            /// </param>
            /// <param name="InternalValueSet">
            /// Determines whether Runtime.Properties.Hardware.IMEI is updated.
            /// When true, the Runtime property is updated according to the operation result.
            /// When false, its existing value is retained.
            /// </param>
            /// <returns>
            /// SUCCESS if the IMEI was retrieved and validated successfully; otherwise, the corresponding failure result.
            /// </returns>
            internal FUNC_RESULT IMEI(ref string IMEI, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.IMEI), FUNC_TYPE.UNCLASSIFIED);
                    result = this.IMEIExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.NORMAL, (int)OPERATION_DELAY_MS.NORMAL_LONG, ref IMEI);
                    IMEI = Helper.SetValue(result, IMEI, CommonDefinitions.STRING_INVALID);
                    this._runtimeHardware.IMEI = Helper.SetInternalValue(result, InternalValueSet, IMEI, CommonDefinitions.STRING_INVALID, this._runtimeHardware.IMEI);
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
            /// Gets the modem software version.
            /// </summary>
            /// <returns>
            /// SUCCESS if the software version was retrieved successfully; otherwise, the corresponding failure result.
            /// </returns>
            /// <remarks>
            /// Calls SoftwareVersion(ref string, bool) with:
            /// - SoftwareVersion: Initialized to CommonDefinitions.STRING_INVALID.
            /// - InternalValueSet: true. Updates Runtime.Properties.Hardware.SoftwareVersion
            ///   with the retrieved value. On failure, the Runtime value is set to STRING_INVALID.
            /// </remarks>
            internal FUNC_RESULT SoftwareVersion() { string SoftwareVersion = CommonDefinitions.STRING_INVALID; return this.SoftwareVersion(ref SoftwareVersion, InternalValueSet: true); }
            /// <summary>
            /// Gets the modem software version.
            /// </summary>
            /// <param name="SoftwareVersion">
            /// Receives the retrieved software version. The value is set to STRING_INVALID on failure.
            /// </param>
            /// <param name="InternalValueSet">
            /// Determines whether Runtime.Properties.Hardware.SoftwareVersion is updated.
            /// When true, the Runtime property is updated according to the operation result.
            /// When false, its existing value is retained.
            /// </param>
            /// <returns>
            /// SUCCESS if the software version was retrieved successfully; otherwise, the corresponding failure result.
            /// </returns>
            internal FUNC_RESULT SoftwareVersion(ref string SoftwareVersion, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SoftwareVersion), FUNC_TYPE.UNCLASSIFIED);
                    result = this.SoftwareVersionExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.FAST, (int)OPERATION_DELAY_MS.SHORT, ref SoftwareVersion);
                    SoftwareVersion = Helper.SetValue(result, SoftwareVersion, CommonDefinitions.STRING_INVALID);
                    this._runtimeHardware.SoftwareVersion = Helper.SetInternalValue(result, InternalValueSet, SoftwareVersion, CommonDefinitions.STRING_INVALID, this._runtimeHardware.SoftwareVersion);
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
            /// Gets the modem hardware model.
            /// </summary>
            /// <returns>
            /// SUCCESS if the hardware model was retrieved successfully; otherwise, the corresponding failure result.
            /// </returns>
            /// <remarks>
            /// Calls HardwareModel(ref string, bool) with:
            /// - HardwareModel: Initialized to CommonDefinitions.STRING_INVALID.
            /// - InternalValueSet: true. Updates Runtime.Properties.Hardware.HardwareModel
            ///   with the retrieved value. On failure, the Runtime value is set to STRING_INVALID.
            /// </remarks>
            internal FUNC_RESULT HardwareModel() { string HardwareModel = CommonDefinitions.STRING_INVALID; return this.HardwareModel(ref HardwareModel, InternalValueSet: true); }
            /// <summary>
            /// Gets the modem hardware model.
            /// </summary>
            /// <param name="HardwareModel">
            /// Receives the retrieved hardware model. The value is set to STRING_INVALID on failure.
            /// </param>
            /// <param name="InternalValueSet">
            /// Determines whether Runtime.Properties.Hardware.HardwareModel is updated.
            /// When true, the Runtime property is updated according to the operation result.
            /// When false, its existing value is retained.
            /// </param>
            /// <returns>
            /// SUCCESS if the hardware model was retrieved successfully; otherwise, the corresponding failure result.
            /// </returns>
            internal FUNC_RESULT HardwareModel(ref string HardwareModel, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.HardwareModel), FUNC_TYPE.UNCLASSIFIED);
                    result = this.HardwareModelExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.FAST, (int)OPERATION_DELAY_MS.SHORT, ref HardwareModel);
                    HardwareModel = Helper.SetValue(result, HardwareModel, CommonDefinitions.STRING_INVALID);
                    this._runtimeHardware.HardwareModel = Helper.SetInternalValue(result, InternalValueSet, HardwareModel, CommonDefinitions.STRING_INVALID, this._runtimeHardware.HardwareModel);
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
                        if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult2 == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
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
            /// Gets the current date and time reported by the GSM modem.
            /// </summary>
            /// <returns>
            /// SUCCESS if the date and time were retrieved successfully; otherwise, the corresponding failure result.
            /// </returns>
            /// <remarks>
            /// Calls GSMDateTimeGet(ref string, bool) with:
            /// - GSMDateTime: Initialized to CommonDefinitions.STRING_INVALID.
            /// - InternalValueSet: true. Updates Runtime.Properties.Hardware.GsmDateTime
            ///   with the retrieved value. On failure, the Runtime value is set to STRING_INVALID.
            /// </remarks>
            internal FUNC_RESULT GSMDateTimeGet() { string GSMDateTime = CommonDefinitions.STRING_INVALID; return this.GSMDateTimeGet(ref GSMDateTime, InternalValueSet: true); }
            /// <summary>
            /// Gets the current date and time reported by the GSM modem.
            /// </summary>
            /// <param name="GSMDateTime">
            /// Receives the date and time string returned by the modem.
            /// The value is set to STRING_INVALID on failure.
            /// </param>
            /// <param name="InternalValueSet">
            /// Determines whether Runtime.Properties.Hardware.GsmDateTime is updated.
            /// When true, the Runtime property is updated according to the operation result.
            /// When false, its existing value is retained.
            /// </param>
            /// <returns>
            /// SUCCESS if the date and time were retrieved successfully; otherwise, the corresponding failure result.
            /// </returns>
            internal FUNC_RESULT GSMDateTimeGet(ref string GSMDateTime, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.GSMDateTimeGet), FUNC_TYPE.UNCLASSIFIED);
                    result = this.GSMDateTimeGetExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.FAST, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref GSMDateTime);
                    GSMDateTime = Helper.SetValue(result, GSMDateTime, CommonDefinitions.STRING_INVALID);
                    this._runtimeHardware.GsmDateTime = Helper.SetInternalValue(result, InternalValueSet, GSMDateTime, CommonDefinitions.STRING_INVALID, this._runtimeHardware.GsmDateTime);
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
                        if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult2 == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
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
            /// Sets the date and time of the GSM modem.
            /// </summary>
            /// <param name="GSM_Year">The year to set.</param>
            /// <param name="GSM_Month">The month to set.</param>
            /// <param name="GSM_Day">The day of the month to set.</param>
            /// <param name="GSM_Hour">The hour to set.</param>
            /// <param name="GSM_Minute">The minute to set.</param>
            /// <param name="GSM_Second">The second to set.</param>
            /// <param name="CheckDateTime">
            /// Determines whether the modem date and time are read back after setting.
            /// When true, GSMDateTimeGet is executed and its result is used to update Runtime.
            /// When false, no read-back verification is performed.
            /// </param>
            /// <param name="InternalValueSet">
            /// Determines whether Runtime.Properties.Hardware.GsmDateTime is updated.
            /// This parameter takes effect when CheckDateTime is enabled.
            /// When true, the Runtime property is updated according to the read-back result.
            /// When false, its existing value is retained.
            /// </param>
            /// <returns>
            /// SUCCESS if the date and time are set successfully and any enabled verification succeeds;
            /// otherwise, the corresponding failure result.
            /// </returns>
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
                        this._runtimeHardware.GsmDateTime = Helper.SetInternalValue(result, InternalValueSet, dateTime, CommonDefinitions.STRING_INVALID, this._runtimeHardware.GsmDateTime);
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

        /// <summary>
        /// SIM Methods
        /// </summary>
        internal sealed partial class Properties
        {
            /// <summary>
            /// Gets the SIM card identifier.
            /// </summary>
            /// <returns>
            /// SUCCESS if the SIM ID was retrieved and validated successfully; otherwise, the corresponding failure result.
            /// </returns>
            /// <remarks>
            /// Calls SimID(ref string, bool) with:
            /// - SimID: Initialized to CommonDefinitions.STRING_INVALID.
            /// - InternalValueSet: true. Updates Runtime.Properties.SIM.SIMID
            ///   with the retrieved value. On failure, the Runtime value is set to STRING_INVALID.
            /// </remarks>
            internal FUNC_RESULT SimID() { string SimID = CommonDefinitions.STRING_INVALID; return this.SimID(ref SimID, InternalValueSet: true); }
            /// <summary>
            /// Gets the SIM card identifier.
            /// </summary>
            /// <param name="SimID">
            /// Receives the retrieved SIM ID. The value is set to STRING_INVALID on failure.
            /// </param>
            /// <param name="InternalValueSet">
            /// Determines whether Runtime.Properties.SIM.SIMID is updated.
            /// When true, the Runtime property is updated according to the operation result.
            /// When false, its existing value is retained.
            /// </param>
            /// <returns>
            /// SUCCESS if the SIM ID was retrieved and validated successfully; otherwise, the corresponding failure result.
            /// </returns>
            internal FUNC_RESULT SimID(ref string SimID, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SimID), FUNC_TYPE.UNCLASSIFIED);
                    result = this.SimIDExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.NORMAL, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref SimID);
                    SimID = Helper.SetValue(result, SimID, CommonDefinitions.STRING_INVALID);
                    this._runtimeSIM.SIMID = Helper.SetInternalValue(result, InternalValueSet, SimID, CommonDefinitions.STRING_INVALID, this._runtimeSIM.SIMID);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { SimID = SimID }); }
            }
            private FUNC_RESULT SimIDExecute(FUNC_RESULT Result, int loopCount, int Delay, ref string SimID)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
                string simID = CommonDefinitions.STRING_INVALID;
                int resultCount = (int)FAIL_LIMIT.NUM_ERROR;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SimIDExecute), FUNC_TYPE.UNCLASSIFIED);
                    while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS))
                    {
                        Thread.Sleep(Delay);
                        if (funcResult1 != FUNC_RESULT.SUCCESS) { funcResult1 = this.SimIDBase(ref SimID); if (funcResult1 != FUNC_RESULT.SUCCESS && --resultCount <= 0) break; }
                        else if (this._configurationExecution.EnableDoubleReadValidation) funcResult2 = this.SimIDBase(ref simID);
                        else break;
                        if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult2 == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    }
                    return result = Helper.ExecuteReturn(this._configurationExecution.EnableDoubleReadValidation, funcResult1, funcResult2, ref SimID, simID, CommonDefinitions.STRING_INVALID);
                }
                finally { this._logger.FuncEnd(result, new { DoubleReadValidation = this._configurationExecution.EnableDoubleReadValidation, ExecuteResult1 = funcResult1, SimID1 = SimID, ExecuteResult2 = funcResult2, SimID2 = simID }); }
            }
            private FUNC_RESULT SimIDBase(ref string SimID)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SimIDBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.SimIDBaseDll(FUNC_RESULT.SUCCESS, ref SimID);
                    result = this.SimIDBaseCheck(result, SimID);
                    SimID = Helper.SetValue(result, SimID, CommonDefinitions.STRING_INVALID);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { SimID = SimID }); }
            }
            private FUNC_RESULT SimIDBaseDll(FUNC_RESULT Result, ref string SimID)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SimIDBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    if (this._dllWrapper.SimID(out SimID)) return result = FUNC_RESULT.SUCCESS;
                    if (this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS) == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    this._errorManager.ErrorSet(ERROR_CODE.SIM_ID, "SIM ID = " + SimID); return result = FUNC_RESULT.FAIL;
                }
                finally { this._logger.FuncEnd(result, new { SimID = SimID }); }
            }
            private FUNC_RESULT SimIDBaseCheck(FUNC_RESULT Result, string SimID)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                if (SimID.Length < SIM_ID_LEN_MIN || SimID.Length > SIM_ID_LEN_MAX) { this._errorManager.ErrorSet(ERROR_CODE.SIM_ID, "SIM ID = " + SimID + " , SIM ID Len = " + SimID.Length); return FUNC_RESULT.FAIL; }
                return FUNC_RESULT.SUCCESS;
            }

            /// <summary>
            /// Gets the national mobile identity associated with the SIM card.
            /// </summary>
            /// <returns>
            /// SUCCESS if the National Mobile ID was retrieved and validated successfully;
            /// otherwise, the corresponding failure result.
            /// </returns>
            /// <remarks>
            /// Calls NationalMobileID(ref string, bool) with:
            /// - NationalMobileID: Initialized to CommonDefinitions.STRING_INVALID.
            /// - InternalValueSet: true. Updates Runtime.Properties.SIM.NationalMobileID
            ///   with the retrieved value. On failure, the Runtime value is set to STRING_INVALID.
            /// </remarks>
            internal FUNC_RESULT NationalMobileID() { string NationalMobileID = CommonDefinitions.STRING_INVALID; return this.NationalMobileID(ref NationalMobileID, InternalValueSet: true); }
            /// <summary>
            /// Gets the national mobile identity associated with the SIM card.
            /// </summary>
            /// <param name="NationalMobileID">
            /// Receives the retrieved National Mobile ID. The value is set to STRING_INVALID on failure.
            /// </param>
            /// <param name="InternalValueSet">
            /// Determines whether Runtime.Properties.SIM.NationalMobileID is updated.
            /// When true, the Runtime property is updated according to the operation result.
            /// When false, its existing value is retained.
            /// </param>
            /// <returns>
            /// SUCCESS if the National Mobile ID was retrieved and validated successfully;
            /// otherwise, the corresponding failure result.
            /// </returns>
            internal FUNC_RESULT NationalMobileID(ref string NationalMobileID, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.NationalMobileID), FUNC_TYPE.UNCLASSIFIED);
                    result = this.NationalMobileIDExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.FAST, (int)OPERATION_DELAY_MS.SHORT, ref NationalMobileID);
                    NationalMobileID = Helper.SetValue(result, NationalMobileID, CommonDefinitions.STRING_INVALID);
                    this._runtimeSIM.NationalMobileID = Helper.SetInternalValue(result, InternalValueSet, NationalMobileID, CommonDefinitions.STRING_INVALID, this._runtimeSIM.NationalMobileID);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { NationalMobileID = NationalMobileID }); }
            }
            private FUNC_RESULT NationalMobileIDExecute(FUNC_RESULT Result, int loopCount, int Delay, ref string NationalMobileID)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
                string nationalMobileID = CommonDefinitions.STRING_INVALID;
                int resultCount = (int)FAIL_LIMIT.NUM_ERROR;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.NationalMobileIDExecute), FUNC_TYPE.UNCLASSIFIED);
                    while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS))
                    {
                        Thread.Sleep(Delay);
                        if (funcResult1 != FUNC_RESULT.SUCCESS) { funcResult1 = this.NationalMobileIDBase(ref NationalMobileID); if (funcResult1 != FUNC_RESULT.SUCCESS && --resultCount <= 0) break; }
                        else if (this._configurationExecution.EnableDoubleReadValidation) funcResult2 = this.NationalMobileIDBase(ref nationalMobileID);
                        else break;
                        if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult2 == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    }
                    return result = Helper.ExecuteReturn(this._configurationExecution.EnableDoubleReadValidation, funcResult1, funcResult2, ref NationalMobileID, nationalMobileID, CommonDefinitions.STRING_INVALID);
                }
                finally { this._logger.FuncEnd(result, new { DoubleReadValidation = this._configurationExecution.EnableDoubleReadValidation, ExecuteResult1 = funcResult1, NationalMobileID1 = NationalMobileID, ExecuteResult2 = funcResult2, NationalMobileID2 = nationalMobileID }); }
            }
            private FUNC_RESULT NationalMobileIDBase(ref string NationalMobileID)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.NationalMobileIDBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.NationalMobileIDBaseDll(FUNC_RESULT.SUCCESS, ref NationalMobileID);
                    result = this.NationalMobileIDBaseCheck(result, NationalMobileID);
                    NationalMobileID = Helper.SetValue(result, NationalMobileID, CommonDefinitions.STRING_INVALID);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { NationalMobileID = NationalMobileID }); }
            }
            private FUNC_RESULT NationalMobileIDBaseDll(FUNC_RESULT Result, ref string NationalMobileID)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.NationalMobileIDBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    if (this._dllWrapper.NationalMobileID(out NationalMobileID)) return result = FUNC_RESULT.SUCCESS;
                    if (this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS) == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    this._errorManager.ErrorSet(ERROR_CODE.NATIONAL_MOBILE_ID, "National Mobile ID = " + NationalMobileID); return result = FUNC_RESULT.FAIL;
                }
                finally { this._logger.FuncEnd(result, new { NationalMobileID = NationalMobileID }); }
            }
            private FUNC_RESULT NationalMobileIDBaseCheck(FUNC_RESULT Result, string NationalMobileID)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                if (NationalMobileID.Length < NATIONAL_MOBILE_ID_LEN_MIN || NationalMobileID.Length > NATIONAL_MOBILE_ID_LEN_MAX)
                { this._errorManager.ErrorSet(ERROR_CODE.NATIONAL_MOBILE_ID, "National Mobile ID = " + NationalMobileID + " , National Mobile ID Len = " + NationalMobileID.Length); return FUNC_RESULT.FAIL; }
                return FUNC_RESULT.SUCCESS;
            }

            /// <summary>
            /// Gets and validates the current SIM card status.
            /// </summary>
            /// <returns>
            /// SUCCESS if the SIM status was retrieved and is READY; otherwise, the corresponding failure result.
            /// </returns>
            /// <remarks>
            /// Calls SimStatus(ref CommonDefinitions.SIM_STATUS, bool) with:
            /// - SimStatus: Initialized to CommonDefinitions.SIM_STATUS.UNKNOWN.
            /// - InternalValueSet: true. Updates Runtime.Properties.SIM.SIMStatus
            ///   with the retrieved status. On failure, the Runtime value is set to IDENTITY_ERROR.
            /// </remarks>
            internal FUNC_RESULT SimStatus() { CommonDefinitions.SIM_STATUS SimStatus = CommonDefinitions.SIM_STATUS.UNKNOWN; return this.SimStatus(ref SimStatus, InternalValueSet: true); }
            /// <summary>
            /// Gets and validates the current SIM card status.
            /// </summary>
            /// <param name="SimStatus">
            /// Receives the SIM status. The value is set to IDENTITY_ERROR on failure.
            /// </param>
            /// <param name="InternalValueSet">
            /// Determines whether Runtime.Properties.SIM.SIMStatus is updated.
            /// When true, the Runtime property is updated according to the operation result.
            /// When false, its existing value is retained.
            /// </param>
            /// <returns>
            /// SUCCESS if the SIM status was retrieved and is READY; otherwise, the corresponding failure result.
            /// </returns>
            internal FUNC_RESULT SimStatus(ref CommonDefinitions.SIM_STATUS SimStatus, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SimStatus), FUNC_TYPE.UNCLASSIFIED);
                    result = this.SimStatusExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.FAST, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref SimStatus);
                    SimStatus = Helper.SetValue(result, SimStatus, CommonDefinitions.SIM_STATUS.IDENTITY_ERROR);
                    this._runtimeSIM.SIMStatus = Helper.SetInternalValue(result, InternalValueSet, SimStatus, CommonDefinitions.SIM_STATUS.IDENTITY_ERROR, this._runtimeSIM.SIMStatus);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { SimStatus = SimStatus }); }
            }
            private FUNC_RESULT SimStatusExecute(FUNC_RESULT Result, int loopCount, int Delay, ref CommonDefinitions.SIM_STATUS SimStatus)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
                CommonDefinitions.SIM_STATUS simStatus = CommonDefinitions.SIM_STATUS.UNKNOWN;
                int resultCount = (int)FAIL_LIMIT.NUM_ERROR;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SimStatusExecute), FUNC_TYPE.UNCLASSIFIED);
                    while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS))
                    {
                        Thread.Sleep(Delay);
                        if (funcResult1 != FUNC_RESULT.SUCCESS) { funcResult1 = this.SimStatusBase(ref SimStatus); if (funcResult1 != FUNC_RESULT.SUCCESS && --resultCount <= 0) break; }
                        else if (this._configurationExecution.EnableDoubleReadValidation) funcResult2 = this.SimStatusBase(ref simStatus);
                        else break;
                        if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult2 == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
                    }
                    return Helper.ExecuteReturn(this._configurationExecution.EnableDoubleReadValidation, funcResult1, funcResult2, ref SimStatus, simStatus, CommonDefinitions.SIM_STATUS.IDENTITY_ERROR);
                }
                finally { this._logger.FuncEnd(result, new { DoubleReadValidation = this._configurationExecution.EnableDoubleReadValidation, ExecuteResult1 = funcResult1, SimStatus1 = SimStatus, ExecuteResult2 = funcResult2, SimStatus2 = simStatus }); }
            }
            private FUNC_RESULT SimStatusBase(ref CommonDefinitions.SIM_STATUS SimStatus)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SimStatusBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.SimStatusBaseDll(FUNC_RESULT.SUCCESS, ref SimStatus);
                    result = this.SimStatusBaseCheck(result, SimStatus);
                    SimStatus = Helper.SetValue(result, SimStatus, CommonDefinitions.SIM_STATUS.IDENTITY_ERROR);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { SimStatus = SimStatus }); }
            }
            private FUNC_RESULT SimStatusBaseDll(FUNC_RESULT Result, ref CommonDefinitions.SIM_STATUS SimStatus)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SimStatusBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    if (this._dllWrapper.SimStatus(ref SimStatus)) return result = FUNC_RESULT.SUCCESS;
                    if (this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS) == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    this._errorManager.ErrorSet(ERROR_CODE.SIM_STATUS, "SIM Status = " + SimStatus.ToString()); return result = FUNC_RESULT.FAIL;
                }
                finally { this._logger.FuncEnd(result, new { SimStatus = SimStatus }); }
            }
            private FUNC_RESULT SimStatusBaseCheck(FUNC_RESULT Result, CommonDefinitions.SIM_STATUS SimStatus)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                if (SimStatus != CommonDefinitions.SIM_STATUS.READY) { this._errorManager.ErrorSet(ERROR_CODE.SIM_STATUS, "SIM Status = " + SimStatus.ToString()); return FUNC_RESULT.FAIL; }
                return FUNC_RESULT.SUCCESS;
            }
        }

        /// <summary>
        /// Network Methods
        /// </summary>
        internal sealed partial class Properties
        {
            /// <summary>
            /// Gets the current GSM modem signal level.
            /// </summary>
            /// <returns>
            /// SUCCESS if the signal level was retrieved and validated successfully;
            /// otherwise, the corresponding failure result.
            /// </returns>
            /// <remarks>
            /// Calls Signal(ref int, bool) with:
            /// - Signal: Initialized to CommonDefinitions.NUMBER_INVALID.
            /// - InternalValueSet: true. Updates Runtime.Properties.Network.ModemSignal
            ///   with the retrieved value. On failure, the Runtime value is set to NUMBER_INVALID.
            /// </remarks>
            internal FUNC_RESULT Signal() { int Signal = CommonDefinitions.NUMBER_INVALID; return this.Signal(ref Signal, InternalValueSet: true); }
            /// <summary>
            /// Gets the current GSM modem signal level.
            /// </summary>
            /// <param name="Signal">
            /// Receives the signal level. The value is set to NUMBER_INVALID on failure.
            /// </param>
            /// <param name="InternalValueSet">
            /// Determines whether Runtime.Properties.Network.ModemSignal is updated.
            /// When true, the Runtime property is updated according to the operation result.
            /// When false, its existing value is retained.
            /// </param>
            /// <returns>
            /// SUCCESS if the signal level was retrieved and validated successfully;
            /// otherwise, the corresponding failure result.
            /// </returns>
            internal FUNC_RESULT Signal(ref int Signal, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.Signal), FUNC_TYPE.UNCLASSIFIED);
                    result = this.SignalExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.NETWORK_DATA, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref Signal);
                    Signal = Helper.SetValue(result, Signal, CommonDefinitions.NUMBER_INVALID);
                    this._runtimeNetwork.ModemSignal = Helper.SetInternalValue(result, InternalValueSet, Signal, CommonDefinitions.NUMBER_INVALID, this._runtimeNetwork.ModemSignal);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { Signal = Signal }); }
            }
            private FUNC_RESULT SignalExecute(FUNC_RESULT Result, int loopCount, int Delay, ref int Signal)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SignalExecute), FUNC_TYPE.UNCLASSIFIED);
                    while (loopCount-- > 0 && result != FUNC_RESULT.SUCCESS)
                    {
                        Thread.Sleep(Delay);
                        result = this.SignalBase(ref Signal);
                        if (result == FUNC_RESULT.MAJOR_ERROR) return result;
                    }
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { Signal = Signal }); }
            }
            private FUNC_RESULT SignalBase(ref int Signal)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SignalBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.SignalBaseDll(FUNC_RESULT.SUCCESS, ref Signal);
                    result = SignalBaseCheck(result, Signal);
                    Signal = Helper.SetValue(result, Signal, CommonDefinitions.NUMBER_INVALID);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { Signal = Signal }); }
            }
            private FUNC_RESULT SignalBaseDll(FUNC_RESULT Result, ref int Signal)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SignalBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    if (this._dllWrapper.ModemSignal(ref Signal)) return result = FUNC_RESULT.SUCCESS;
                    if (this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS) == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    this._errorManager.ErrorSet(ERROR_CODE.GSM_SIGNAL, $"Signal = {Signal}"); return result = FUNC_RESULT.FAIL;
                }
                finally { this._logger.FuncEnd(result, new { Signal = Signal }); }
            }
            private FUNC_RESULT SignalBaseCheck(FUNC_RESULT Result, int Signal)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                if (Signal < SIGNAL_MIN || Signal > SIGNAL_MAX || Signal < this._configurationNetwork.SignalMinAcceptableValue)
                { this._errorManager.ErrorSet(ERROR_CODE.GSM_SIGNAL, $"Signal = {Signal}"); return FUNC_RESULT.FAIL; }
                return FUNC_RESULT.SUCCESS;
            }

            /// <summary>
            /// Gets the SMS service center address configured on the modem.
            /// </summary>
            /// <returns>
            /// SUCCESS if the SMS center address was retrieved successfully;
            /// otherwise, the corresponding failure result.
            /// </returns>
            /// <remarks>
            /// Calls SMSCenterGet(ref string, bool) with:
            /// - SMSCenter: Initialized to CommonDefinitions.STRING_INVALID.
            /// - InternalValueSet: true. Updates Runtime.Properties.Network.SMSCenter
            ///   with the retrieved value. On failure, the Runtime value is set to STRING_INVALID.
            /// </remarks>
            internal FUNC_RESULT SMSCenterGet() { string SMSCenter = CommonDefinitions.STRING_INVALID; return this.SMSCenterGet(ref SMSCenter, InternalValueSet: true); }
            /// <summary>
            /// Gets the SMS service center address configured on the modem.
            /// </summary>
            /// <param name="SMSCenter">
            /// Receives the SMS center address. The value is set to STRING_INVALID on failure.
            /// </param>
            /// <param name="InternalValueSet">
            /// Determines whether Runtime.Properties.Network.SMSCenter is updated.
            /// When true, the Runtime property is updated according to the operation result.
            /// When false, its existing value is retained.
            /// </param>
            /// <returns>
            /// SUCCESS if the SMS center address was retrieved successfully;
            /// otherwise, the corresponding failure result.
            /// </returns>
            internal FUNC_RESULT SMSCenterGet(ref string SMSCenter, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SMSCenterGet), FUNC_TYPE.UNCLASSIFIED);
                    result = this.SMSCenterGetExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.NETWORK_DATA, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref SMSCenter);
                    SMSCenter = Helper.SetValue(result, SMSCenter, CommonDefinitions.STRING_INVALID);
                    this._runtimeNetwork.SMSCenter = Helper.SetInternalValue(result, InternalValueSet, SMSCenter, CommonDefinitions.STRING_INVALID, this._runtimeNetwork.SMSCenter);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { SMSCenter = SMSCenter }); }
            }
            private FUNC_RESULT SMSCenterGetExecute(FUNC_RESULT Result, int loopCount, int Delay, ref string SmsCenter)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
                string smsCenter = CommonDefinitions.STRING_INVALID;
                int resultCount = (int)FAIL_LIMIT.NUM_ERROR;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SMSCenterGetExecute), FUNC_TYPE.UNCLASSIFIED);
                    while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS))
                    {
                        Thread.Sleep(Delay);
                        if (funcResult1 != FUNC_RESULT.SUCCESS) { funcResult1 = this.SMSCenterGetBase(ref SmsCenter); if (funcResult1 != FUNC_RESULT.SUCCESS && --resultCount <= 0) break; }
                        else if (this._configurationExecution.EnableDoubleReadValidation) funcResult2 = this.SMSCenterGetBase(ref smsCenter);
                        else break;
                        if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult2 == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    }
                    return result = Helper.ExecuteReturn(this._configurationExecution.EnableDoubleReadValidation, funcResult1, funcResult2, ref SmsCenter, smsCenter, CommonDefinitions.STRING_INVALID);
                }
                finally { this._logger.FuncEnd(result, new { DoubleReadValidation = this._configurationExecution.EnableDoubleReadValidation, ExecuteResult1 = funcResult1, SmsCenter1 = SmsCenter, ExecuteResult2 = funcResult2, SmsCenter2 = smsCenter }); }
            }
            private FUNC_RESULT SMSCenterGetBase(ref string SMSCenter)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SMSCenterGetBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.SMSCenterGetBaseDll(FUNC_RESULT.SUCCESS, ref SMSCenter);
                    SMSCenter = Helper.SetValue(result, SMSCenter, CommonDefinitions.STRING_INVALID);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { SMSCenter = SMSCenter }); }
            }
            private FUNC_RESULT SMSCenterGetBaseDll(FUNC_RESULT Result, ref string SMSCenter)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SMSCenterGetBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    if (this._dllWrapper.SmsCenterGet(out SMSCenter)) return result = FUNC_RESULT.SUCCESS;
                    if (this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS) == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    this._errorManager.ErrorSet(ERROR_CODE.SMS_CENTER_GET, "SMS Center = " + SMSCenter); return result = FUNC_RESULT.FAIL;
                }
                finally { this._logger.FuncEnd(result, new { SMSCenter = SMSCenter }); }
            }

            /// <summary>
            /// Sets the SMS service center address on the modem.
            /// </summary>
            /// <param name="SMSCenter">
            /// The SMS service center address to set.
            /// </param>
            /// <param name="SMSCenterCheck">
            /// Determines whether the SMS center address is read back after setting.
            /// When true, SMSCenterGet is executed and the retrieved value is compared
            /// with the requested address. A mismatch results in MAJOR_ERROR.
            /// </param>
            /// <param name="InternalValueSet">
            /// Determines whether Runtime.Properties.Network.SMSCenter is updated.
            /// When true, the Runtime property is updated according to the operation result.
            /// When false, its existing value is retained.
            /// </param>
            /// <returns>
            /// SUCCESS if the address is set successfully and any enabled verification matches;
            /// otherwise, the corresponding failure result.
            /// </returns>
            internal FUNC_RESULT SMSCenterSet(string SMSCenter, bool SMSCenterCheck = true, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SMSCenterSet), FUNC_TYPE.UNCLASSIFIED);
                    result = this.SMSCenterSetExecute(FUNC_RESULT.SUCCESS, SMSCenter, (int)OPERATION_DELAY_MS.NORMAL_SHORT);
                    if (SMSCenterCheck)
                    {
                        string smsCenter = CommonDefinitions.STRING_INVALID;
                        result = this.SMSCenterGetExecute(result, (int)TRY_COUNT.NETWORK_DATA, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref smsCenter);
                        if (SMSCenter != smsCenter) result = FUNC_RESULT.MAJOR_ERROR;
                    }
                    this._runtimeNetwork.SMSCenter = Helper.SetInternalValue(result, InternalValueSet, SMSCenter, CommonDefinitions.STRING_INVALID, this._runtimeNetwork.SMSCenter);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { SMSCenter = SMSCenter }); }
            }
            private FUNC_RESULT SMSCenterSetExecute(FUNC_RESULT Result, string SMSCenter, int Delay)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SMSCenterSetExecute), FUNC_TYPE.UNCLASSIFIED);
                    Thread.Sleep(Delay);
                    return result = this.SMSCenterSetBase(SMSCenter);
                }
                finally { this._logger.FuncEnd(result); }
            }
            private FUNC_RESULT SMSCenterSetBase(string SMSCenter)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SMSCenterSetBase), FUNC_TYPE.UNCLASSIFIED);
                    return result = this.SMSCenterSetBaseDll(FUNC_RESULT.SUCCESS, SMSCenter);
                }
                finally { this._logger.FuncEnd(result); }
            }
            private FUNC_RESULT SMSCenterSetBaseDll(FUNC_RESULT Result, string SMSCenter)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.SMSCenterSetBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    this._dllWrapper.SmsCenterSet(SMSCenter);
                    return result = this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS);
                }
                finally { this._logger.FuncEnd(result); }
            }

            /// <summary>
            /// Gets the currently selected mobile network name.
            /// </summary>
            /// <returns>
            /// SUCCESS if the network name was retrieved successfully;
            /// otherwise, the corresponding failure result.
            /// </returns>
            /// <remarks>
            /// Calls NetworkNameGet(ref string, bool) with:
            /// - NetworkName: Initialized to CommonDefinitions.STRING_INVALID.
            /// - InternalValueSet: true. Updates Runtime.Properties.Network.NetworkName
            ///   with the retrieved value. On failure, the Runtime value is set to STRING_INVALID.
            /// </remarks>
            internal FUNC_RESULT NetworkNameGet() { string NetworkName = CommonDefinitions.STRING_INVALID; return this.NetworkNameGet(ref NetworkName, InternalValueSet: true); }
            /// <summary>
            /// Gets the currently selected mobile network name.
            /// </summary>
            /// <param name="NetworkName">
            /// Receives the retrieved network name. The value is set to STRING_INVALID on failure.
            /// </param>
            /// <param name="InternalValueSet">
            /// Determines whether Runtime.Properties.Network.NetworkName is updated.
            /// When true, the Runtime property is updated according to the operation result.
            /// When false, its existing value is retained.
            /// </param>
            /// <returns>
            /// SUCCESS if the network name was retrieved successfully;
            /// otherwise, the corresponding failure result.
            /// </returns>
            internal FUNC_RESULT NetworkNameGet(ref string NetworkName, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.NetworkNameGet), FUNC_TYPE.UNCLASSIFIED);
                    result = this.NetworkNameGetExecute(FUNC_RESULT.SUCCESS, (int)TRY_COUNT.NETWORK_DATA, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref NetworkName);
                    NetworkName = Helper.SetValue(result, NetworkName, CommonDefinitions.STRING_INVALID);
                    this._runtimeNetwork.NetworkName = Helper.SetInternalValue(result, InternalValueSet, NetworkName, CommonDefinitions.STRING_INVALID, this._runtimeNetwork.NetworkName);
                    return result;
                }
                finally { this._logger.FuncEnd(result); }
            }
            private FUNC_RESULT NetworkNameGetExecute(FUNC_RESULT Result, int loopCount, int Delay, ref string NetworkName)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT funcResult1 = FUNC_RESULT.UNKNOWN, funcResult2 = FUNC_RESULT.UNKNOWN;
                string networkName = CommonDefinitions.STRING_INVALID;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.NetworkNameGetExecute), FUNC_TYPE.UNCLASSIFIED);
                    while (loopCount-- > 0 && (funcResult1 != FUNC_RESULT.SUCCESS || funcResult2 != FUNC_RESULT.SUCCESS))
                    {
                        Thread.Sleep(Delay);
                        if (funcResult1 != FUNC_RESULT.SUCCESS) funcResult1 = this.NetworkNameGetBase(ref NetworkName);
                        else if (this._configurationExecution.EnableDoubleReadValidation) funcResult2 = this.NetworkNameGetBase(ref networkName);
                        else break;
                        if (funcResult1 == FUNC_RESULT.MAJOR_ERROR || funcResult2 == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    }
                    return result = Helper.ExecuteReturn(this._configurationExecution.EnableDoubleReadValidation, funcResult1, funcResult2, ref NetworkName, networkName, CommonDefinitions.STRING_INVALID);
                }
                finally { this._logger.FuncEnd(result, new { DoubleReadValidation = this._configurationExecution.EnableDoubleReadValidation, ExecuteResult1 = funcResult1, NetworkName1 = NetworkName, ExecuteResult2 = funcResult2, NetworkName2 = networkName }); }
            }
            private FUNC_RESULT NetworkNameGetBase(ref string NetworkName)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.NetworkNameGetBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.NetworkNameGetBaseDll(FUNC_RESULT.SUCCESS, ref NetworkName);
                    NetworkName = Helper.SetValue(result, NetworkName, CommonDefinitions.STRING_INVALID);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { NetworkName = NetworkName }); }
            }
            private FUNC_RESULT NetworkNameGetBaseDll(FUNC_RESULT Result, ref string NetworkName)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.NetworkNameGetBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    if (this._dllWrapper.SimNetworkGet(out NetworkName)) return result = FUNC_RESULT.SUCCESS;
                    if (this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS) == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    this._errorManager.ErrorSet(ERROR_CODE.NETWORK_NAME_GET, "Network Name = " + NetworkName); return result = FUNC_RESULT.FAIL;
                }
                finally { this._logger.FuncEnd(result, new { NetworkName = NetworkName }); }
            }

            /// <summary>
            /// Requests automatic mobile network selection by the modem.
            /// </summary>
            /// <param name="NetworkCheck">
            /// Determines whether the selected network name is retrieved after the selection request.
            /// When true, NetworkNameGet is executed to obtain the resulting network name.
            /// When false, no network-name read-back is performed.
            /// </param>
            /// <param name="InternalValueSet">
            /// Determines whether Runtime.Properties.Network.NetworkName is updated.
            /// This parameter takes effect when NetworkCheck is enabled.
            /// When true, the Runtime property is updated according to the read-back result.
            /// When false, its existing value is retained.
            /// </param>
            /// <returns>
            /// SUCCESS if automatic network selection succeeds and any enabled read-back succeeds;
            /// otherwise, the corresponding failure result.
            /// </returns>
            internal FUNC_RESULT NetworkAutoSelect(bool NetworkCheck = true, bool InternalValueSet = true)
            {
                string networkName = CommonDefinitions.STRING_INVALID;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.NetworkAutoSelect), FUNC_TYPE.UNCLASSIFIED);
                    result = this.NetworkAutoSelectExecute(FUNC_RESULT.SUCCESS, (int)OPERATION_DELAY_MS.NORMAL_SHORT);
                    if (NetworkCheck)
                    {
                        result = this.NetworkNameGetExecute(result, (int)TRY_COUNT.NETWORK_DATA, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref networkName);
                        this._runtimeNetwork.NetworkName = Helper.SetInternalValue(result, InternalValueSet, networkName, CommonDefinitions.STRING_INVALID, this._runtimeNetwork.NetworkName);
                    }
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { networkName = networkName }); }
            }
            private FUNC_RESULT NetworkAutoSelectExecute(FUNC_RESULT Result, int Delay)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.NetworkAutoSelectExecute), FUNC_TYPE.UNCLASSIFIED);
                    Thread.Sleep(Delay);
                    return result = this.NetworkAutoSelectBase();
                }
                finally { this._logger.FuncEnd(result); }
            }
            private FUNC_RESULT NetworkAutoSelectBase()
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.NetworkAutoSelectBase), FUNC_TYPE.UNCLASSIFIED);
                    return result = this.NetworkAutoSelectBaseDll(FUNC_RESULT.SUCCESS);
                }
                finally { this._logger.FuncEnd(result); }
            }
            private FUNC_RESULT NetworkAutoSelectBaseDll(FUNC_RESULT Result)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.NetworkAutoSelectBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    this._dllWrapper.SIMNetworkSelect();
                    return result = this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS);
                }
                finally { this._logger.FuncEnd(result); }
            }
        }
    }
}


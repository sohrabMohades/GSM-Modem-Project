using GSM.Core.Source.Common;
using GSM.Core.Source.DllWrapper;
using System;
using System.Threading;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        internal sealed class CommunicationConfiguration
        {
            private readonly Logger _logger;
            private readonly ManshoorGsmDllWrapper _dllWrapper;
            private readonly ErrorManager _errorManager;
            private readonly RuntimeATCommand _runtimeATCommand = new RuntimeATCommand();
            private readonly ConfigurationCommunication _configurationCommunication;
            internal CommunicationConfiguration(Logger logger, ManshoorGsmDllWrapper dllWrapper, ErrorManager errorManager, RuntimeATCommand runtimeATCommand, ConfigurationCommunication configurationCommunication)
            { this._logger = logger; this._dllWrapper = dllWrapper; this._errorManager = errorManager; this._runtimeATCommand = runtimeATCommand; this._configurationCommunication = configurationCommunication; }

            //Send Configuration Set
            internal FUNC_RESULT ConfigurationSet()
            { CommonDefinitions.SMS_TYPE SmsType = CommonDefinitions.SMS_TYPE.PERSIAN; CommonDefinitions.SMS_CHAR_MODE CharMode = CommonDefinitions.SMS_CHAR_MODE.UCS2; return this.ConfigurationSet(CharMode, SmsType); }
            internal FUNC_RESULT ConfigurationSet(CommonDefinitions.SMS_CHAR_MODE CharMode)
            {
                CommonDefinitions.SMS_TYPE SmsType;
                if (this._configurationCommunication.SmsType == CommonDefinitions.SMS_TYPE.UNKHOWN) SmsType = CommonDefinitions.SMS_TYPE.PERSIAN;
                else SmsType = this._configurationCommunication.SmsType;
                return this.ConfigurationSet(CharMode, SmsType);
            }
            internal FUNC_RESULT ConfigurationSet(CommonDefinitions.SMS_TYPE SmsType)
            {
                CommonDefinitions.SMS_CHAR_MODE CharMode;
                if (this._configurationCommunication.SmsCharMode == CommonDefinitions.SMS_CHAR_MODE.UNKHOWN) CharMode = CommonDefinitions.SMS_CHAR_MODE.UCS2;
                else CharMode = this._configurationCommunication.SmsCharMode;
                return this.ConfigurationSet(CharMode, SmsType);
            }
            internal FUNC_RESULT ConfigurationSet(CommonDefinitions.SMS_CHAR_MODE CharMode, CommonDefinitions.SMS_TYPE SmsType)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                if (CharMode != this._configurationCommunication.SmsCharMode) result = this.CharModeSet(CharMode, InternalValueSet: true);
                else if (this._configurationCommunication.SmsCharMode == CommonDefinitions.SMS_CHAR_MODE.UNKHOWN) result = FUNC_RESULT.FAIL;
                else result = FUNC_RESULT.SUCCESS;
                if (result == FUNC_RESULT.SUCCESS)
                    if (SmsType != this._configurationCommunication.SmsType) result = this.SmsTypeSet(SmsType, InternalValueSet: true);
                    else if (this._configurationCommunication.SmsType == CommonDefinitions.SMS_TYPE.UNKHOWN) result = FUNC_RESULT.FAIL;
                    else result = FUNC_RESULT.SUCCESS;
                return result;
            }

            //Char Mode Set
            private FUNC_RESULT CharModeSet(CommonDefinitions.SMS_CHAR_MODE CharMode, bool InternalValueSet)
            {
                FUNC_RESULT result = FUNC_RESULT.FAIL;
                try
                {
                    this._logger.FuncStart(nameof(this.CharModeSet), FUNC_TYPE.UNCLASSIFIED);
                    result = this.CharModeSetExecute(FUNC_RESULT.SUCCESS, CharMode, (int)OPERATION_DELAY_MS.NORMAL_SHORT);
                    this._configurationCommunication.SmsCharMode = Helper.SetInternalValue(result, InternalValueSet, CharMode, CommonDefinitions.SMS_CHAR_MODE.UNKHOWN, this._configurationCommunication.SmsCharMode);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { CharMode = CharMode }); }
            }
            private FUNC_RESULT CharModeSetExecute(FUNC_RESULT Result, CommonDefinitions.SMS_CHAR_MODE CharMode, int Delay)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.CharModeSetExecute), FUNC_TYPE.UNCLASSIFIED);
                    Thread.Sleep(Delay);
                    return result = this.CharModeSetBase(CharMode);
                }
                finally { this._logger.FuncEnd(result, new { CharMode = CharMode }); }
            }
            private FUNC_RESULT CharModeSetBase(CommonDefinitions.SMS_CHAR_MODE CharMode)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.CharModeSetBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.CharModeSetBaseInputCheck(FUNC_RESULT.SUCCESS, CharMode);
                    result = this.CharModeSetBaseDll(result, CharMode);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { CharMode = CharMode }); }
            }
            private FUNC_RESULT CharModeSetBaseInputCheck(FUNC_RESULT Result, CommonDefinitions.SMS_CHAR_MODE CharMode)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                if (CharMode == CommonDefinitions.SMS_CHAR_MODE.UNKHOWN)
                { this._errorManager.ErrorSet(ERROR_CODE.INVALID_INPUT, "CharMode = " + CharMode.ToString()); return FUNC_RESULT.MAJOR_ERROR; }
                return FUNC_RESULT.SUCCESS;
            }
            private FUNC_RESULT CharModeSetBaseDll(FUNC_RESULT Result, CommonDefinitions.SMS_CHAR_MODE CharMode)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.CharModeSetBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    this._dllWrapper.SmsCharModeSet(CharMode);
                    return result = this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS);
                }
                finally { this._logger.FuncEnd(result, new { CharMode = CharMode }); }
            }
            //End : Char Mode Set

            //Sms Type Set
            private FUNC_RESULT SmsTypeSet(CommonDefinitions.SMS_TYPE SmsType, bool InternalValueSet)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SmsTypeSet), FUNC_TYPE.UNCLASSIFIED);
                    result = this.SmsTypeSetExecute(FUNC_RESULT.SUCCESS, SmsType, (int)OPERATION_DELAY_MS.NORMAL_SHORT);
                    this._configurationCommunication.SmsType = Helper.SetInternalValue(result, InternalValueSet, SmsType, CommonDefinitions.SMS_TYPE.UNKHOWN, this._configurationCommunication.SmsType);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { SmsType = SmsType }); }
            }
            private FUNC_RESULT SmsTypeSetExecute(FUNC_RESULT Result, CommonDefinitions.SMS_TYPE SmsType, int Delay)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SmsTypeSetExecute), FUNC_TYPE.UNCLASSIFIED);
                    Thread.Sleep(Delay);
                    return result = this.SmsTypeSetBase(SmsType);
                }
                finally { this._logger.FuncEnd(result, new { SmsType = SmsType }); }
            }
            private FUNC_RESULT SmsTypeSetBase(CommonDefinitions.SMS_TYPE SmsType)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SmsTypeSetBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.SmsTypeSetBaseInputCheck(FUNC_RESULT.SUCCESS, SmsType);
                    return result = this.SmsTypeSetBaseDll(result, SmsType);
                }
                finally { this._logger.FuncEnd(result, new { SmsType = SmsType }); }
            }
            private FUNC_RESULT SmsTypeSetBaseInputCheck(FUNC_RESULT Result, CommonDefinitions.SMS_TYPE SmsType)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                if (SmsType == CommonDefinitions.SMS_TYPE.UNKHOWN)
                { this._errorManager.ErrorSet(ERROR_CODE.INVALID_INPUT, "SmsType = " + SmsType.ToString()); return FUNC_RESULT.MAJOR_ERROR; }
                return FUNC_RESULT.SUCCESS;
            }
            private FUNC_RESULT SmsTypeSetBaseDll(FUNC_RESULT Result, CommonDefinitions.SMS_TYPE SmsType)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SmsTypeSetBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    this._dllWrapper.SmsPDUModeSet(SmsType);
                    return result = this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS);
                }
                finally { this._logger.FuncEnd(result, new { SmsType = SmsType }); }
            }
        }
    }
}
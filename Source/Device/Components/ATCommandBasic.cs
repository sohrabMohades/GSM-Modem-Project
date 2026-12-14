using GSM.Core.Source.Common;
using GSM.Core.Source.DllWrapper;
using System;
using System.Threading;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        internal sealed class ATCommandBasic
        {
            private readonly Logger _logger;
            private readonly ManshoorGsmDllWrapper _dllWrapper;
            private readonly ErrorManager _errorManager;
            private readonly RuntimeATCommand _runtimeATCommand = new RuntimeATCommand();
            private readonly ConfigurationCommunication _configurationCommunication;
            internal ATCommandBasic(Logger logger, ManshoorGsmDllWrapper dllWrapper, ErrorManager errorManager, RuntimeATCommand runtimeATCommand, ConfigurationCommunication configurationCommunication)
            { this._logger = logger; this._dllWrapper = dllWrapper; this._errorManager = errorManager; this._runtimeATCommand = runtimeATCommand; this._configurationCommunication = configurationCommunication; }

            //AT Command Delay Set
            internal FUNC_RESULT ATCommandDelay(int ATCommandDelay, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.ATCommandDelay), FUNC_TYPE.UNCLASSIFIED);
                    result = FUNC_RESULT.SUCCESS;
                    result = this.ATCommandDelayExecute(result, ATCommandDelay, (int)OPERATION_DELAY_MS.NORMAL_SHORT);
                    this._configurationCommunication.AtCommandDelay = Helper.SetInternalValue(result, InternalValueSet, ATCommandDelay, CommonDefinitions.NUMBER_INVALID, this._configurationCommunication.AtCommandDelay);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { ATCommandDelay = ATCommandDelay }); }
            }
            private FUNC_RESULT ATCommandDelayExecute(FUNC_RESULT Result, int ATCommandDelay, int Delay)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.ATCommandDelayExecute), FUNC_TYPE.UNCLASSIFIED);
                    Thread.Sleep(Delay);
                    return result = this.ATCommandDelayBase(ATCommandDelay);
                }
                finally { this._logger.FuncEnd(result, new { ATCommandDelay = ATCommandDelay }); }
            }
            private FUNC_RESULT ATCommandDelayBase(int ATCommandDelay)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.ATCommandDelayBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.ATCommandDelayBaseCheck(FUNC_RESULT.SUCCESS, ATCommandDelay);
                    result = this.ATCommandDelayBaseDll(result, ATCommandDelay);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { ATCommandDelay = ATCommandDelay }); }
            }
            private FUNC_RESULT ATCommandDelayBaseCheck(FUNC_RESULT Result, int ATCommandDelay)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                if (ATCommandDelay < AT_COMMAND_DELAY_MIN || ATCommandDelay > AT_COMMAND_DELAY_MAX)
                { this._errorManager.ErrorSet(ERROR_CODE.INVALID_INPUT, $"ATCommandDelay = {ATCommandDelay}"); return FUNC_RESULT.MAJOR_ERROR; }
                return FUNC_RESULT.SUCCESS;
            }
            private FUNC_RESULT ATCommandDelayBaseDll(FUNC_RESULT Result, int ATCommandDelay)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.ATCommandDelayBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    this._dllWrapper.ATCommandDelaySet(ATCommandDelay);
                    return result = this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS);
                }
                finally { this._logger.FuncEnd(result, new { ATCommandDelay = ATCommandDelay }); }
            }

            //AT Command Send
            internal FUNC_RESULT ATCommand(string ATCommand)
            { string ATCommandResult = CommonDefinitions.STRING_INVALID; int ATCommandResultLen = 0; return this.ATCommand(ATCommand, ref ATCommandResult, ref ATCommandResultLen, InternalValueSet: true); }
            internal FUNC_RESULT ATCommand(string ATCommand, ref string ATCommandResult, ref int ATCommandResultLen, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.ATCommand), FUNC_TYPE.UNCLASSIFIED);
                    result = this.ATCommandExecute(FUNC_RESULT.SUCCESS, ATCommand, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref ATCommandResult, ref ATCommandResultLen);
                    ATCommandResult = Helper.SetValue(result, ATCommandResult, CommonDefinitions.STRING_INVALID);
                    ATCommandResultLen = Helper.SetValue(result, ATCommandResultLen, CommonDefinitions.NUMBER_INVALID);
                    this._runtimeATCommand.Result = Helper.SetInternalValue(result, InternalValueSet, ATCommandResult, CommonDefinitions.STRING_INVALID, this._runtimeATCommand.Result);
                    this._runtimeATCommand.ResultLen = Helper.SetInternalValue(result, InternalValueSet, ATCommandResultLen, CommonDefinitions.NUMBER_INVALID, this._runtimeATCommand.ResultLen);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { ATCommand = ATCommand, ATCommandResult = ATCommandResult, ATCommandResultLen = ATCommandResultLen }); }
            }
            private FUNC_RESULT ATCommandExecute(FUNC_RESULT Result, string ATCommand, int Delay, ref string ATCommandResult, ref int ATCommandResultLen)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.ATCommandExecute), FUNC_TYPE.UNCLASSIFIED);
                    Thread.Sleep(Delay);
                    return result = this.ATCommandBase(ATCommand, ref ATCommandResult, ref ATCommandResultLen);
                }
                finally { this._logger.FuncEnd(result, new { ATCommand = ATCommand, ATCommandResult = ATCommandResult, ATCommandResultLen = ATCommandResultLen }); }
            }
            private FUNC_RESULT ATCommandBase(string ATCommand, ref string ATCommandResult, ref int ATCommandResultLen)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.ATCommandBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.ATCommandBaseDll(FUNC_RESULT.SUCCESS, ATCommand, ref ATCommandResult, ref ATCommandResultLen);
                    ATCommandResult = Helper.SetValue(result, ATCommandResult, CommonDefinitions.STRING_INVALID);
                    ATCommandResultLen = Helper.SetValue(result, ATCommandResultLen, CommonDefinitions.NUMBER_INVALID);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { ATCommand = ATCommand, ATCommandResult = ATCommandResult, ATCommandResultLen = ATCommandResultLen }); }
            }
            private FUNC_RESULT ATCommandBaseDll(FUNC_RESULT Result, string ATCommand, ref string ATCommandResult, ref int ATCommandResultLen)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.ATCommandBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    this._dllWrapper.ATCommandSend(ATCommand, ref ATCommandResultLen, out ATCommandResult);
                    return result = this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS);
                }
                finally { this._logger.FuncEnd(result, new { ATCommand = ATCommand, ATCommandResult = ATCommandResult, ATCommandResultLen = ATCommandResultLen }); }
            }
        }
    }
}

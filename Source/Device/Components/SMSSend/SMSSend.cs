using GSM.Core.Source.Common;
using GSM.Core.Source.DllWrapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace GSM.Core.Source.Device
{
    internal partial class Device : IDisposable
    {
        internal sealed partial class SMSSend
        {
            private readonly Logger _logger;
            private readonly StateManager _stateManager;
            private readonly ManshoorGsmDllWrapper _dllWrapper;
            private readonly ErrorManager _errorManager;
            private readonly CommunicationConfiguration _communicationConfiguration;
            private readonly ConfigurationSMS _configurationSMS;
            private readonly RuntimePropertiesNetwork _runtimeNetwork;
            internal SMSSend(Logger logger, StateManager stateManager, ManshoorGsmDllWrapper dllWrapper, ErrorManager errorManager, CommunicationConfiguration communicationConfiguration, ConfigurationSMS configurationSMS, RuntimePropertiesNetwork runtimeNetwork)
            { this._logger = logger;this._stateManager = stateManager; this._dllWrapper = dllWrapper; this._errorManager = errorManager;this._communicationConfiguration = communicationConfiguration; this._configurationSMS = configurationSMS; this._runtimeNetwork = runtimeNetwork; }

            //SMS Send
            internal FUNC_RESULT Send(string PhoneNumber, string SmsText, ref List<string> SMSReference)
            {
                SmsSendData smsSendData = new SmsSendData();
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.Send), FUNC_TYPE.UNCLASSIFIED);
                    //----------------- ADD -> execute char mode and pdu mode  from confige
                    result = this._communicationConfiguration.ConfigurationSet();
                    result = (result == FUNC_RESULT.SUCCESS) ? this.DataInitial(ref smsSendData, PhoneNumber, SmsText) : result;
                    if (result == FUNC_RESULT.SUCCESS)
                    {
                        result = this.Send(smsSendData, ref SMSReference);
                        this._stateManager.SmsSendFlagsUpdate(result);
                    }
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { PhoneNumber = PhoneNumber, SmsText = SmsText, SMSReference = SMSReference }); }
            }

            //SMS Send
            private FUNC_RESULT Send(SmsSendData smsSendData, ref List<string> SMSReference)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.Send), FUNC_TYPE.UNCLASSIFIED);
                    return result = this.SendExecute(smsSendData, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref SMSReference);
                }
                finally { this._logger.FuncEnd(result, new { smsSendData = smsSendData, SMSReference = SMSReference }); }
            }
            private FUNC_RESULT SendExecute(SmsSendData smsSendData, int Delay, ref List<string> SMSReference)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SendExecute), FUNC_TYPE.UNCLASSIFIED);
                    Thread.Sleep(Delay);
                    return result = this.SendBase(smsSendData, ref SMSReference);
                }
                finally { this._logger.FuncEnd(result, new { smsSendData = smsSendData, SMSReference = SMSReference }); }
            }
            private FUNC_RESULT SendBase(SmsSendData smsSendData, ref List<string> SMSReference)
            {
                string smsSendResultRaw = string.Empty;
                SMSReference = new List<string>();
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SendBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.SendBaseDll(smsSendData, ref smsSendResultRaw);
                    result = this.SendBaseCheck(result, smsSendResultRaw, ref SMSReference);
                    SMSReference = Helper.SetValue(result, SMSReference, new List<string>());
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { smsSendData = smsSendData, SMSReference = SMSReference }); }
            }
            private FUNC_RESULT SendBaseDll(SmsSendData smsSendData, ref string ResultStr)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SendBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    this._dllWrapper.SmsSend(out ResultStr, smsSendData.PhoneNumber, smsSendData.SmsText, smsSendData.DeliveryReport, smsSendData.SendInterval,
                                         smsSendData.RetryTimes, (int)smsSendData.SmsValidity, smsSendData.SmsReference, smsSendData.SmsCenter);
                    return result = this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS);
                }
                finally { this._logger.FuncEnd(result, new { smsSendData = smsSendData, ResultStr = ResultStr }); }
            }
            private FUNC_RESULT SendBaseCheck(FUNC_RESULT Result, string SmsSendResultRaw, ref List<string> SMSReference)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                string errorMessage = string.Empty;
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SendBaseCheck), FUNC_TYPE.UNCLASSIFIED);
                    if ((result = this.ParseSmsSendResult(SmsSendResultRaw, ref SMSReference, ref errorMessage)) != FUNC_RESULT.SUCCESS)
                        this._errorManager.ErrorSet(ERROR_CODE.SEND_SMS_RESULT, errorMessage);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { SmsSendResultRaw = SmsSendResultRaw, SMSReference = SMSReference }); }
            }

            //Helper Functions
            private FUNC_RESULT DataInitial(ref SmsSendData smsSendData, string PhoneNumber, string SmsText)
            {
                string phoneNumber = CommonDefinitions.STRING_INVALID;
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.DataInitial), FUNC_TYPE.UNCLASSIFIED);
                    this.DataDefault(ref smsSendData);
                    result = this.NormalizePhoneNumber(PhoneNumber, this._configurationSMS.CountryCode, ref phoneNumber);
                    result = this.SmsTextCheck(result, SmsText);
                    this.DataSetValue(result, ref smsSendData, phoneNumber, SmsText);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { smsSendData = smsSendData, PhoneNumber = PhoneNumber , SmsText  = SmsText }); }
            }
            private void DataDefault(ref SmsSendData smsSendData)
            {
                smsSendData = new SmsSendData();
                smsSendData.PhoneNumber = CommonDefinitions.STRING_INVALID;
                smsSendData.SmsText = CommonDefinitions.STRING_INVALID;
                smsSendData.DeliveryReport = this._configurationSMS.DeliveryReport;
                smsSendData.SendInterval = this._configurationSMS.SendInterval;
                smsSendData.RetryTimes = this._configurationSMS.RetryTimes;
                smsSendData.SmsValidity = this._configurationSMS.SmsValidity;
                smsSendData.SmsReference = this._configurationSMS.SmsReference;
                smsSendData.SmsCenter = this._runtimeNetwork.SMSCenter;
            }
            private FUNC_RESULT NormalizePhoneNumber(string PhoneNumber, string countryCodeStr, ref string resultStr)
            {
                resultStr = CommonDefinitions.STRING_INVALID;
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.NormalizePhoneNumber), FUNC_TYPE.UNCLASSIFIED);
                    if (string.IsNullOrWhiteSpace(PhoneNumber))
                    { this._errorManager.ErrorSet(ERROR_CODE.SEND_SMS_INPUT, $"{nameof(this.NormalizePhoneNumber)} - Phone Number = {PhoneNumber} . INVALID"); return result = FUNC_RESULT.MAJOR_ERROR; }
                    PhoneNumber = PhoneNumber.Trim();
                    switch (PhoneNumber.Length)
                    {
                        // 9121234567 -> +989121234567
                        case 10:
                            if (PhoneNumber.All(char.IsDigit) && PhoneNumber[0] != '0') { resultStr = countryCodeStr + PhoneNumber; return result = FUNC_RESULT.SUCCESS; }
                            break;
                        // 09121234567 -> +989121234567
                        case 11:
                            if (PhoneNumber.All(char.IsDigit) && PhoneNumber[0] == '0') { resultStr = countryCodeStr + PhoneNumber.Substring(1); return result = FUNC_RESULT.SUCCESS; }
                            break;
                        // 989121234567 -> +989121234567
                        case 12:
                            if (PhoneNumber.All(char.IsDigit)) { resultStr = "+" + PhoneNumber; return result = FUNC_RESULT.SUCCESS; }
                            break;
                        // +989121234567 -> +989121234567
                        case 13:
                            if (PhoneNumber[0] == '+' && PhoneNumber.Skip(1).All(char.IsDigit)) { resultStr = PhoneNumber; return result = FUNC_RESULT.SUCCESS; }
                            break;
                        // 00989121234567 -> +989121234567
                        case 14:
                            if (PhoneNumber.StartsWith("00") && PhoneNumber.Skip(2).All(char.IsDigit)) { resultStr = "+" + PhoneNumber.Substring(2); return result = FUNC_RESULT.SUCCESS; }
                            break;
                    }
                    this._errorManager.ErrorSet(ERROR_CODE.SEND_SMS_INPUT, $"{nameof(this.NormalizePhoneNumber)} - Phone Number = {PhoneNumber} . INVALID"); return result = FUNC_RESULT.MAJOR_ERROR;
                }
                finally { this._logger.FuncEnd(result, new { PhoneNumber = PhoneNumber, countryCodeStr = countryCodeStr, resultStr = resultStr }); }
            }
            private FUNC_RESULT SmsTextCheck(FUNC_RESULT Result, string SmsText)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                if (!string.IsNullOrEmpty(SmsText)) return FUNC_RESULT.SUCCESS;
                else
                { this._errorManager.ErrorSet(ERROR_CODE.SEND_SMS_INPUT, $"{nameof(this.SmsTextCheck)} - SMS Text = {SmsText} . INVALID"); return FUNC_RESULT.MAJOR_ERROR; }
            }
            private void DataSetValue(FUNC_RESULT Result, ref SmsSendData smsSendData, string PhoneNumber, string SmsText)
            {
                if (Result != FUNC_RESULT.SUCCESS) return;
                smsSendData.PhoneNumber = PhoneNumber;
                smsSendData.SmsText = SmsText;
            }
        }
    }
}
using GSM.Core.Source.Common;
using GSM.Core.Source.DllWrapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        internal sealed partial class SMSSendTypes
        {
            private readonly Logger _logger;
            private readonly ManshoorGsmDllWrapper _dllWrapper;
            private readonly ErrorManager _errorManager;
            private readonly ConfigurationSMS _configurationSMS;
            private readonly RuntimePropertiesNetwork _runtimeNetwork;
            internal SMSSendTypes(Logger logger, ManshoorGsmDllWrapper dllWrapper, ErrorManager errorManager, ConfigurationSMS configurationSMS, RuntimePropertiesNetwork runtimeNetwork)
            { this._logger = logger; this._dllWrapper = dllWrapper; this._errorManager = errorManager; this._configurationSMS = configurationSMS; this._runtimeNetwork = runtimeNetwork; }

            //SMS Send
            internal FUNC_RESULT SMSSend(SmsSendData smsSendData, ref List<string> SMSReference)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SMSSend), FUNC_TYPE.UNCLASSIFIED);
                    return result = this.SMSSendExecute(smsSendData, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref SMSReference);
                }
                finally { this._logger.FuncEnd(result, new { smsSendData = smsSendData, SMSReference = SMSReference }); }
            }
            private FUNC_RESULT SMSSendExecute(SmsSendData smsSendData, int Delay, ref List<string> SMSReference)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SMSSendExecute), FUNC_TYPE.UNCLASSIFIED);
                    Thread.Sleep(Delay);
                    return result = this.SMSSendBase(smsSendData, ref SMSReference);
                }
                finally { this._logger.FuncEnd(result, new { smsSendData = smsSendData, SMSReference = SMSReference }); }
            }
            private FUNC_RESULT SMSSendBase(SmsSendData smsSendData, ref List<string> SMSReference)
            {
                string smsSendResultRaw = string.Empty;
                SMSReference = new List<string>();
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SMSSendBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.SMSSendBaseDll(smsSendData, ref smsSendResultRaw);
                    result = this.SMSSendBaseCheck(result, smsSendResultRaw, ref SMSReference);
                    SMSReference = Helper.SetValue(result, SMSReference, new List<string>());
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { smsSendData = smsSendData, SMSReference = SMSReference }); }
            }
            private FUNC_RESULT SMSSendBaseDll(SmsSendData smsSendData, ref string ResultStr)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SMSSendBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    this._dllWrapper.SmsSend(out ResultStr, smsSendData.PhoneNumber, smsSendData.SmsText, smsSendData.DeliveryReport, smsSendData.SendInterval,
                                         smsSendData.RetryTimes, (int)smsSendData.SmsValidity, smsSendData.SmsReference, smsSendData.SmsCenter);
                    return result = this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS);
                }
                finally { this._logger.FuncEnd(result, new { smsSendData = smsSendData, ResultStr = ResultStr }); }
            }
            private FUNC_RESULT SMSSendBaseCheck(FUNC_RESULT Result, string SmsSendResultRaw, ref List<string> SMSReference)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT funcResult = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SMSSendBaseCheck), FUNC_TYPE.UNCLASSIFIED);
                    var result = StringAnalyzer.ParseSmsSendResult(SmsSendResultRaw);
                    if (result.Result) { SMSReference = result.Data; return funcResult = FUNC_RESULT.SUCCESS; }
                    else if (result.ErrorCode != StringAnalyzer.ERROR_CODE.NO_ERROR)
                    { this._errorManager.ErrorSet(ERROR_CODE.SEND_SMS_RESULT, result.ErrorMessage); return funcResult = FUNC_RESULT.MAJOR_ERROR; }
                    else return funcResult = FUNC_RESULT.FAIL;
                }
                finally { this._logger.FuncEnd(funcResult, new { SmsSendResultRaw = SmsSendResultRaw, SMSReference = SMSReference }); }
            }

            //Helper Functions
            private FUNC_RESULT SmsSendDataInitial(ref SmsSendData smsSendData, string PhoneNumber, string SmsText)
            {
                string phoneNumber = CommonDefinitions.STRING_INVALID;
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SmsSendDataInitial), FUNC_TYPE.UNCLASSIFIED);
                    this.SmsSendDataDefault(ref smsSendData);
                    result = this.NormalizePhoneNumber(PhoneNumber, this._configurationSMS.CountryCode, ref phoneNumber);
                    result = this.SmsTextCheck(result, SmsText);
                    this.SmsSendSetValue(result, ref smsSendData, phoneNumber, SmsText);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { smsSendData = smsSendData, PhoneNumber = PhoneNumber , SmsText  = SmsText }); }
            }
            private void SmsSendDataDefault(ref SmsSendData smsSendData)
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
            private void SmsSendSetValue(FUNC_RESULT Result, ref SmsSendData smsSendData, string PhoneNumber, string SmsText)
            {
                if (Result != FUNC_RESULT.SUCCESS) return;
                smsSendData.PhoneNumber = PhoneNumber;
                smsSendData.SmsText = SmsText;
            }
        }
    }
}
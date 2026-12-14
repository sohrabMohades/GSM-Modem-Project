using GSM.Core.Source.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        //SMS Send
        private FUNC_RESULT SMSSendWorkflow(SmsSendData smsSendData, ref List<string> SMSReference)
        {
            return this.SMSSendExecute(FUNC_RESULT.SUCCESS, smsSendData, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref SMSReference);
        }
        private FUNC_RESULT SMSSendExecute(FUNC_RESULT Result, SmsSendData smsSendData, int Delay, ref List<string> SMSReference)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            Thread.Sleep(Delay);
            return this.SMSSendBase(smsSendData , ref SMSReference);
        }
        private FUNC_RESULT SMSSendBase(SmsSendData smsSendData, ref List<string> SMSReference)
        {
            FUNC_RESULT result = FUNC_RESULT.SUCCESS;
            string smsSendResultRaw = string.Empty;
            SMSReference = new List<string>();
            result = this.SMSSendBaseDll(result, smsSendData, ref smsSendResultRaw);
            result = this.SMSSendBaseCheck(result, smsSendResultRaw, ref SMSReference);
            this.XXXBaseSetValue(result, SMSReference, null, ref SMSReference);
            return result;
        }
        private FUNC_RESULT SMSSendBaseDll(FUNC_RESULT Result, SmsSendData smsSendData, ref string ResultStr)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            this._dllWrapper.SmsSend(out ResultStr, smsSendData.PhoneNumber, smsSendData.SmsText, smsSendData.DeliveryReport, smsSendData.SendInterval,
                                     smsSendData.RetryTimes, (int)smsSendData.SmsValidity, smsSendData.SmsReference, smsSendData.SmsCenter);
            return this.DllWrapperHasError(FUNC_RESULT.SUCCESS);
        }
        private FUNC_RESULT SMSSendBaseCheck(FUNC_RESULT Result, string SmsSendResultRaw, ref List<string> SMSReference)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            var result = StringAnalyzer.ParseSmsSendResult(SmsSendResultRaw);
            if (result.Result)
            {
                SMSReference = result.Data; return FUNC_RESULT.SUCCESS;
            }
            else if (result.ErrorCode != StringAnalyzer.ERROR_CODE.NO_ERROR)
            {
                this.ErrorSet(ERROR_CODE.SEND_SMS_RESULT, result.ErrorMessage); return FUNC_RESULT.MAJOR_ERROR;
            }
            else
                return FUNC_RESULT.FAIL;
        }
        //End : SMS Send


        //Helper Functions
        private FUNC_RESULT SmsSendDataInitial(ref SmsSendData smsSendData, string PhoneNumber, string SmsText)
        {
            FUNC_RESULT result = FUNC_RESULT.SUCCESS;
            string phoneNumber = string.Empty;
            this.SmsSendDataDefault(result, ref smsSendData);
            result = this.SmsSendNormalizePhoneNumber(result, PhoneNumber, this._configuration.SMS.CountryCode, ref phoneNumber);
            result = this.SmsSendSmsTextCheck(result, SmsText);
            this.SmsSendSetValue(result, ref smsSendData, phoneNumber, SmsText);
            return result;
        }
        private void SmsSendDataDefault(FUNC_RESULT Result, ref SmsSendData smsSendData)
        {
            if (Result != FUNC_RESULT.SUCCESS) return;
            smsSendData = new SmsSendData();
            smsSendData.PhoneNumber = CommonDefinitions.STRING_INVALID;
            smsSendData.SmsText = CommonDefinitions.STRING_INVALID;
            smsSendData.DeliveryReport = this._configuration.SMS.DeliveryReport;
            smsSendData.SendInterval = this._configuration.SMS.SendInterval;
            smsSendData.RetryTimes = this._configuration.SMS.RetryTimes;
            smsSendData.SmsValidity = this._configuration.SMS.SmsValidity;
            smsSendData.SmsReference = this._configuration.SMS.SmsReference;
            smsSendData.SmsCenter = this._runtime.Properties.Network.SMSCenter;
        }
        private FUNC_RESULT SmsSendNormalizePhoneNumber(FUNC_RESULT Result, string PhoneNumber, string countryCodeStr, ref string resultStr)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            resultStr = null;
            if (string.IsNullOrWhiteSpace(PhoneNumber)) { this.ErrorSet(ERROR_CODE.SEND_SMS_INPUT, nameof(this.SmsSend) + " - Phone Number = " + PhoneNumber + " . INVALID"); return FUNC_RESULT.MAJOR_ERROR; }
            PhoneNumber = PhoneNumber.Trim();
            switch (PhoneNumber.Length)
            {
                // 9121234567 -> +989121234567
                case 10:
                    if (PhoneNumber.All(char.IsDigit) && PhoneNumber[0] != '0') { resultStr = countryCodeStr + PhoneNumber; return FUNC_RESULT.SUCCESS; }
                    break;
                // 09121234567 -> +989121234567
                case 11:
                    if (PhoneNumber.All(char.IsDigit) && PhoneNumber[0] == '0') { resultStr = countryCodeStr + PhoneNumber.Substring(1); return FUNC_RESULT.SUCCESS; }
                    break;
                // 989121234567 -> +989121234567
                case 12:
                    if (PhoneNumber.All(char.IsDigit)) { resultStr = "+" + PhoneNumber; return FUNC_RESULT.SUCCESS; }
                    break;
                // +989121234567 -> +989121234567
                case 13:
                    if (PhoneNumber[0] == '+' && PhoneNumber.Skip(1).All(char.IsDigit)) { resultStr = PhoneNumber; return FUNC_RESULT.SUCCESS; }
                    break;
                // 00989121234567 -> +989121234567
                case 14:
                    if (PhoneNumber.StartsWith("00") && PhoneNumber.Skip(2).All(char.IsDigit)) { resultStr = "+" + PhoneNumber.Substring(2); return FUNC_RESULT.SUCCESS; }
                    break;
            }
            this.ErrorSet(ERROR_CODE.SEND_SMS_INPUT, nameof(this.SmsSend) + " - Phone Number = " + PhoneNumber + " . INVALID"); return FUNC_RESULT.MAJOR_ERROR;
        }
        private FUNC_RESULT SmsSendSmsTextCheck(FUNC_RESULT Result, string SmsText)
        {
            if (Result != FUNC_RESULT.SUCCESS) return Result;
            if (!string.IsNullOrEmpty(SmsText)) return FUNC_RESULT.SUCCESS;
            else
            {
                this.ErrorSet(ERROR_CODE.SEND_SMS_INPUT, nameof(this.SmsSend) + " - SMS Text = " + SmsText + " . INVALID"); return FUNC_RESULT.MAJOR_ERROR;
            }
        }
        private void SmsSendSetValue(FUNC_RESULT Result, ref SmsSendData smsSendData, string PhoneNumber, string SmsText)
        {
            if (Result != FUNC_RESULT.SUCCESS) return;
            smsSendData.PhoneNumber = PhoneNumber;
            smsSendData.SmsText = SmsText;
        }
        //End : Helper Functions
    }
}

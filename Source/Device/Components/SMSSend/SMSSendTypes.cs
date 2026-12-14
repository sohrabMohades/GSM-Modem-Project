using System;
using GSM.Core.Source.Common;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        internal sealed partial class SMSSendTypes
        {
            internal class SmsSendData
            {
                public string PhoneNumber;
                public string SmsText;
                public bool DeliveryReport;
                public int SendInterval;
                public int RetryTimes;
                public CommonDefinitions.SMS_VALIDITY SmsValidity;
                public int SmsReference;
                public string SmsCenter;
            }
        }
    }
}

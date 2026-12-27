using System.Collections.Generic;

namespace GSM.Core.Source.Common
{
    public static class DeviceOperationTypes
    {
        public enum DEVICE_OPERATION
        {
            UNKNOWN = 0,
            BASIC_OPERATIONS = 1,
            SMS_SEND = 2,
            INBOX_READ = 3,
            SMS_DELIVERY_READ = 4,
            USSD_CODE = 5,
        }
        public abstract class DeviceOperationRequest
        {
            public DEVICE_OPERATION Operation { get; private set; }
            protected DeviceOperationRequest(DEVICE_OPERATION Operation) => this.Operation = Operation;
        }
        public abstract class DeviceOperationResult
        {
            public DEVICE_OPERATION Operation { get; private set; }
            public bool Success { get; private set; }
            protected DeviceOperationResult(DEVICE_OPERATION Operation, bool Success) { this.Operation = Operation; this.Success = Success; }
        }
        public sealed class SmsSendRequest : DeviceOperationRequest
        {
            public string PhoneNumber { get; private set; }
            public string SmsText { get; private set; }
            public SmsSendRequest(string PhoneNumber, string SmsText) : base(DEVICE_OPERATION.SMS_SEND) { this.PhoneNumber = PhoneNumber; this.SmsText = SmsText; }
        }
        public sealed class SmsSendResult : DeviceOperationResult
        {
            public IReadOnlyList<string> SmsReferences { get; private set; }
            public SmsSendResult(bool Success, IReadOnlyList<string> SmsReferences) : base(DEVICE_OPERATION.SMS_SEND, Success) => this.SmsReferences = SmsReferences;
        }
    }
}

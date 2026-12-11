using System;
using System.Text.RegularExpressions;
using static GSM.Core.Source.Device.Device;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        internal partial class Buffer
        {
            internal static partial class StringAnalyzer
            {
                // ============================================================
                // Buffer Layer 1 - Pattern Definitions
                // ============================================================
                //Action Patterns
                private static readonly Regex _bufferDeviceNumberGetRegex = new Regex(@"\x10OK(?<deviceNumber>[\x00-\xFF])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferModemStartupRegex = new Regex(@"(?:\x0D\x0A|\x0A|\x0D)?MODEM:STARTUP(?:\x0D\x0A|\x0A|\x0D)?", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferModemReadyRegex = new Regex(@"(?:\x0D\x0A|\x0A|\x0D)?\+PBREADY(?:\x0D\x0A|\x0A|\x0D)?", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferGsmConnectionRegex = new Regex(@"\x12OK", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferEchoModeResultRegex = new Regex(@"\AATE(?<echoMode>[01])(?=[\r\n]|\z)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferGsmConnectionATTestRegex = new Regex(@"\AAT(?=[\r\n])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferPowerGetRegex = new Regex(@"\x0DOK(?<powerStatus>[\x00-\x02])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferPowerSetRegex = new Regex(@"\x0AOK", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferPduModeSetRegex = new Regex(@"AT\+CMGF=(?<pduMode>[01])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferCharTypeSetRegex = new Regex(@"AT\+CSCS=""(?<charType>GSM|HEX|IRA|PCCP437|8859-1|UCS2)""", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferHardwareModelRegex = new Regex(@"MS_SMS(?<hardwareModel>\d{4}\.\d{2}\.\d{2})", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                //End : Action Patterns

                //Terminal Patterns
                private static readonly string _bufferTerminalBoundaryRegex = @"[\x0D\x0A]";
                private static readonly Regex _bufferTerminalSuccessRegex = new Regex(@"(?:" + _bufferTerminalBoundaryRegex + @"+OK(?:" + _bufferTerminalBoundaryRegex + @"+|\z)|(?<!" + _bufferTerminalBoundaryRegex + @")OK" + _bufferTerminalBoundaryRegex + @"+)",
                                                                                      RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferTerminalFailRegex = new Regex(@"(?:" + _bufferTerminalBoundaryRegex + @"+ERROR(?:" + _bufferTerminalBoundaryRegex + @"+|\z)|(?<!" + _bufferTerminalBoundaryRegex + @")ERROR" + _bufferTerminalBoundaryRegex + @"+)",
                                                                                   RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                //@"\x07OK" -> Matches "\x07OK" anywhere in the string. @"\x07OK\z" -> Matches "\x07OK" only at the end of the string. @"\A\x07OK\z" -> Matches only when the entire string is exactly "\x07OK".
                private static readonly Regex _bufferTerminalOKRegex = new Regex(@"\x07OK", RegexOptions.CultureInvariant | RegexOptions.Compiled);
                //End : Terminal Patterns


                //---------------------------------------------------------------
                //Old regex -> need reflection
                //---------------------------------------------------------------
                // AT+CSQ -> Signal Get
                private static readonly Regex _bufferSignalGetRegex = new Regex(@"AT\+CSQ", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferSignalResponseRegex = new Regex(@"\+CSQ[ \t]*:[ \t]*(?<rssi>\d+)[ \t]*,[ \t]*(?<ber>\d+)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferSignalResponseResultRegex = new Regex(@"\+CSQ[ \t]*:[ \t]*(?<rssi>\d+)[ \t]*,[ \t]*(?<ber>\d+)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                // AT+CUSD= -> USSD Request
                private static readonly Regex _bufferUssdRequestRegex = new Regex(@"AT\+CUSD[ \t]*=", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferUssdRequestResultRegex = new Regex(@"AT\+CUSD[ \t]*=[ \t]*(?<mode>\d+)[ \t]*,[ \t]*""(?<ussdCode>[^""]*)""[ \t]*,[ \t]*(?<dcs>\d+)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                // +CUSD: -> USSD Result
                private static readonly Regex _bufferUssdResponseRegex = new Regex(@"\+CUSD[ \t]*:", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferUssdResponseResultRegex = new Regex(@"\+CUSD[ \t]*:[ \t]*(?<status>\d+)[ \t]*,[ \t]*""(?<ussdText>[^""]*)""[ \t]*,[ \t]*(?<dcs>\d+)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferSmsSendCommandRegex = new Regex(@"AT\+CMGS[ \t]*=", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferSmsSendCommandResultRegex = new Regex(@"AT\+CMGS[ \t]*=[ \t]*(?<tpduLength>\d+)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferSmsSendPromptRegex = new Regex(@">", RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferSmsSendResponseRegex = new Regex(@"\+CMGS[ \t]*:", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferSmsSendResponseResultRegex = new Regex(@"\+CMGS[ \t]*:[ \t]*(?<reference>\d+)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferInboxReadCommandRegex = new Regex(@"AT\+CMGR[ \t]*=", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferInboxReadCommandResultRegex = new Regex(@"AT\+CMGR[ \t]*=[ \t]*(?<index>\d+)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferInboxReadResponseRegex = new Regex(@"\+CMGR[ \t]*:", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferInboxReadResponseResultRegex = new Regex(@"\+CMGR[ \t]*:[ \t]*(?<messageStatus>\d+)[ \t]*,[ \t]*(?<field2>[^,\r\n]*)[ \t]*,[ \t]*(?<length>\d+)[ \t]*\r?\n(?<textMessage>[\s\S]*?)(?=OK|ERROR|$)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferSmsStorageCommandRegex = new Regex(@"AT\+CPMS[ \t]*\?", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferSmsStorageResponseRegex = new Regex(@"\+CPMS[ \t]*:", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferSmsStorageResponseResultRegex = new Regex(@"\+CPMS[ \t]*:[ \t]*""(?<storage1>[^""]*)""[ \t]*,[ \t]*(?<used1>\d+)[ \t]*,[ \t]*(?<total1>\d+)[ \t]*,[ \t]*""(?<storage2>[^""]*)""[ \t]*,[ \t]*(?<used2>\d+)[ \t]*,[ \t]*(?<total2>\d+)[ \t]*,[ \t]*""(?<storage3>[^""]*)""[ \t]*,[ \t]*(?<used3>\d+)[ \t]*,[ \t]*(?<total3>\d+)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferSmsDeleteCommandRegex = new Regex(@"AT\+CMGD[ \t]*\=", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                /// /////////////////////////////////////////////check by Chat GPT
                private static readonly Regex _bufferSmsDeleteCommandResultRegex = new Regex(@"AT\+CMGD[ \t]*\=[ \t]*(?<storageSlot>\d+)[ \t]*,[ \t]*(?<deleteType>\d[ \t]*)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferSmsReceivedRegex = new Regex(@"\+SMSFLAG[ \t]*:", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferSmsReceivedResultRegex = new Regex(@"\+SMSFLAG[ \t]*:[ \t]*""(?<storage>[^""]*)""[ \t]*,[ \t]*(?<index>\d+)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferSmsDeliveryReportRegex = new Regex(@"\+CDS[ \t]*:", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                private static readonly Regex _bufferSmsDeliveryReportResultRegex = new Regex(@"\+CDS[ \t]*:[ \t]*(?<length>\d+)[ \t]*\r?\n(?<pdu>[\s\S]*?)(?=OK|ERROR|$)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
                //---------------------------------------------------------------
                //End : Old regex -> need reflection
                //---------------------------------------------------------------

                // ============================================================
                // Buffer Pattern Definition
                // ============================================================
                private sealed class BufferPattern
                {
                    public readonly BUFFER_ACTION Action; public readonly Regex StartRegex; public readonly Regex EndRegex;
                    public BufferPattern(BUFFER_ACTION Action, Regex StartRegex, Regex EndRegex = null) { this.Action = Action; this.StartRegex = StartRegex; this.EndRegex = EndRegex; }
                }
                // ترتیب الگوها در صورت پیدا شدن چند الگو در یک موقعیت
                // اولویت را مشخص می‌کند.
                private static readonly BufferPattern[] _bufferPatterns =
                {
                new BufferPattern(BUFFER_ACTION.DEVICE_NUMBER_GET, _bufferDeviceNumberGetRegex),
                new BufferPattern(BUFFER_ACTION.MODEM_STARTUP, _bufferModemStartupRegex),
                new BufferPattern(BUFFER_ACTION.MODEM_READY, _bufferModemReadyRegex),
                new BufferPattern(BUFFER_ACTION.GSM_CONNECTION, _bufferGsmConnectionRegex),
                new BufferPattern(BUFFER_ACTION.GSM_CONNECTION_ECHO, _bufferEchoModeResultRegex),
                new BufferPattern(BUFFER_ACTION.GSM_CONNECTION_AT_TEST, _bufferGsmConnectionATTestRegex),
                new BufferPattern(BUFFER_ACTION.POWER_GET, _bufferPowerGetRegex),
                new BufferPattern(BUFFER_ACTION.POWER_SET, _bufferPowerSetRegex),
                new BufferPattern(BUFFER_ACTION.PDU_MODE_SET, _bufferPduModeSetRegex),
                new BufferPattern(BUFFER_ACTION.CHAR_TYPE_SET, _bufferCharTypeSetRegex),
                new BufferPattern(BUFFER_ACTION.HARDWARE_MODEL, _bufferHardwareModelRegex),

                new BufferPattern(BUFFER_ACTION.GSM_SIGNAL_GET, _bufferSignalGetRegex),
                new BufferPattern(BUFFER_ACTION.GSM_SIGNAL_RESPONSE, _bufferSignalResponseRegex),
                new BufferPattern(BUFFER_ACTION.USSD_REQUEST, _bufferUssdRequestRegex),
                new BufferPattern(BUFFER_ACTION.USSD_RESPONSE, _bufferUssdResponseRegex),
                new BufferPattern(BUFFER_ACTION.SMS_SEND_COMMAND, _bufferSmsSendCommandRegex),
                new BufferPattern(BUFFER_ACTION.SMS_SEND_PROMPT, _bufferSmsSendPromptRegex),
                new BufferPattern(BUFFER_ACTION.SMS_SEND_RESPONSE, _bufferSmsSendResponseRegex),
                new BufferPattern(BUFFER_ACTION.INBOX_READ_COMMAND, _bufferInboxReadCommandRegex),
                new BufferPattern(BUFFER_ACTION.INBOX_READ_RESPONSE, _bufferInboxReadResponseRegex),
                new BufferPattern(BUFFER_ACTION.SMS_STORAGE_COMMAND, _bufferSmsStorageCommandRegex),
                new BufferPattern(BUFFER_ACTION.SMS_STORAGE_RESPONSE, _bufferSmsStorageResponseRegex),
                new BufferPattern(BUFFER_ACTION.SMS_DELETE, _bufferSmsDeleteCommandRegex),
                new BufferPattern(BUFFER_ACTION.SMS_RECEIVED, _bufferSmsReceivedRegex),
                new BufferPattern(BUFFER_ACTION.SMS_DELIVERY_REPORT, _bufferSmsDeliveryReportRegex),
            };
                private sealed class BufferTerminalPattern
                {
                    public readonly BUFFER_ACTION_STATUS Status; public readonly Regex Regex;
                    public BufferTerminalPattern(BUFFER_ACTION_STATUS Status, Regex Regex) { this.Status = Status; this.Regex = Regex; }
                }
                private static readonly BufferTerminalPattern[] _bufferTerminalPatterns =
                {
                new BufferTerminalPattern(BUFFER_ACTION_STATUS.SUCCEEDED, _bufferTerminalSuccessRegex),
                new BufferTerminalPattern(BUFFER_ACTION_STATUS.FAIL, _bufferTerminalFailRegex),
                new BufferTerminalPattern(BUFFER_ACTION_STATUS.OK, _bufferTerminalOKRegex),
            };
            }
        }
    }
}

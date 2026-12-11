using System;
using System.Text.RegularExpressions;
using static GSM.Core.Source.Device.Device;
using static GSM.Core.Source.Device.Device.Buffer;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        internal partial class Buffer
        {
            internal static partial class StringAnalyzer
            {
                // ============================================================
                // Buffer Layer 1 - Main Analyzer
                // ============================================================
                internal static void BufferAnalyzeRawMessage(RuntimeBufferData BufferData)
                {
                    if (string.IsNullOrEmpty(BufferData.RawMessage)) { BufferAddData(BufferData, BUFFER_ACTION.NULL, string.Empty); BufferData.AnalysisStatus = BUFFER_ANALYSIS_STATUS.COMPLETED; return; }
                    int position = 0;
                    BufferPattern nextPattern;
                    Match nextMatch;
                    while (position < BufferData.RawMessage.Length)
                    {
                        BufferPattern pattern;
                        Match startMatch;
                        bool found = BufferFindNextPattern(BufferData.RawMessage, position, out pattern, out startMatch);
                        // هیچ الگوی شناخته‌شده دیگری وجود ندارد.
                        // تمام باقی‌مانده به‌عنوان UNKNOWN حفظ می‌شود.
                        // بررسی نشانگر پایانی از موقعیت فعلی
                        //Match terminalAtPosition = _bufferTerminalRegex.Match(BufferData.RawMessage, position);
                        BufferTerminalPattern terminalPatternAtPosition;
                        Match terminalAtPosition;
                        bool terminalFoundAtPosition = BufferFindNextTerminal(BufferData.RawMessage, position, out terminalPatternAtPosition, out terminalAtPosition);
                        // اگر نشانگر پایانی قبل از الگوی شناخته‌شده بعدی باشد،
                        // یا اصلاً الگوی شناخته‌شده‌ای وجود نداشته باشد،
                        // نشانگر پایانی را همین‌جا پردازش کن.
                        //if (terminalAtPosition.Success && (!found || terminalAtPosition.Index < startMatch.Index))
                        if (terminalFoundAtPosition && (!found || terminalAtPosition.Index < startMatch.Index))
                        {
                            int terminalEnd = terminalAtPosition.Index + terminalAtPosition.Length;
                            string terminalMessage = BufferData.RawMessage.Substring(position, terminalEnd - position);
                            BufferAddData(BufferData, BUFFER_ACTION.UNKNOWN, terminalMessage);
                            position = terminalEnd;
                            continue;
                        }
                        if (!found)
                        {
                            BufferAddData(BufferData, BUFFER_ACTION.UNKNOWN, BufferData.RawMessage.Substring(position));
                            break;
                        }
                        // متن قبل از الگوی بعدی، یک بخش مستقل است.
                        if (startMatch.Index > position)
                        {
                            string unknownMessage = BufferData.RawMessage.Substring(position, startMatch.Index - position);
                            BufferAddData(BufferData, BUFFER_ACTION.UNKNOWN, unknownMessage);
                        }
                        int segmentStart = startMatch.Index;
                        int segmentEnd = BufferData.RawMessage.Length;
                        // 1. پیدا کردن الگوی شناخته‌شده بعدی
                        bool nextFound = BufferFindNextPattern(BufferData.RawMessage, startMatch.Index + startMatch.Length, out nextPattern, out nextMatch);
                        if (nextFound)
                            segmentEnd = nextMatch.Index;
                        // 2. جست‌وجوی نشانگر پایانی OK یا ERROR
                        BufferTerminalPattern terminalPattern;
                        Match terminalMatch;
                        bool terminalFound = BufferFindNextTerminal(BufferData.RawMessage, startMatch.Index + startMatch.Length, out terminalPattern, out terminalMatch);
                        if (terminalFound)
                        {
                            int terminalEnd = terminalMatch.Index + terminalMatch.Length;
                            if (terminalEnd < segmentEnd) segmentEnd = terminalEnd;
                        }
                        // 3. بررسی پایان اختصاصی الگو، در صورت وجود
                        if (pattern.EndRegex != null)
                        {
                            Match endMatch = pattern.EndRegex.Match(BufferData.RawMessage, startMatch.Index + startMatch.Length);
                            if (endMatch.Success)
                            {
                                int endPosition = endMatch.Index + endMatch.Length;
                                // پایان اختصاصی فقط وقتی معتبر است که
                                // قبل از الگوی شناخته‌شده بعدی قرار داشته باشد.
                                if (endPosition <= segmentEnd)
                                    segmentEnd = endPosition;
                            }
                        }
                        // محافظت در برابر حلقه بی‌نهایت
                        if (segmentEnd <= segmentStart)
                        {
                            BufferAddData(BufferData, BUFFER_ACTION.UNKNOWN, BufferData.RawMessage.Substring(segmentStart, 1));
                            position = segmentStart + 1;
                            continue;
                        }
                        string message = BufferData.RawMessage.Substring(segmentStart, segmentEnd - segmentStart);
                        BufferAddData(BufferData, pattern.Action, message);
                        position = segmentEnd;
                    }
                    //----------------------------------------------------
                    //BufferData.AnalysisStatus must review in reflection
                    //----------------------------------------------------
                    BufferData.AnalysisStatus = BUFFER_ANALYSIS_STATUS.COMPLETED;
                }
                // ============================================================
                // Find the next known pattern
                // ============================================================
                private static bool BufferFindNextPattern(string SourceMessage, int SearchFrom, out BufferPattern FoundPattern, out Match FoundMatch)
                {
                    FoundPattern = null;
                    FoundMatch = Match.Empty;
                    int earliestIndex = int.MaxValue;
                    foreach (BufferPattern pattern in _bufferPatterns)
                    {
                        Match match = pattern.StartRegex.Match(SourceMessage, SearchFrom);
                        if (!match.Success) continue;
                        if (match.Index < earliestIndex) { earliestIndex = match.Index; FoundPattern = pattern; FoundMatch = match; }
                    }
                    return FoundPattern != null;
                }
                // ============================================================
                // Find the next Terminal pattern
                // ============================================================
                private static bool BufferFindNextTerminal(string SourceMessage, int SearchFrom, out BufferTerminalPattern FoundPattern, out Match FoundMatch)
                {
                    FoundPattern = null;
                    FoundMatch = Match.Empty;
                    if (string.IsNullOrEmpty(SourceMessage) || SearchFrom < 0 || SearchFrom >= SourceMessage.Length) return false;
                    foreach (BufferTerminalPattern pattern in _bufferTerminalPatterns)
                    {
                        Match match = pattern.Regex.Match(SourceMessage, SearchFrom);
                        if (!match.Success) continue;
                        bool isEarlier = FoundPattern == null || match.Index < FoundMatch.Index;
                        bool isLongerAtSameIndex = FoundPattern != null && match.Index == FoundMatch.Index && match.Length > FoundMatch.Length;
                        if (isEarlier || isLongerAtSameIndex) { FoundPattern = pattern; FoundMatch = match; }
                    }
                    return FoundPattern != null;
                }
                // ============================================================
                // Create and populate one BufferData record
                // ============================================================
                private static void BufferAddData(RuntimeBufferData BufferData, BUFFER_ACTION Action, string Message)
                {
                    if (string.IsNullOrWhiteSpace(Message)) Message = string.Empty;
                    BufferDataItem data = new BufferDataItem { Action = Action, Message = Message };
                    BufferExtractStatus(data);
                    BufferExtractFields(data);
                    BufferData.Items.Add(data);
                }
                // ============================================================
                // Extract explicitly observed status markers
                // ============================================================
                private static void BufferExtractStatus(BufferDataItem data)
                {
                    BufferTerminalPattern terminalPattern;
                    Match terminalMatch;
                    if (BufferFindNextTerminal(data.Message, 0, out terminalPattern, out terminalMatch)) { data.Status = terminalPattern.Status; return; }
                    //if (data.Action == BUFFER_ACTION.USSD_RESPONSE && _bufferUssdResponseResultRegex.IsMatch(data.Message))
                    //{ data.Status = BUFFER_ACTION_STATUS.SUCCEEDED; return; }
                    data.Status = BUFFER_ACTION_STATUS.UNKNOWN;
                }
                // ============================================================
                // Extract fields according to the recognized pattern
                // ============================================================
                private static void BufferExtractFields(BufferDataItem data)
                {
                    Match match;
                    switch (data.Action)
                    {
                        case BUFFER_ACTION.MODEM_STARTUP:
                        case BUFFER_ACTION.MODEM_READY:
                        case BUFFER_ACTION.GSM_CONNECTION:
                        case BUFFER_ACTION.GSM_CONNECTION_AT_TEST:
                            break;

                        case BUFFER_ACTION.DEVICE_NUMBER_GET:
                            {
                                if ((match = _bufferDeviceNumberGetRegex.Match(data.Message)).Success) data.Detail.Add(((int)match.Groups["deviceNumber"].Value[0]).ToString());
                                break;
                            }

                        case BUFFER_ACTION.GSM_CONNECTION_ECHO:
                            {
                                if ((match = _bufferEchoModeResultRegex.Match(data.Message)).Success) data.Detail.Add(match.Groups["echoMode"].Value);
                                break;
                            }

                        case BUFFER_ACTION.POWER_GET:
                            {
                                if ((match = _bufferPowerGetRegex.Match(data.Message)).Success) data.Detail.Add(((int)match.Groups["powerStatus"].Value[0]).ToString());
                                break;
                            }

                        case BUFFER_ACTION.PDU_MODE_SET:
                            {
                                if ((match = _bufferPduModeSetRegex.Match(data.Message)).Success) data.Detail.Add(match.Groups["pduMode"].Value);
                                break;
                            }

                        case BUFFER_ACTION.CHAR_TYPE_SET:
                            {
                                if ((match = _bufferCharTypeSetRegex.Match(data.Message)).Success) data.Detail.Add(match.Groups["charType"].Value);
                                break;
                            }

                        case BUFFER_ACTION.HARDWARE_MODEL:
                            {
                                if ((match = _bufferHardwareModelRegex.Match(data.Message)).Success) data.Detail.Add(match.Groups["hardwareModel"].Value);
                                break;
                            }



                        case BUFFER_ACTION.GSM_SIGNAL_RESPONSE:
                            {
                                match = _bufferSignalResponseResultRegex.Match(data.Message);
                                if (match.Success) { data.Detail.Add(match.Groups["rssi"].Value); data.Detail.Add(match.Groups["ber"].Value); }
                                break;
                            }

                        case BUFFER_ACTION.USSD_REQUEST:
                            {
                                match = _bufferUssdRequestResultRegex.Match(data.Message);
                                if (match.Success)
                                { data.Detail.Add(match.Groups["mode"].Value); data.Detail.Add(match.Groups["ussdCode"].Value); data.Detail.Add(match.Groups["dcs"].Value); }
                                break;
                            }

                        case BUFFER_ACTION.USSD_RESPONSE:
                            {
                                match = _bufferUssdResponseResultRegex.Match(data.Message);
                                if (match.Success)
                                { data.Detail.Add(match.Groups["status"].Value); data.Detail.Add(match.Groups["ussdText"].Value); data.Detail.Add(match.Groups["dcs"].Value); }
                                break;
                            }

                        case BUFFER_ACTION.SMS_SEND_COMMAND:
                            {
                                match = _bufferSmsSendCommandResultRegex.Match(data.Message);
                                if (match.Success) data.Detail.Add(match.Groups["tpduLength"].Value);
                                break;
                            }

                        case BUFFER_ACTION.SMS_SEND_RESPONSE:
                            {
                                match = _bufferSmsSendResponseResultRegex.Match(data.Message);
                                if (match.Success) data.Detail.Add(match.Groups["reference"].Value);
                                break;
                            }

                        case BUFFER_ACTION.INBOX_READ_COMMAND:
                            {
                                match = _bufferInboxReadCommandResultRegex.Match(data.Message);
                                if (match.Success) data.Detail.Add(match.Groups["index"].Value);
                                break;
                            }

                        case BUFFER_ACTION.INBOX_READ_RESPONSE:
                            {
                                match = _bufferInboxReadResponseResultRegex.Match(data.Message);
                                if (match.Success)
                                {
                                    data.Detail.Add(match.Groups["messageStatus"].Value); data.Detail.Add(match.Groups["field2"].Value); data.Detail.Add(match.Groups["length"].Value);
                                    data.Detail.Add(match.Groups["textMessage"].Value);
                                }
                                break;
                            }

                        case BUFFER_ACTION.SMS_STORAGE_RESPONSE:
                            {
                                match = _bufferSmsStorageResponseResultRegex.Match(data.Message);
                                if (match.Success)
                                {
                                    data.Detail.Add(match.Groups["storage1"].Value); data.Detail.Add(match.Groups["used1"].Value); data.Detail.Add(match.Groups["total1"].Value);
                                    data.Detail.Add(match.Groups["storage2"].Value); data.Detail.Add(match.Groups["used2"].Value); data.Detail.Add(match.Groups["total2"].Value);
                                    data.Detail.Add(match.Groups["storage3"].Value); data.Detail.Add(match.Groups["used3"].Value); data.Detail.Add(match.Groups["total3"].Value);
                                }
                                break;
                            }

                        case BUFFER_ACTION.SMS_DELETE:
                            {
                                match = _bufferSmsDeleteCommandResultRegex.Match(data.Message);
                                if (match.Success) { data.Detail.Add(match.Groups["storageSlot"].Value); data.Detail.Add(match.Groups["deleteType"].Value); }
                                break;
                            }


                        //Timer Result
                        case BUFFER_ACTION.SMS_RECEIVED:
                            {
                                match = _bufferSmsReceivedResultRegex.Match(data.Message);
                                if (match.Success) { data.Detail.Add(match.Groups["storage"].Value); data.Detail.Add(match.Groups["index"].Value); }
                                break;
                            }

                        case BUFFER_ACTION.SMS_DELIVERY_REPORT:
                            {
                                match = _bufferSmsDeliveryReportResultRegex.Match(data.Message);
                                if (match.Success) { data.Detail.Add(match.Groups["length"].Value); data.Detail.Add(match.Groups["pdu"].Value); }
                                break;
                            }

                        default:
                            {
                                // UNKNOWN یا الگوی فاقد استخراج اختصاصی:
                                // متن اصلی حفظ می‌شود و تحلیل اضافی انجام نمی‌دهیم.
                                break;
                            }
                    }
                }
            }
        }
    }
}

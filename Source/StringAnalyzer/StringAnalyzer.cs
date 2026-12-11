using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        private static class StringAnalyzer
        {
            private const string SMS_SEND_RESULT_SAMPLE = " - Sample: R1:11--R2:12--R3:13--";
            private const string SMS_SEND_RESULT_START = " - Must Start with: R1:";
            private const string SMS_SEND_RESULT_GAP = " - R serry must without Gap -> Error  R1,R3,R4 (R2 lose)";
            private const string SMS_SEND_RESULT_SAME = " - R serry must without Same Rx -> Error  R1,R1,R2 (R1 same)";

            public enum ERROR_CODE
            {
                NO_ERROR = 0,
                SEND_SMS_RESULT = 1,
                SEND_SMS_RESULT_PARSE_ERROR = 2,
                USSD_BALANCE_PARSE_ERROR = 3,
                USSD_MOBILE_NUMBER_PARSE_ERROR = 4,
            }
            public class AnalyzerResult<T>
            {
                public bool Result = false;
                public T Data = default(T);
                public ERROR_CODE ErrorCode = ERROR_CODE.NO_ERROR;
                public string ErrorMessage = string.Empty;
            }
            public class BalanceData
            {
                public string Value = string.Empty;
                public string ProviderDomain = string.Empty;
                public string UssdText = string.Empty;
            }
            public class MobileData
            {
                public string Value = string.Empty;
                public string UssdText = string.Empty;
            }

            private static readonly Regex _cusdRegex = new Regex(@"\+CUSD:\s*(?<status>[012])\s*,\s*""(?<payload>[^""]*)""\s*,\s*72", RegexOptions.CultureInvariant | RegexOptions.Compiled);
            private static readonly Regex _hexPayloadRegex = new Regex(@"\A[0-9A-Fa-f]+\z", RegexOptions.CultureInvariant | RegexOptions.Compiled);
            private static readonly Regex _whitespaceRegex = new Regex(@"\s+", RegexOptions.CultureInvariant | RegexOptions.Compiled);
            private static readonly Regex _smsSendResultRegex = new Regex(@"R(?<index>\d+):(?<reference>\d+)--", RegexOptions.CultureInvariant | RegexOptions.Compiled);
            private static readonly Regex _smsSendResultFullRegex = new Regex(@"^\s*(R\d+:\d+--)+\s*$", RegexOptions.CultureInvariant | RegexOptions.Compiled);
            private static readonly Regex _balanceTextRegex = new Regex(@"(?<balance>[0-9]+)\s*ریال", RegexOptions.CultureInvariant | RegexOptions.Compiled);
            private static readonly Regex _balanceQuestionMarkRegex = new Regex(@"(?<balance>[0-9]{1,})\?+", RegexOptions.CultureInvariant | RegexOptions.Compiled);
            private static readonly Regex _providerDomainRegex = new Regex(@"(?<domain>SHOP\.MCI\.IR|MCI\.IR|IRANCELL\.IR|MTN\.IR)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant |
                                                                                                                                     RegexOptions.Compiled);
            private static readonly Regex _mobileNumberRegex = new Regex(@"[01]\.(?<mobileNumber>09[0-9]{9})", RegexOptions.CultureInvariant | RegexOptions.Compiled);

            public static AnalyzerResult<List<string>> ParseSmsSendResult(string smsSendResult)
            {
                if (string.IsNullOrWhiteSpace(smsSendResult))
                    return new AnalyzerResult<List<string>> { Result = false, Data = null, ErrorCode = ERROR_CODE.NO_ERROR, ErrorMessage = string.Empty };
                try
                {
                    int r;
                    string reference;
                    MatchCollection matches = _smsSendResultRegex.Matches(smsSendResult);
                    if (matches.Count == 0 || !_smsSendResultFullRegex.IsMatch(smsSendResult))
                        return new AnalyzerResult<List<string>> { Result = false, Data = null, ErrorCode = ERROR_CODE.SEND_SMS_RESULT_PARSE_ERROR, ErrorMessage = smsSendResult + SMS_SEND_RESULT_SAMPLE };
                    var items = new List<(int R, string Reference)>();
                    foreach (Match match in matches) { r = int.Parse(match.Groups["index"].Value); reference = match.Groups["reference"].Value; items.Add((r, reference)); }
                    //Item count check
                    if (items.Count == 0)
                        return new AnalyzerResult<List<string>> { Result = false, Data = null, ErrorCode = ERROR_CODE.SEND_SMS_RESULT_PARSE_ERROR, ErrorMessage = "items.Count is 0" };
                    // شماره R تکراری
                    if (items.GroupBy(x => x.R).Any(g => g.Count() > 1))
                        return new AnalyzerResult<List<string>> { Result = false, Data = null, ErrorCode = ERROR_CODE.SEND_SMS_RESULT_PARSE_ERROR, ErrorMessage = smsSendResult + SMS_SEND_RESULT_SAME };
                    // مرتب سازی
                    items = items.OrderBy(x => x.R).ToList();
                    // باید از R1 شروع شود
                    if (items[0].R != 1)
                        return new AnalyzerResult<List<string>> { Result = false, Data = null, ErrorCode = ERROR_CODE.SEND_SMS_RESULT_PARSE_ERROR, ErrorMessage = smsSendResult + SMS_SEND_RESULT_START };
                    // بررسی نبود شکاف
                    for (int i = 0; i < items.Count; i++)
                    {
                        int expectedR = i + 1;
                        if (items[i].R != expectedR)
                            return new AnalyzerResult<List<string>> { Result = false, Data = null, ErrorCode = ERROR_CODE.SEND_SMS_RESULT_PARSE_ERROR, ErrorMessage = smsSendResult + SMS_SEND_RESULT_GAP };
                    }
                    return new AnalyzerResult<List<string>> { Result = true, Data = items.Select(x => x.Reference).ToList(), ErrorCode = ERROR_CODE.NO_ERROR, ErrorMessage = string.Empty };
                }
                catch (Exception ex)
                {
                    return new AnalyzerResult<List<string>> { Result = false, Data = null, ErrorCode = ERROR_CODE.SEND_SMS_RESULT_PARSE_ERROR, ErrorMessage = ex.Message };
                }
            }

            public static AnalyzerResult<BalanceData> TryParseCusdBalance(string response)
            {
                if (string.IsNullOrWhiteSpace(response))
                    return new AnalyzerResult<BalanceData> { Result = false, Data = null, ErrorCode = ERROR_CODE.NO_ERROR, ErrorMessage = string.Empty };
                try
                {
                    string balance, providerDomain;
                    List<string> ussdTexts = ExtractCusdTexts(response);
                    Match balanceMatch, domainMatch;
                    foreach (string ussdText in ussdTexts)
                    {
                        balanceMatch = _balanceQuestionMarkRegex.Match(ussdText);
                        if (!balanceMatch.Success)
                        {
                            balanceMatch = _balanceTextRegex.Match(ussdText);
                            if (!balanceMatch.Success) continue;
                        }
                        balance = balanceMatch.Groups["balance"].Value.Trim();
                        domainMatch = _providerDomainRegex.Match(ussdText);
                        if (domainMatch.Success) providerDomain = domainMatch.Groups["domain"].Value;
                        else providerDomain = string.Empty;
                        return new AnalyzerResult<BalanceData>
                        {
                            Result = true,
                            Data = new BalanceData { Value = balance, ProviderDomain = providerDomain, UssdText = ussdText },
                            ErrorCode = ERROR_CODE.NO_ERROR,
                            ErrorMessage = string.Empty
                        };
                    }
                    return new AnalyzerResult<BalanceData> { Result = false, Data = null, ErrorCode = ERROR_CODE.USSD_BALANCE_PARSE_ERROR, ErrorMessage = response };
                }
                catch (Exception ex)
                {
                    return new AnalyzerResult<BalanceData> { Result = false, Data = null, ErrorCode = ERROR_CODE.USSD_BALANCE_PARSE_ERROR, ErrorMessage = ex.Message };
                }
            }

            public static AnalyzerResult<MobileData> TryParseCusdMobileNumber(string response)
            {
                if (string.IsNullOrWhiteSpace(response))
                    return new AnalyzerResult<MobileData> { Result = false, Data = null, ErrorCode = ERROR_CODE.NO_ERROR, ErrorMessage = string.Empty };
                try
                {
                    List<string> ussdTexts = ExtractCusdTexts(response);
                    Match mobileMatch;
                    foreach (string ussdText in ussdTexts)
                    {
                        mobileMatch = _mobileNumberRegex.Match(ussdText);
                        if (!mobileMatch.Success) continue;
                        return new AnalyzerResult<MobileData>
                        {
                            Result = true,
                            Data = new MobileData { Value = mobileMatch.Groups["mobileNumber"].Value, UssdText = ussdText },
                            ErrorCode = ERROR_CODE.NO_ERROR,
                            ErrorMessage = string.Empty
                        };
                    }
                    return new AnalyzerResult<MobileData> { Result = false, Data = null, ErrorCode = ERROR_CODE.USSD_MOBILE_NUMBER_PARSE_ERROR, ErrorMessage = string.Empty };
                }
                catch (Exception ex)
                {
                    return new AnalyzerResult<MobileData> { Result = false, Data = null, ErrorCode = ERROR_CODE.USSD_MOBILE_NUMBER_PARSE_ERROR, ErrorMessage = ex.Message };
                }
            }

            //Helper
            //USSD response finder and decoder
            private static List<string> ExtractCusdTexts(string response)
            {
                List<string> result = new List<string>();
                if (string.IsNullOrWhiteSpace(response)) return result;
                MatchCollection cusdMatches = _cusdRegex.Matches(response);
                string payload, decodedText;
                foreach (Match cusdMatch in cusdMatches)
                {
                    payload = cusdMatch.Groups["payload"].Value;
                    if (TryDecodeCusdHexPayload(payload, out decodedText)) result.Add(decodedText);
                    else result.Add(payload);
                }
                return result;
            }
            //End : USSD response finder and decoder
            //Hex Decoder
            private static bool TryDecodeCusdHexPayload(string payload, out string decodedText)
            {
                decodedText = string.Empty;
                if (string.IsNullOrWhiteSpace(payload)) return false;
                string hexPayload = _whitespaceRegex.Replace(payload, string.Empty);
                if (hexPayload.Length == 0) return false;
                //Hex String contain 4 code for every character, such : "F0E1" or "123F089A"
                if (hexPayload.Length % 4 != 0) return false;
                //try to decode the hex string to text
                if (!_hexPayloadRegex.IsMatch(hexPayload)) return false;
                StringBuilder decoded = new StringBuilder(hexPayload.Length / 4);
                for (int index = 0; index < hexPayload.Length; index += 4)
                {
                    if (!ushort.TryParse(hexPayload.Substring(index, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ushort codeUnit)) return false;
                    decoded.Append((char)codeUnit);
                }
                decodedText = decoded.ToString();
                return true;
            }
            //Hex Decoder
            //End : Helper

        }
    }
}

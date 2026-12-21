using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static GSM.Core.Source.Device.Device;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        internal sealed partial class SMSSend
        {
            private static readonly Regex _smsSendResultRegex = new Regex(@"R(?<index>\d+):(?<reference>\d+)--", RegexOptions.CultureInvariant | RegexOptions.Compiled);
            private static readonly Regex _smsSendResultFullRegex = new Regex(@"^\s*(R\d+:\d+--)+\s*$", RegexOptions.CultureInvariant | RegexOptions.Compiled);

            internal FUNC_RESULT ParseSmsSendResult(string SmsSendResult, List<string> ResultAnalyze, ref string ErrorMessage)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                int r;
                string reference;
                MatchCollection matches = null;
                var items = new List<(int R, string Reference)>();
                try
                {
                    this._logger.FuncStart(nameof(this.ParseSmsSendResult), FUNC_TYPE.UNCLASSIFIED);
                    if (string.IsNullOrWhiteSpace(SmsSendResult)) { ResultAnalyze = new List<string>(); ErrorMessage = "Result is null or white space"; return result = FUNC_RESULT.FAIL; }
                    matches = _smsSendResultRegex.Matches(SmsSendResult);
                    if (matches.Count == 0 || !_smsSendResultFullRegex.IsMatch(SmsSendResult))
                    { ResultAnalyze = new List<string>(); ErrorMessage = "Match pattern NOT find in Result"; return result = FUNC_RESULT.FAIL; }
                    foreach (Match match in matches) { r = int.Parse(match.Groups["index"].Value); reference = match.Groups["reference"].Value; items.Add((r, reference)); }
                    //Item count check
                    if (items.Count == 0)
                    { ResultAnalyze = new List<string>(); ErrorMessage = "Match items.Count is 0 in Result"; return result = FUNC_RESULT.FAIL; }
                    // شماره R تکراری
                    if (items.GroupBy(x => x.R).Any(g => g.Count() > 1))
                    { ResultAnalyze = new List<string>(); ErrorMessage = "Match pattern --RXX more than 1 is same in Result"; return result = FUNC_RESULT.FAIL; }
                    // مرتب سازی
                    items = items.OrderBy(x => x.R).ToList();
                    // باید از R1 شروع شود
                    if (items[0].R != 1)
                    { ResultAnalyze = new List<string>(); ErrorMessage = "Match pattern not Start with R1 in Result"; return result = FUNC_RESULT.FAIL; }
                    // بررسی نبود شکاف
                    for (int i = 0; i < items.Count; i++)
                    {
                        int expectedR = i + 1;
                        if (items[i].R != expectedR)
                        { ResultAnalyze = new List<string>(); ErrorMessage = "Match pattern not allow gap in XX order in --RXX in Result"; return result = FUNC_RESULT.FAIL; }
                    }
                    { ResultAnalyze = items.Select(x => x.Reference).ToList(); ErrorMessage = string.Empty; return result = FUNC_RESULT.SUCCESS; }
                }
                catch (Exception ex) { ResultAnalyze = new List<string>(); ErrorMessage = ex.Message; return result = FUNC_RESULT.FAIL; }
                finally { this._logger.FuncEnd(result, new { SmsSendResult = SmsSendResult, MatcheCollection = matches, Items = items }); }
            }
        }
    }
}

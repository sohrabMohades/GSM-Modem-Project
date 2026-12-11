using GSM.Core.Source.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static GSM.Core.Source.Device.Device;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        internal partial class Buffer
        {
            internal sealed class RuntimeBuffer
            {
                public readonly List<RuntimeBufferData> Data = new List<RuntimeBufferData>();
                public readonly RuntimeBufferOperation Operation = new RuntimeBufferOperation();
                public readonly RuntimeBufferOutput Output = new RuntimeBufferOutput();
            }
            internal sealed class RuntimeBufferData
            {
                public string RawMessage = CommonDefinitions.STRING_INVALID;
                public int RawMessageLen = CommonDefinitions.NUMBER_INVALID;
                public DateTime ReceivedTime = DateTime.MinValue;
                public BUFFER_ANALYSIS_STATUS AnalysisStatus = BUFFER_ANALYSIS_STATUS.PENDING;
                public readonly List<BufferDataItem> Items = new List<BufferDataItem>();
            }
            internal sealed class BufferDataItem
            {
                public BUFFER_ACTION Action = BUFFER_ACTION.UNKNOWN;
                public BUFFER_ACTION_STATUS Status = BUFFER_ACTION_STATUS.UNKNOWN;
                public string Message = CommonDefinitions.STRING_INVALID;
                public readonly List<string> Detail = new List<string>();
            }
            internal enum BUFFER_ANALYSIS_STATUS
            {
                PENDING = 0,
                COMPLETED = 1,
                FAILED = 2
            }

            private static readonly Dictionary<BUFFER_UPDATE_TYPE, int> BufferCheckTimeoutMap = new Dictionary<BUFFER_UPDATE_TYPE, int>
        {
            { BUFFER_UPDATE_TYPE.DEVICE_NUMBER_GET, (int)BUFFER_TIME_OUT_MS.SHORT },
            { BUFFER_UPDATE_TYPE.GSM_POWER_GET, (int)BUFFER_TIME_OUT_MS.SHORT },
            { BUFFER_UPDATE_TYPE.GSM_POWER_SET, (int)BUFFER_TIME_OUT_MS.SHORT },
            { BUFFER_UPDATE_TYPE.MODEM_STARTUP, (int)BUFFER_TIME_OUT_MS.MODEM_STARTUP },
            { BUFFER_UPDATE_TYPE.MODEM_STARTUP_READY, (int)BUFFER_TIME_OUT_MS.MODEM_STARTUP },
            { BUFFER_UPDATE_TYPE.MODEM_READY, (int)BUFFER_TIME_OUT_MS.MODEM_READY }
        };

            internal sealed class RuntimeBufferOperation
            {
                public bool BufferNewData = false;
                public int BufferLastIndex = CommonDefinitions.NUMBER_INVALID;
                public string BufferMessage = CommonDefinitions.STRING_INVALID;
                public int BufferMessageLen = CommonDefinitions.NUMBER_INVALID;
                public DateTime BufferLastUpdate = DateTime.MinValue;
                public DateTime BufferLastCheck = DateTime.MinValue;
            }

            internal sealed class RuntimeBufferOutput
            {
                public List<string> NewInboxSlots = new List<string>();
            }


            internal readonly RuntimeBuffer _runtimeBuffer = new RuntimeBuffer();



            internal class BufferPattern
            {
                public BUFFER_PATTERN_MODE Mode { get; set; }
                public List<BufferPatternItem> Items { get; set; } = new List<BufferPatternItem>();
            }
            internal class BufferPatternItem
            {
                public BUFFER_ACTION? Action { get; set; }
                public BUFFER_ACTION_STATUS? Status { get; set; }
            }
            internal class BufferAnalyzeResult
            {
                public FUNC_RESULT Result { get; set; }
                public BUFFER_OPERATION_RESULT OperationResult { get; set; }
                public List<string> BufferResults { get; private set; }
                public BufferAnalyzeResult()
                {
                    this.Result = FUNC_RESULT.UNKNOWN;
                    this.OperationResult = BUFFER_OPERATION_RESULT.UNKNOWN;
                    this.BufferResults = new List<string>();
                }
            }
            /*
             * MessageAnalyzed = all string after pattern detection to end of detection
             * List Detail = all variable in MessageAnalyzed
             * sample :
             * AT+CSQ
             * +CSQ: 15,3
             * OK
             * After Analyze -> MessageAnalyzed = +CSQ: 15,3 / Detail[0] = "15" / Detail[1] = "3"
            */
        }
    }
}

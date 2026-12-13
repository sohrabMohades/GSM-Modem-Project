using GSM.Core.Source.Common;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using GSM.Core.Source.DllWrapper;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        internal partial class Buffer
        {
            private readonly Logger _logger;
            private readonly ManshoorGsmDllWrapper _dllWrapper;
            private readonly ErrorManager _errorManager;
            private readonly ConfigurationBuffer _configurationBuffer;
            internal Buffer(Logger logger, ErrorManager errorManager, ManshoorGsmDllWrapper dllWrapper, ConfigurationBuffer configurationBuffer) { this._dllWrapper = dllWrapper; this._logger = logger; this._errorManager = errorManager; this._configurationBuffer = configurationBuffer; }
            //Buffer Clear
            /// <summary>
            /// Clears the modem buffer and resets the corresponding runtime buffer state.
            /// </summary>
            /// <param name="ApplyOperationDelay">
            /// Specifies whether to apply the buffer update delay before clearing.
            /// </param>
            /// <param name="InternalValueSet">
            /// Specifies whether the internal runtime values should be updated.
            /// </param>
            /// <returns>
            /// SUCCESS if the operation succeeds; otherwise, the corresponding failure result.
            /// </returns>
            internal FUNC_RESULT BufferClear() => this.BufferClear(false, true); //applyOperationDelay = false, internalValueSet = true
            internal FUNC_RESULT BufferClear(bool ApplyOperationDelay) => this.BufferClear(ApplyOperationDelay, true); //internalValueSet = true
            internal FUNC_RESULT BufferClear(bool ApplyOperationDelay, bool InternalValueSet)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.BufferClear), FUNC_TYPE.UNCLASSIFIED);
                    result = this.BufferClearExecute(result, ApplyOperationDelay ? (int)OPERATION_DELAY_MS.BUFFER_UPDATE : (int)OPERATION_DELAY_MS.NO_DELAY);
                    this.BufferClearSetValue(InternalValueSet);
                    return result;
                }
                finally { this._logger.FuncEnd(result); }
            }
            /// <summary>
            /// Executes the buffer clear operation after applying the specified delay.
            /// </summary>
            /// <param name="Result">The result of the previous operation.</param>
            /// <param name="Delay">The delay in milliseconds before execution.</param>
            /// <returns>The result of the buffer clear operation.</returns>
            private FUNC_RESULT BufferClearExecute(FUNC_RESULT Result, int Delay)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.BufferClearExecute), FUNC_TYPE.UNCLASSIFIED);
                    Thread.Sleep(Delay);
                    return result = this.BufferClearBase();
                }
                finally { this._logger.FuncEnd(result); }
            }
            private void BufferClearSetValue(bool InternalValueSet)
            {
                if (!InternalValueSet) return;
                this._runtimeBuffer.Operation.BufferLastIndex = CommonDefinitions.NUMBER_INVALID;
                this._runtimeBuffer.Operation.BufferNewData = false;
                this._runtimeBuffer.Operation.BufferMessage = CommonDefinitions.STRING_INVALID;
                this._runtimeBuffer.Operation.BufferMessageLen = CommonDefinitions.NUMBER_INVALID;
            }
            /// <summary>
            /// Performs the base-level modem buffer clear operation.
            /// </summary>
            /// <returns>The result of the buffer clear operation.</returns>
            private FUNC_RESULT BufferClearBase()
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.BufferClearBase), FUNC_TYPE.UNCLASSIFIED);
                    return result = this.BufferClearBaseDll(result);
                }
                finally { this._logger.FuncEnd(result); }
            }
            /// <summary>
            /// Calls the DLL function to clear the modem buffer.
            /// </summary>
            /// <param name="Result">The result of the previous operation.</param>
            /// <returns>The DLL operation result.</returns>
            private FUNC_RESULT BufferClearBaseDll(FUNC_RESULT Result)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.BufferClearBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    this._dllWrapper.ClearBuffer();
                    return result = this._errorManager.DllWrapperHasError();
                }
                finally { this._logger.FuncEnd(result); }
            }
            //End : Buffer Clear

            //Buffer new Index read

            /// <summary>
            /// Reads the latest modem buffer index and updates the runtime buffer state.
            /// </summary>
            /// <param name="LastIndex">Receives the latest buffer index.</param>
            /// <param name="LastIndexNotEqual">
            /// Specifies whether the new index must differ from the previously stored index.
            /// </param>
            /// <param name="ApplyOperationDelay">
            /// Specifies whether to apply the buffer update delay.
            /// </param>
            /// <param name="InternalValueSet">
            /// Specifies whether internal runtime values should be updated.
            /// </param>
            /// <returns>The result of the buffer index retrieval operation.</returns>
            internal FUNC_RESULT LastBufferIndexGet() { int lastIndex = 0; return this.LastBufferIndexGet(ref lastIndex, true, true, true); }//lastIndexNotEqual = true, applyOperationDelay = true, internalValueSet = true;
            internal FUNC_RESULT LastBufferIndexGet(bool LastIndexNotEqual, bool ApplyOperationDelay) { int lastIndex = 0; return this.LastBufferIndexGet(ref lastIndex, LastIndexNotEqual, ApplyOperationDelay, true); }//internalValueSet = true;
            internal FUNC_RESULT LastBufferIndexGet(ref int LastIndex, bool LastIndexNotEqual, bool ApplyOperationDelay, bool InternalValueSet)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.LastBufferIndexGet), FUNC_TYPE.UNCLASSIFIED, this._runtimeBuffer.Operation.BufferLastIndex);
                    result = this.LastBufferIndexGetExecute(result, ApplyOperationDelay ? (int)OPERATION_DELAY_MS.BUFFER_UPDATE : (int)OPERATION_DELAY_MS.NO_DELAY, ref LastIndex);
                    result = this.LastBufferIndexGetCheck(result, this._runtimeBuffer.Operation.BufferLastIndex, LastIndex, LastIndexNotEqual);
                    LastIndex = Helper.SetValue(result, LastIndex, CommonDefinitions.NUMBER_INVALID);
                    this._runtimeBuffer.Operation.BufferNewData = Helper.SetInternalValue(result, InternalValueSet, (LastIndex != this._runtimeBuffer.Operation.BufferLastIndex), false, this._runtimeBuffer.Operation.BufferNewData);
                    this._runtimeBuffer.Operation.BufferLastIndex = Helper.SetInternalValue(result, InternalValueSet, LastIndex, CommonDefinitions.NUMBER_INVALID, this._runtimeBuffer.Operation.BufferLastIndex);
                    this._runtimeBuffer.Operation.BufferLastCheck = Helper.SetInternalValue(result, InternalValueSet, DateTime.Now, this._runtimeBuffer.Operation.BufferLastCheck, this._runtimeBuffer.Operation.BufferLastCheck);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { LastIndex, this._runtimeBuffer.Operation.BufferLastIndex, this._runtimeBuffer.Operation.BufferLastCheck, this._runtimeBuffer.Operation.BufferNewData }); }
            }
            /// <summary>
            /// Executes the buffer index retrieval operation after applying the specified delay.
            /// </summary>
            /// <param name="Result">The result of the previous operation.</param>
            /// <param name="Delay">The delay in milliseconds before execution.</param>
            /// <param name="BufferLastIndex">Receives the latest buffer index.</param>
            /// <returns>The result of the retrieval operation.</returns>
            private FUNC_RESULT LastBufferIndexGetExecute(FUNC_RESULT Result, int Delay, ref int BufferLastIndex)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.LastBufferIndexGetExecute), FUNC_TYPE.UNCLASSIFIED, this._runtimeBuffer.Operation.BufferLastIndex);
                    Thread.Sleep(Delay);
                    return result = this.LastBufferIndexGetBase(ref BufferLastIndex);
                }
                finally { this._logger.FuncEnd(result, BufferLastIndex); }
            }
            /// <summary>
            /// Validates the retrieved buffer index against the previous index and the requested conditions.
            /// </summary>
            /// <param name="Result">The result of the retrieval operation.</param>
            /// <param name="BufferLastIndexOld">The previously stored buffer index.</param>
            /// <param name="BufferLastIndexNew">The newly retrieved buffer index.</param>
            /// <param name="LastIndexNotEqual">Specifies whether the new index must differ from the old index.</param>
            /// <returns>SUCCESS if the new index is valid and meets the requested conditions; otherwise, FAIL or MAJOR_ERROR.</returns>
            private FUNC_RESULT LastBufferIndexGetCheck(FUNC_RESULT Result, int BufferLastIndexOld, int BufferLastIndexNew, bool LastIndexNotEqual)
            {
                if (Result == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.MAJOR_ERROR;
                else if (Result == FUNC_RESULT.SUCCESS && (!LastIndexNotEqual || BufferLastIndexOld != BufferLastIndexNew) && BufferLastIndexNew != CommonDefinitions.NUMBER_INVALID) return FUNC_RESULT.SUCCESS;
                else return FUNC_RESULT.FAIL;
            }
            /// <summary>
            /// Retrieves and validates the modem buffer index at the base level.
            /// </summary>
            /// <param name="BufferLastIndex">Receives the validated buffer index.</param>
            /// <returns>The result of the retrieval and validation operation.</returns>
            private FUNC_RESULT LastBufferIndexGetBase(ref int BufferLastIndex)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                int bufferLastIndex = CommonDefinitions.NUMBER_INVALID;
                try
                {
                    this._logger.FuncStart(nameof(this.LastBufferIndexGetBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.LastBufferIndexGetBaseDll(result, ref bufferLastIndex);
                    result = this.LastBufferIndexGetBaseCheck(result, ref bufferLastIndex);
                    BufferLastIndex = Helper.SetValue(result, bufferLastIndex, CommonDefinitions.NUMBER_INVALID);
                    return result;
                }
                finally { this._logger.FuncEnd(result, bufferLastIndex); }
            }
            /// <summary>
            /// Retrieves the latest buffer index through the modem DLL.
            /// </summary>
            /// <param name="Result">The result of the previous operation.</param>
            /// <param name="BufferLastIndex">Receives the index returned by the DLL.</param>
            /// <returns>The DLL operation result.</returns>
            private FUNC_RESULT LastBufferIndexGetBaseDll(FUNC_RESULT Result, ref int BufferLastIndex)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.LastBufferIndexGetBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    BufferLastIndex = (int)this._dllWrapper.BufferLastIndexGet();
                    return result = this._errorManager.DllWrapperHasError();
                }
                finally { this._logger.FuncEnd(result, BufferLastIndex); }
            }
            /// <summary>
            /// Validates and normalizes the buffer index returned by the DLL.
            /// </summary>
            /// <param name="Result">The result of the DLL operation.</param>
            /// <param name="BufferLastIndex">The buffer index to validate and normalize.</param>
            /// <returns>SUCCESS if the index is valid; otherwise, the corresponding failure result.</returns>
            private FUNC_RESULT LastBufferIndexGetBaseCheck(FUNC_RESULT Result, ref int BufferLastIndex)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                if (BufferLastIndex > BUFFER_LAST_INDEX_MAX) BufferLastIndex = BUFFER_LAST_INDEX_MAX;
                if (BufferLastIndex > CommonDefinitions.NUMBER_INVALID) return FUNC_RESULT.SUCCESS;
                else { this._errorManager.ErrorSet(ERROR_CODE.BUFFER_LAST_INDEX_GET, "BufferLastIndex = " + BufferLastIndex + " -> Invalid"); return FUNC_RESULT.FAIL; }
            }
            //End : Buffer new Index read

            //Buffer new Index read

            /// <summary>
            /// Validates and normalizes the buffer index returned by the DLL.
            /// </summary>
            /// <param name="Result">The result of the DLL operation.</param>
            /// <param name="BufferLastIndex">The buffer index to validate and normalize.</param>
            /// <returns>SUCCESS if the index is valid; otherwise, the corresponding failure result.</returns>
            internal FUNC_RESULT BufferMessageGet(int BufferLastIndex) { int bufferMessageLen = 0; string bufferMessage = ""; return this.BufferMessageGet(BufferLastIndex, ref bufferMessage, ref bufferMessageLen, false, true); }//bool internalValueSet = true, applyOperationDelay = false
            internal FUNC_RESULT BufferMessageGet(int BufferLastIndex, bool ApplyOperationDelay) { int bufferMessageLen = 0; string bufferMessage = ""; return this.BufferMessageGet(BufferLastIndex, ref bufferMessage, ref bufferMessageLen, ApplyOperationDelay, true); }//bool internalValueSet = true
            internal FUNC_RESULT BufferMessageGet(int BufferLastIndex, ref string BufferMessage, ref int BufferMessageLen, bool ApplyOperationDelay, bool InternalValueSet)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.BufferMessageGet), FUNC_TYPE.UNCLASSIFIED, BufferLastIndex);
                    result = this.BufferMessageGetExecute(result, ApplyOperationDelay ? (int)OPERATION_DELAY_MS.BUFFER_UPDATE : (int)OPERATION_DELAY_MS.NO_DELAY, BufferLastIndex, ref BufferMessage, ref BufferMessageLen);
                    BufferMessage = Helper.SetValue(result, BufferMessage, CommonDefinitions.STRING_INVALID);
                    this._runtimeBuffer.Operation.BufferMessage = Helper.SetInternalValue(result, InternalValueSet, BufferMessage, CommonDefinitions.STRING_INVALID, this._runtimeBuffer.Operation.BufferMessage);
                    BufferMessageLen = Helper.SetValue(result, BufferMessageLen, CommonDefinitions.NUMBER_INVALID);
                    this._runtimeBuffer.Operation.BufferMessageLen = Helper.SetInternalValue(result, InternalValueSet, BufferMessageLen, CommonDefinitions.NUMBER_INVALID, this._runtimeBuffer.Operation.BufferMessageLen);
                    this._runtimeBuffer.Operation.BufferLastUpdate = Helper.SetInternalValue(result, InternalValueSet, DateTime.Now, this._runtimeBuffer.Operation.BufferLastUpdate, this._runtimeBuffer.Operation.BufferLastUpdate);
                    return result;
                }
                finally { this._logger.FuncEnd(result); }
            }
            /// <summary>
            /// Executes the buffer message retrieval operation after applying the specified delay.
            /// </summary>
            /// <param name="Result">The result of the previous operation.</param>
            /// <param name="Delay">The delay in milliseconds before execution.</param>
            /// <param name="BufferLastIndex">The buffer index to read.</param>
            /// <param name="BufferMessage">Receives the retrieved message.</param>
            /// <param name="BufferMessageLen">Receives the retrieved message length.</param>
            /// <returns>The result of the retrieval operation.</returns>
            private FUNC_RESULT BufferMessageGetExecute(FUNC_RESULT Result, int Delay, int BufferLastIndex, ref string BufferMessage, ref int BufferMessageLen)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.BufferMessageGetExecute), FUNC_TYPE.UNCLASSIFIED, BufferLastIndex);
                    Thread.Sleep(Delay);
                    return result = this.BufferMessageGetBase(BufferLastIndex, ref BufferMessage, ref BufferMessageLen);
                }
                finally { this._logger.FuncEnd(result); }
            }
            /// <summary>
            /// Performs the base-level buffer message retrieval and validation.
            /// </summary>
            /// <param name="BufferLastIndex">The buffer index to read.</param>
            /// <param name="BufferMessage">Receives the retrieved message.</param>
            /// <param name="BufferMessageLen">Receives the retrieved message length.</param>
            /// <returns>The result of the retrieval operation.</returns>
            private FUNC_RESULT BufferMessageGetBase(int BufferLastIndex, ref string BufferMessage, ref int BufferMessageLen)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.BufferMessageGetBase), FUNC_TYPE.UNCLASSIFIED, BufferLastIndex);
                    result = this.BufferMessageGetBaseCheck(result, BufferLastIndex);
                    result = this.BufferMessageGetBaseDll(result, BufferLastIndex, ref BufferMessage, ref BufferMessageLen);
                    BufferMessage = Helper.SetValue(result, BufferMessage, CommonDefinitions.STRING_INVALID);
                    BufferMessageLen = Helper.SetValue(result, BufferMessageLen, CommonDefinitions.NUMBER_INVALID);
                    return result;
                }
                finally { this._logger.FuncEnd(result); }
            }
            /// <summary>
            /// Validates the specified buffer index before reading the message.
            /// </summary>
            /// <param name="Result">The result of the previous operation.</param>
            /// <param name="BufferLastIndex">The buffer index to validate.</param>
            /// <returns>SUCCESS if the index is valid; otherwise, the corresponding failure result.</returns>
            private FUNC_RESULT BufferMessageGetBaseCheck(FUNC_RESULT Result, int BufferLastIndex)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                else if (BufferLastIndex < BUFFER_LAST_INDEX_MIN || BufferLastIndex > BUFFER_LAST_INDEX_MAX)
                { this._errorManager.ErrorSet(ERROR_CODE.INVALID_INPUT, "BufferLastIndex = " + BufferLastIndex + " -> Invalid"); return FUNC_RESULT.MAJOR_ERROR; }
                else return FUNC_RESULT.SUCCESS;
            }
            /// <summary>
            /// Reads a message from the modem buffer through the DLL.
            /// </summary>
            /// <param name="Result">The result of the previous operation.</param>
            /// <param name="BufferLastIndex">The buffer index to read.</param>
            /// <param name="BufferMessage">Receives the retrieved message.</param>
            /// <param name="BufferMessageLen">Receives the retrieved message length.</param>
            /// <returns>The DLL operation result.</returns>
            private FUNC_RESULT BufferMessageGetBaseDll(FUNC_RESULT Result, int BufferLastIndex, ref string BufferMessage, ref int BufferMessageLen)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.BufferMessageGetBaseDll), FUNC_TYPE.UNCLASSIFIED, BufferLastIndex);
                    this._dllWrapper.BufferRead(ref BufferLastIndex, out BufferMessage, ref BufferMessageLen);
                    return result = this._errorManager.DllWrapperHasError();
                }
                finally { this._logger.FuncEnd(result); }
            }
            //End : Buffer new Index read

            //Buffer Update
           
            /// <summary>
            /// Updates the modem buffer by retrieving raw messages and analyzing them.
            /// </summary>
            /// <param name="ApplyOperationDelay">Specifies whether to apply operation delays.</param>
            /// <param name="ClearBufferExtra">Specifies whether unnecessary buffer data should be removed.</param>
            /// <returns>The result of the buffer update operation.</returns>
            internal FUNC_RESULT BufferUpdate(bool ApplyOperationDelay, bool ClearBufferExtra)
            {
                FUNC_RESULT result = FUNC_RESULT.SUCCESS;
                try
                {
                    this._logger.FuncStart(nameof(this.BufferUpdate), FUNC_TYPE.UNCLASSIFIED);
                    this.BufferDataRemoveUnnecessary(result, ClearBufferExtra);
                    result = this.BufferUpdateRawList(result, ApplyOperationDelay);
                    return result = this.BufferUpdateDataList(result);
                }
                finally { this._logger.FuncEnd(result); }
            }
            /// <summary>
            /// Removes buffer records that are not included in the preserved action list.
            /// </summary>
            /// <param name="Result">The result of the preceding operation.</param>
            /// <param name="ClearBufferExtra">Specifies whether extra buffer records should be removed.</param>
            private void BufferDataRemoveUnnecessary(FUNC_RESULT Result, bool ClearBufferExtra)
            {
                if (Result != FUNC_RESULT.SUCCESS || !ClearBufferExtra) return;
                List<BufferDataItem> removedItems = new List<BufferDataItem>();
                bool IsPreservedAction(BUFFER_ACTION action)
                {
                    switch (action)
                    {
                        case BUFFER_ACTION.MODEM_STARTUP: case BUFFER_ACTION.MODEM_READY: case BUFFER_ACTION.SMS_RECEIVED: case BUFFER_ACTION.SMS_DELIVERY_REPORT: return true;
                        default: return false;
                    }
                }
                RuntimeBufferData bufferData;
                BufferDataItem bufferDataItem;
                try
                {
                    this._logger.FuncStart(nameof(this.BufferDataRemoveUnnecessary), FUNC_TYPE.UNCLASSIFIED);
                    for (int bufferDataIndex = this._runtimeBuffer.Data.Count - 1; bufferDataIndex >= 0; bufferDataIndex--)
                    {
                        bufferData = this._runtimeBuffer.Data[bufferDataIndex];
                        // Only completed or failed records are eligible for cleanup.
                        if (bufferData.AnalysisStatus != BUFFER_ANALYSIS_STATUS.COMPLETED && bufferData.AnalysisStatus != BUFFER_ANALYSIS_STATUS.FAILED) continue;
                        for (int bufferDataItemIndex = bufferData.Items.Count - 1; bufferDataItemIndex >= 0; bufferDataItemIndex--)
                        {
                            bufferDataItem = bufferData.Items[bufferDataItemIndex];
                            if (!IsPreservedAction(bufferDataItem.Action)) { removedItems.Add(bufferDataItem); bufferData.Items.RemoveAt(bufferDataItemIndex); }
                        }
                        if (bufferData.Items.Count == 0) this._runtimeBuffer.Data.RemoveAt(bufferDataIndex);
                    }
                }
                finally { this._logger.FuncEnd(FUNC_RESULT.UNKNOWN, new { RemovedItems = removedItems }); }
            }
            /// <summary>
            /// Retrieves raw modem buffer messages and clears the modem buffer afterward.
            /// </summary>
            /// <param name="Result">The result of the preceding operation.</param>
            /// <param name="ApplyOperationDelay">Specifies whether to apply the buffer update delay.</param>
            /// <returns>The result of the raw buffer retrieval and clearing operation.</returns>
            private FUNC_RESULT BufferUpdateRawList(FUNC_RESULT Result, bool ApplyOperationDelay)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.SUCCESS, resultClear = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.BufferUpdateRawList), FUNC_TYPE.UNCLASSIFIED);
                    result = this.LastBufferIndexGet();
                    result = this.BufferUpdateRawListFill(result);
                    resultClear = this.BufferClear();
                    return result = result == FUNC_RESULT.SUCCESS ? resultClear : result;
                }
                finally { this._logger.FuncEnd(result); }
            }
            /// <summary>
            /// Reads buffer messages from the first index through the specified last index.
            /// </summary>
            /// <param name="Result">The result of the preceding operation.</param>
            /// <param name="BufferLastIndex">The last buffer index to read.</param>
            /// <returns>SUCCESS if at least one message is retrieved; otherwise, the corresponding failure result.</returns>
            private FUNC_RESULT BufferUpdateRawListFill(FUNC_RESULT Result)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT resultTemp = FUNC_RESULT.UNKNOWN, result = FUNC_RESULT.FAIL;
                int bufferLastIndex = this._runtimeBuffer.Operation.BufferLastIndex, bufferIndex;
                try
                {
                    this._logger.FuncStart(nameof(this.BufferUpdateRawListFill), FUNC_TYPE.UNCLASSIFIED);
                    for (bufferIndex = 1; bufferIndex <= bufferLastIndex && result != FUNC_RESULT.MAJOR_ERROR; bufferIndex++)
                    {
                        resultTemp = FUNC_RESULT.UNKNOWN;
                        for (int j = 0; j < (int)TRY_COUNT.BUFFER_COUNT_TRY && resultTemp != FUNC_RESULT.SUCCESS && resultTemp != FUNC_RESULT.MAJOR_ERROR; j++)
                            resultTemp = this.BufferMessageGet(bufferIndex);
                        if (resultTemp == FUNC_RESULT.SUCCESS)
                        {
                            this._runtimeBuffer.Data.Add(new RuntimeBufferData { RawMessage = this._runtimeBuffer.Operation.BufferMessage, RawMessageLen = this._runtimeBuffer.Operation.BufferMessageLen, ReceivedTime = this._runtimeBuffer.Operation.BufferLastUpdate });
                            result = FUNC_RESULT.SUCCESS;
                        }
                        else
                            this._logger.LogWarning($"BufferMessageGet failed for index {bufferIndex} : bufferMessage = {this._runtimeBuffer.Operation.BufferMessage} , bufferMessageLen = {this._runtimeBuffer.Operation.BufferMessageLen}, result = {this._runtimeBuffer.Operation.BufferLastUpdate}");
                        if (resultTemp == FUNC_RESULT.MAJOR_ERROR) result = FUNC_RESULT.MAJOR_ERROR;
                    }
                    return result;
                }
                finally { this._logger.FuncEnd(result); }
            }
            /// <summary>
            /// Analyzes the retrieved raw buffer messages and adds the resulting records to the runtime buffer.
            /// </summary>
            /// <param name="Result">The result of the preceding operation.</param>
            /// <returns>SUCCESS if at least one raw message is analyzed successfully; otherwise, FAIL.</returns>
            private FUNC_RESULT BufferUpdateDataList(FUNC_RESULT Result)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.BufferUpdateDataList), FUNC_TYPE.UNCLASSIFIED);
                    int bufferDataIndex;
                    result = FUNC_RESULT.FAIL;
                    for (bufferDataIndex = 0; bufferDataIndex < this._runtimeBuffer.Data.Count; bufferDataIndex++)
                    {
                        if (this._runtimeBuffer.Data[bufferDataIndex].AnalysisStatus != BUFFER_ANALYSIS_STATUS.PENDING) continue;
                        try { Buffer.StringAnalyzer.BufferAnalyzeRawMessage(this._runtimeBuffer.Data[bufferDataIndex]); result = FUNC_RESULT.SUCCESS; }
                        catch { this._logger.LogWarning(this._runtimeBuffer.Data[bufferDataIndex]); }
                    }
                    return result;
                }
                finally { this._logger.FuncEnd(result); }
            }
            //End : Buffer Update

            //---------------------------------------------------------------
            //Old code -> need reflection
            //---------------------------------------------------------------

            //Buffer Analyze
            /// <summary>
            /// Gets the valid response patterns used to identify a modem
            /// that has completed its startup and is ready for operation.
            /// </summary>
            /// <returns>
            /// A list of accepted response patterns, ordered by matching priority.
            /// </returns>
            private List<BufferPattern> GetBufferAnalyzePatterns(BUFFER_UPDATE_TYPE BufferUpdateType)
            {
                if (BufferUpdateType == BUFFER_UPDATE_TYPE.MODEM_READY || BufferUpdateType == BUFFER_UPDATE_TYPE.MODEM_STARTUP_READY) return new List<BufferPattern>
                {
                    new BufferPattern 
                    // Pattern 1: The modem directly reports that it is ready.
                    { Mode = BUFFER_PATTERN_MODE.STRICT, Items = new List<BufferPatternItem> { new BufferPatternItem { Action = BUFFER_ACTION.MODEM_READY, Status = null } }  },
                    // Pattern 2: The modem reports startup first and readiness afterward.
                    new BufferPattern
                    { Mode = BUFFER_PATTERN_MODE.STRICT, Items = new List<BufferPatternItem> { new BufferPatternItem { Action = BUFFER_ACTION.MODEM_STARTUP, Status = null } } }
                };
                return null;
            }
            /// <summary>
            /// Analyzes the buffer against the specified list of patterns.
            /// </summary>
            /// <param name="Patterns">The ordered list of patterns to be analyzed.</param>
            /// <param name="AnalyzeStartTime">The earliest timestamp eligible for analysis.</param>
            /// <returns>
            /// SUCCESS if any pattern is matched;
            /// FAIL if none of the patterns match;
            /// MAJOR_ERROR if an invalid pattern or a major error is encountered.
            /// </returns>
            internal FUNC_RESULT BufferAnalyzeMatch(FUNC_RESULT Result, BUFFER_UPDATE_TYPE BufferUpdateType, DateTime AnalyzeStartTime)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.BufferAnalyzeMatch), FUNC_TYPE.UNCLASSIFIED);
                    List<BufferPattern> patterns = this.GetBufferAnalyzePatterns(BufferUpdateType);
                    if ((result = BufferAnalyzeMatchCheck(patterns)) != FUNC_RESULT.SUCCESS) return result;
                    foreach (BufferPattern pattern in patterns)
                    {
                        result = this.BufferAnalyzeMatchPattern(pattern, AnalyzeStartTime);
                        if (result == FUNC_RESULT.MAJOR_ERROR || result == FUNC_RESULT.SUCCESS) return result;
                    }
                    return result;
                }
                finally { this._logger.FuncEnd(result); }
            }
            /// <summary>
            /// Validates the list of patterns before starting the analysis.
            /// </summary>
            /// <param name="Patterns">The list of patterns to be analyzed.</param>
            /// <returns>
            /// SUCCESS if the pattern list is valid;
            /// MAJOR_ERROR if the pattern list is null or empty.
            /// </returns>
            internal FUNC_RESULT BufferAnalyzeMatchCheck(List<BufferPattern> Patterns)
            {
                if (Patterns == null || Patterns.Count == 0)
                { this._errorManager.ErrorSet(ERROR_CODE.BUFFER_ANALYZE_PATTERN, Patterns == null ? "Pattern = NULL" : "Patterns.Count = 0"); return FUNC_RESULT.MAJOR_ERROR; }
                return FUNC_RESULT.SUCCESS;
            }
            /// <summary>
            /// Searches the runtime buffer for the specified pattern.
            /// </summary>
            /// <param name="Pattern">The pattern to be matched.</param>
            /// <param name="AnalyzeStartTime">The earliest timestamp eligible for analysis.</param>
            /// <returns>
            /// SUCCESS if the complete pattern is found;
            /// FAIL if no complete match is found;
            /// MAJOR_ERROR if the pattern definition or an internal operation is invalid.
            /// </returns>
            internal FUNC_RESULT BufferAnalyzeMatchPattern(BufferPattern Pattern, DateTime AnalyzeStartTime)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                FUNC_RESULT matchResult;
                int patternIndex = 0;
                try
                {
                    this._logger.FuncStart(nameof(this.BufferAnalyzeMatchPattern), FUNC_TYPE.UNCLASSIFIED);
                    if ((result = this.BufferAnalyzeMatchPatternCheck(Pattern)) != FUNC_RESULT.SUCCESS) return result;
                    // Analyze all buffer records as one continuous sequence.
                    foreach (BufferDataItem bufferDataItem in this._runtimeBuffer.Data.Where(data => (data.AnalysisStatus == BUFFER_ANALYSIS_STATUS.COMPLETED || data.AnalysisStatus == BUFFER_ANALYSIS_STATUS.FAILED) &&
                             data.ReceivedTime >= AnalyzeStartTime).SelectMany(data => data.Items))
                    {
                        matchResult = this.BufferAnalyzeMatchPatternItem(bufferDataItem, Pattern.Items[patternIndex]);
                        if (matchResult == FUNC_RESULT.SUCCESS)
                        {
                            patternIndex++;
                            if (patternIndex == Pattern.Items.Count) return result = FUNC_RESULT.SUCCESS;
                            continue;
                        }
                        switch (Pattern.Mode)
                        {
                            case BUFFER_PATTERN_MODE.STRICT: break;

                            case BUFFER_PATTERN_MODE.NULL_ALLOWED: if (bufferDataItem.Action == BUFFER_ACTION.NULL) continue; break;

                            case BUFFER_PATTERN_MODE.FLEXIBLE:
                                matchResult = this.BufferAnalyzeMatchPatternItem(bufferDataItem, Pattern.Items[0]);
                                if (matchResult == FUNC_RESULT.SUCCESS)
                                { patternIndex = 1; if (patternIndex == Pattern.Items.Count) return result = FUNC_RESULT.SUCCESS; }
                                continue;
                        }
                        patternIndex = 0;
                        matchResult = this.BufferAnalyzeMatchPatternItem(bufferDataItem, Pattern.Items[0]);
                        if (matchResult == FUNC_RESULT.SUCCESS)
                        { patternIndex = 1; if (patternIndex == Pattern.Items.Count) return result = FUNC_RESULT.SUCCESS; }
                    }
                    if (result == FUNC_RESULT.UNKNOWN) result = FUNC_RESULT.FAIL;
                    return result;
                }
                finally { this._logger.FuncEnd(result); }
            }
            /// <summary>
            /// Validates the pattern definition and checks buffer availability.
            /// </summary>
            /// <param name="Pattern">The pattern definition to be validated.</param>
            /// <returns>
            /// SUCCESS if the pattern is valid and buffer data is available;
            /// FAIL if no buffer data is available;
            /// MAJOR_ERROR if the pattern definition is invalid.
            /// </returns>
            internal FUNC_RESULT BufferAnalyzeMatchPatternCheck(BufferPattern Pattern)
            {
                string errorMessage = string.Empty;
                // Validate the pattern definition.
                if (Pattern == null || Pattern.Items == null || Pattern.Items.Count == 0 || !Enum.IsDefined(typeof(BUFFER_PATTERN_MODE), Pattern.Mode))
                {
                    errorMessage = Pattern == null ? "Pattern = NULL" : (Pattern.Items == null ? "Pattern.Items = NULL" : (Pattern.Items.Count == 0 ? "Pattern.Items.Count = 0" : ""));
                    errorMessage += Pattern != null && !Enum.IsDefined(typeof(BUFFER_PATTERN_MODE), Pattern.Mode) ? $"Pattern.Mode = {Pattern.Mode} -> Invalid" : "";
                    this._errorManager.ErrorSet(ERROR_CODE.BUFFER_ANALYZE_PATTERN, errorMessage);
                    return FUNC_RESULT.MAJOR_ERROR;
                }
                // Validate all pattern items before starting the analysis.
                for (int index = 0; index < Pattern.Items.Count; index++)
                {
                    BufferPatternItem patternItem = Pattern.Items[index];
                    if (patternItem == null || (patternItem.Action == null && patternItem.Status == null))
                    {
                        errorMessage = patternItem == null ? $"Pattern.Items[{index}] = NULL" : $"Pattern.Items[{index}] -> Action = NULL && Status = NULL";
                        this._errorManager.ErrorSet(ERROR_CODE.BUFFER_ANALYZE_PATTERN, errorMessage);
                        return FUNC_RESULT.MAJOR_ERROR;
                    }
                }
                return FUNC_RESULT.SUCCESS;
            }
            /// <summary>
            /// Checks whether a buffer record matches the specified pattern item.
            /// </summary>
            /// <param name="BufferData">The buffer record to be checked.</param>
            /// <param name="PatternItem">The expected pattern item.</param>
            /// <returns>
            /// SUCCESS if the record matches the pattern item;
            /// FAIL if the record does not match;
            /// MAJOR_ERROR if the input or pattern definition is invalid.
            /// </returns>
            internal FUNC_RESULT BufferAnalyzeMatchPatternItem(BufferDataItem bufferDataItem, BufferPatternItem PatternItem)
            {
                if (PatternItem.Action.HasValue && bufferDataItem.Action != PatternItem.Action.Value) return FUNC_RESULT.FAIL;
                if (PatternItem.Status.HasValue && bufferDataItem.Status != PatternItem.Status.Value) return FUNC_RESULT.FAIL;
                return FUNC_RESULT.SUCCESS;
            }
            //End : Buffer Analyze

            //Buffer Check
            /// <summary>
            /// Repeatedly updates the modem buffer until the requested operation completes or its timeout expires.
            /// </summary>
            /// <param name="Result">The result of the preceding operation.</param>
            /// <param name="BufferUpdateType">The type of operation whose buffer response is being checked.</param>
            /// <returns>The final result of the buffer check operation.</returns>
            internal FUNC_RESULT BufferCheck(FUNC_RESULT Result, BUFFER_UPDATE_TYPE BufferUpdateType)
            {
                if (Result != FUNC_RESULT.SUCCESS) return Result;
                bool applyOperationDelay = true, clearBufferExtra = false;
                DateTime timeStart = DateTime.Now;
                Stopwatch timeoutWatch = Stopwatch.StartNew();
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN, resultTimeout = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.BufferCheck), FUNC_TYPE.UNCLASSIFIED);
                    do
                    {
                        result = this.BufferUpdate(applyOperationDelay, clearBufferExtra);
                        resultTimeout = this.BufferCheckTimeout(result, BufferUpdateType, timeoutWatch.ElapsedMilliseconds);
                    }
                    while (this.BufferCheckWhileCondition(ref result, resultTimeout));
                    return result;
                }
                finally { this._logger.FuncEnd(result); }
            }
            /// <summary>
            /// Determines whether the buffer check should continue based on the elapsed time and operation type.
            /// </summary>
            /// <param name="Result">The result of the latest buffer update operation.</param>
            /// <param name="BufferUpdateType">The type of operation being checked.</param>
            /// <param name="TimeoutMs">The elapsed time in milliseconds since the check started.</param>
            /// <returns>
            /// SUCCESS if the operation-specific timeout has not expired;
            /// FAIL if a timeout has expired;
            /// UNKNOWN if no further timeout decision is required or no rule is defined.
            /// </returns>
            internal FUNC_RESULT BufferCheckTimeout(FUNC_RESULT Result, BUFFER_UPDATE_TYPE BufferUpdateType, long TimeoutMs)
            {
                if (Result == FUNC_RESULT.SUCCESS || Result == FUNC_RESULT.MAJOR_ERROR) return FUNC_RESULT.UNKNOWN;
                if (TimeoutMs > this._configurationBuffer.TimeoutMaxMsBuffer)
                { this._logger.LogWarning($"Timeout MAX = {this._configurationBuffer.TimeoutMaxMsBuffer} , Timeout = {TimeoutMs} , BufferType -> {BufferUpdateType}"); return FUNC_RESULT.FAIL; }
                int timeoutLimit;
                if (!BufferCheckTimeoutMap.TryGetValue(BufferUpdateType, out timeoutLimit)) return FUNC_RESULT.UNKNOWN;
                if (TimeoutMs <= timeoutLimit) return FUNC_RESULT.SUCCESS;
                else { this._logger.LogWarning($"Timeout Limit = {timeoutLimit} , Timeout = {TimeoutMs} , BufferType -> {BufferUpdateType}"); return FUNC_RESULT.FAIL; }
            }
            /// <summary>
            /// Determines whether the buffer check loop should continue.
            /// </summary>
            /// <param name="Result">The result of the latest buffer update operation.</param>
            /// <param name="ResultTimeout">The result of the timeout evaluation.</param>
            /// <returns>True if the buffer check loop should continue; otherwise, false.</returns>
            private bool BufferCheckWhileCondition(ref FUNC_RESULT Result, FUNC_RESULT ResultTimeout)
            {
                if (Result == FUNC_RESULT.SUCCESS || Result == FUNC_RESULT.MAJOR_ERROR) return false;
                if (ResultTimeout == FUNC_RESULT.FAIL) { Result = FUNC_RESULT.FAIL; return false; }
                return true;
            }
            //End :Buffer Check

            //---------------------------------------------------------------
            //End : Old code -> need reflection
            //---------------------------------------------------------------

        }
    }
}

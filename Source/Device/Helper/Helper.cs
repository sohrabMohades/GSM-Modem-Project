using System;
using System.Collections.Generic;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        internal static class Helper
        {
            /// <summary>
            /// Returns the success or failure value based on the function result.
            /// </summary>
            internal static T BaseSetValue<T>(FUNC_RESULT result, T successValue, T failValue) => result == FUNC_RESULT.SUCCESS ? successValue : failValue;
            /// <summary>
            /// Sets the output value based on the function result and updates the internal value.
            /// </summary>
            internal static T SetValue<T>(FUNC_RESULT result, T successValue, T failValue, ref T internalValue) => internalValue = result == FUNC_RESULT.SUCCESS ? successValue : failValue;
            /// <summary>
            /// Sets the output value based on the function result.
            /// </summary>
            internal static T SetValue<T>(FUNC_RESULT result, T successValue, T failValue) => result == FUNC_RESULT.SUCCESS ? successValue : failValue;

            internal static FUNC_RESULT XXXExecuteReturn<T>(bool DoubleCheck, FUNC_RESULT Result1, FUNC_RESULT Result2, ref T InputValue1, T InputValue2, T InvalidValue)
            {
                if (Result1 == FUNC_RESULT.MAJOR_ERROR || Result2 == FUNC_RESULT.MAJOR_ERROR) { InputValue1 = InvalidValue; return FUNC_RESULT.MAJOR_ERROR; }
                if (DoubleCheck)
                    if (Result1 == FUNC_RESULT.SUCCESS && Result2 == FUNC_RESULT.SUCCESS && EqualityComparer<T>.Default.Equals(InputValue1, InputValue2)) return FUNC_RESULT.SUCCESS;
                    else { InputValue1 = InvalidValue; return FUNC_RESULT.FAIL; }
                else { if (Result1 != FUNC_RESULT.SUCCESS) InputValue1 = InvalidValue; return Result1; };
            }
            internal static FUNC_RESULT FuncResult(bool Result) => Result ? FUNC_RESULT.SUCCESS : FUNC_RESULT.FAIL;
            internal static bool XXXOutput(GSM_STATUS value) => value == GSM_STATUS.READY;
            internal static bool XXXOutput(GSM_POWER_TYPE value) => value == GSM_POWER_TYPE.ON;
            /*
            //---------------- this function must reviewed and updated
            internal FUNC_TYPE FuncType(string FuncName)
            {
                switch (FuncName)
                {
                    case "Constructor":
                    case nameof(this.DllLoad):
                    case nameof(this.DllLoadCheck):
                        return FUNC_TYPE.LOADER;

                    case nameof(Buffer.BufferClearWorkflow):
                    case nameof(Buffer.BufferLastIndexGetWorkflow):
                    case nameof(Buffer.BufferMessageGetWorkflow):
                    case nameof(this.DeviceCountGetWorkflow):
                    case nameof(this.DeviceSelectByIndexWorkflow):
                    case nameof(this.DeviceSelectByDeviceNumberWorkflow):
                    case nameof(this.DeviceNumberGetWorkflow):
                    case nameof(this.DeviceNumberSetWorkflow):
                        return FUNC_TYPE.WORKFLOW;

                    case nameof(Buffer.BufferClearExecute):
                    case nameof(Buffer.LastBufferIndexGetExecute):
                    case nameof(Buffer.BufferMessageGetExecute):
                    case nameof(this.DeviceCountGetExecute):
                    case nameof(this.DeviceSelectByIndexExecute):
                    case nameof(this.DeviceSelectByDeviceNumberExecute):
                    case nameof(this.DeviceNumberGetExecute):
                    case nameof(this.DeviceNumberGetExecuteNormal):
                    case nameof(this.DeviceNumberGetExecuteBufferCheck):
                    case nameof(this.DeviceNumberSetExecute):
                        return FUNC_TYPE.WORKFLOW_SUB;

                    case nameof(Buffer.BufferClearBase):
                    case nameof(Buffer.BufferLastIndexGetBase):
                    case nameof(Buffer.BufferMessageGetBase):
                    case nameof(this.DeviceCountGetBase):
                    case nameof(this.DeviceSelectByIndexBase):
                    case nameof(this.DeviceSelectByDeviceNumberBase):
                    case nameof(this.DeviceNumberGetBase):
                    case nameof(this.DeviceNumberSetBase):
                        return FUNC_TYPE.BASE;

                    case nameof(Buffer.BufferClearBaseDll):
                    case nameof(Buffer.BufferLastIndexGetBaseDll):
                    case nameof(Buffer.BufferMessageGetBaseDll):
                    case nameof(this.DeviceCountGetBaseDll):
                    case nameof(this.DeviceSelectByIndexBaseDll):
                    case nameof(this.DeviceSelectByDeviceNumberBaseDll):
                    case nameof(this.DeviceNumberGetBaseDll):
                    case nameof(this.DeviceNumberSetBaseDll):
                        return FUNC_TYPE.BASE_DLL_CALL;

                    case nameof(Buffer.BufferUpdate):
                    case nameof(Buffer.BufferDataRemoveUnnecessary):
                    case nameof(Buffer.BufferUpdateRawList):
                    case nameof(Buffer.BufferUpdateRawListFill):
                    case nameof(Buffer.BufferUpdateDataList):
                        return FUNC_TYPE.BUFFER_UPDATE;

                    case nameof(Buffer.BufferAnalyzeMatchPattern):
                    case nameof(Buffer.BufferAnalyzeMatch):
                        return FUNC_TYPE.BUFFER_ANALYZE;

                    case nameof(Buffer.BufferCheck):
                        return FUNC_TYPE.BUFFER_CHECK;

                    case nameof(this.DeviceIdentityComplexWorkflow):
                    case nameof(this.DeviceUnselectComplexWorkflow):
                        return FUNC_TYPE.COMPLEX_WORKFLOW;

                    default:
                        return FUNC_TYPE.UNCLASSIFIED;
                }
            }
            */
        }
    }
}

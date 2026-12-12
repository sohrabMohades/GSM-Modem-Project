using System;
using System.Collections.Generic;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        /// <summary>
        /// Provides general-purpose helper methods for Device components.
        /// </summary>
        internal static class Helper
        {
            #region Value Helpers
            /// <summary>
            /// Returns the success or failure value based on the function result.
            /// </summary>
            internal static T SetValue<T>(FUNC_RESULT result, T successValue, T failValue) => result == FUNC_RESULT.SUCCESS ? successValue : failValue;
            /// <summary>
            /// Returns the appropriate internal value based on the function result
            /// and the internal value update condition.
            /// </summary>
            internal static T SetInternalValue<T>(FUNC_RESULT result, bool InternalValueSet, T successValue, T failValue, T LastInternalValue) => 
                InternalValueSet ? (result == FUNC_RESULT.SUCCESS ? successValue : failValue) : LastInternalValue;
            /// <summary>
            /// Determines the final execution result and validates the output value.
            /// </summary>
            /// <typeparam name="T">The type of the values being compared.</typeparam>
            /// <param name="DoubleCheck">Indicates whether the output requires double-check validation.</param>
            /// <param name="Result1">The result of the first execution.</param>
            /// <param name="Result2">The result of the second execution.</param>
            /// <param name="InputValue1">The first output value, which may be invalidated.</param>
            /// <param name="InputValue2">The second output value.</param>
            /// <param name="InvalidValue">The value assigned when validation fails.</param>
            /// <returns>The final execution result.</returns>
            #endregion

            #region Execution Helpers
            /// <summary>
            /// Determines the final execution result and validates the output value.
            /// </summary>
            internal static FUNC_RESULT ExecuteReturn<T>(bool DoubleCheck, FUNC_RESULT Result1, FUNC_RESULT Result2, ref T InputValue1, T InputValue2, T InvalidValue)
            {
                if (Result1 == FUNC_RESULT.MAJOR_ERROR || Result2 == FUNC_RESULT.MAJOR_ERROR) { InputValue1 = InvalidValue; return FUNC_RESULT.MAJOR_ERROR; }
                if (!DoubleCheck) { if (Result1 != FUNC_RESULT.SUCCESS) InputValue1 = InvalidValue; return Result1; }
                if (Result1 == FUNC_RESULT.SUCCESS && Result2 == FUNC_RESULT.SUCCESS && EqualityComparer<T>.Default.Equals(InputValue1, InputValue2)) return FUNC_RESULT.SUCCESS;
                InputValue1 = InvalidValue;
                return FUNC_RESULT.FAIL;
            }
            /// <summary>
            /// Converts a Boolean result to a function result.
            /// </summary>
            internal static FUNC_RESULT FuncResult(bool Result) => Result ? FUNC_RESULT.SUCCESS : FUNC_RESULT.FAIL;
            /// <summary>
            /// Converts the GSM status to a Boolean output.
            /// </summary>
            internal static bool XXXOutput(GSM_STATUS value) => value == GSM_STATUS.READY;
            /// <summary>
            /// Converts the GSM power state to a Boolean output.
            /// </summary>
            internal static bool XXXOutput(GSM_POWER_STATUS value) => value == GSM_POWER_STATUS.ON;
            internal static GSM_POWER_STATUS PowerType(FUNC_RESULT FuncResult, bool ResultBool) { if (FuncResult == FUNC_RESULT.SUCCESS && ResultBool) return GSM_POWER_STATUS.ON; else return GSM_POWER_STATUS.OFF; }
            #endregion
        }
    }
}

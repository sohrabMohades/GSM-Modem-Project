using GSM.Core.Source.Common;
using GSM.Core.Source.DllWrapper;
using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        /// <summary>
        /// Manages USB device selection and device identification.
        /// </summary>
        /// <remarks>
        /// Device identification and selection rules:
        ///
        /// 1. DeviceIndex has priority over DeviceNumber.
        ///    DeviceIndex identifies the physical USB device and is required
        ///    for device-specific operations.
        ///
        /// 2. DeviceNumber may be INVALID while the device is still accessible
        ///    through DeviceIndex. Basic operations such as DeviceNumberSet
        ///    and device information updates are still allowed.
        ///
        /// 3. Device-specific operations that require a reliably identified
        ///    modem, such as SMS sending and Inbox actions, require a valid
        ///    DeviceNumber.
        ///
        /// 4. DeviceNumber cannot be used to select a device when DeviceIndex
        ///    is INVALID. A valid DeviceNumber does not replace DeviceIndex.
        ///
        /// Examples:
        /// - Valid DeviceIndex + INVALID DeviceNumber:
        ///   The device can be selected by DeviceIndex and its DeviceNumber
        ///   can be retrieved or configured.
        ///
        /// - INVALID DeviceIndex + valid DeviceNumber:
        ///   The device cannot be selected or operated on through DeviceNumber.
        /// </remarks>
        internal sealed class USBInterface
        {
            private readonly Logger _logger;
            private readonly ManshoorGsmDllWrapper _dllWrapper;
            private readonly ErrorManager _errorManager;
            private readonly StateManager _stateManager;
            private readonly RuntimePropertiesUSBInterface _runtimeProperties;
            private readonly DeviceConfiguration _deviceConfiguration;
            internal USBInterface(Logger logger, ErrorManager errorManager, ManshoorGsmDllWrapper dllWrapper, StateManager stateManager, RuntimePropertiesUSBInterface usbInterface, DeviceConfiguration deviceConfiguration)
            { this._dllWrapper = dllWrapper; this._logger = logger; this._errorManager = errorManager; this._stateManager = stateManager; this._runtimeProperties = usbInterface; this._deviceConfiguration = deviceConfiguration; }

            /// <summary>
            /// Gets the number of connected GSM devices.
            /// </summary>
            /// <returns>The result of the operation.</returns>
            /// <remarks>
            /// Calls DeviceCount(ref int, bool) with:
            /// - DeviceCount: initialized to NUMBER_INVALID.
            /// - InternalValueSet: uses its default value (true).
            ///   Specifies whether the Runtime value should be updated.
            /// </remarks>
            internal FUNC_RESULT DeviceCount() { int DeviceCount = CommonDefinitions.NUMBER_INVALID; return this.DeviceCount(ref DeviceCount, InternalValueSet: true); }
            /// <summary>
            /// Gets the current number of connected GSM devices.
            /// </summary>
            /// <param name="DeviceCount">
            /// Receives the device count. Set to NUMBER_INVALID on failure.
            /// </param>
            /// <param name="InternalValueSet">
            /// Specifies whether the Runtime value should be updated.
            /// </param>
            /// <returns>
            /// The result of the operation.
            /// </returns>
            internal FUNC_RESULT DeviceCount(ref int DeviceCount, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.DeviceCount), FUNC_TYPE.UNCLASSIFIED);
                    result = this.DeviceCountExecute((int)TRY_COUNT.FAST, (int)OPERATION_DELAY_MS.SHORT, ref DeviceCount);
                    DeviceCount = Helper.SetValue(result, DeviceCount, CommonDefinitions.NUMBER_INVALID);
                    this._runtimeProperties.DeviceCount = Helper.SetInternalValue(result, InternalValueSet, DeviceCount, CommonDefinitions.NUMBER_INVALID, this._runtimeProperties.DeviceCount);
                    return result;
                }
                finally { this._logger.FuncEnd(result, DeviceCount); }
            }
            private FUNC_RESULT DeviceCountExecute(int loopCount, int Delay, ref int DeviceCount)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN, result1 = FUNC_RESULT.UNKNOWN, result2 = FUNC_RESULT.UNKNOWN;
                int resultCount = (int)FAIL_LIMIT.NUM_ERROR, deviceCount = CommonDefinitions.NUMBER_INVALID;
                try
                {
                    this._logger.FuncStart(nameof(this.DeviceCountExecute), FUNC_TYPE.UNCLASSIFIED);
                    while (loopCount-- > 0 && (result1 != FUNC_RESULT.SUCCESS || result2 != FUNC_RESULT.SUCCESS))
                    {
                        Thread.Sleep(Delay);
                        if (result1 != FUNC_RESULT.SUCCESS)
                        {
                            result1 = this.DeviceCountBase(ref DeviceCount); if (result1 != FUNC_RESULT.SUCCESS && --resultCount <= 0) break;
                        }
                        else if (this._deviceConfiguration.Execution.EnableDoubleReadValidation) result2 = this.DeviceCountBase(ref deviceCount);
                        else break;
                        if (result1 == FUNC_RESULT.MAJOR_ERROR || result2 == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    }
                    return result = Helper.ExecuteReturn(this._deviceConfiguration.Execution.EnableDoubleReadValidation, result1, result2, ref DeviceCount, deviceCount, CommonDefinitions.NUMBER_INVALID);
                }
                finally { this._logger.FuncEnd(result, deviceCount); }
            }
            private FUNC_RESULT DeviceCountBase(ref int DeviceCount)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.DeviceCountBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.DeviceCountBaseDll(ref DeviceCount);
                    result = (result == FUNC_RESULT.SUCCESS) ? this.DeviceCountBaseCheck(DeviceCount) : result;
                    DeviceCount = Helper.SetValue(result, DeviceCount, CommonDefinitions.NUMBER_INVALID);
                    return result;
                }
                finally { this._logger.FuncEnd(result, DeviceCount); }
            }
            private FUNC_RESULT DeviceCountBaseDll(ref int DeviceCount)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.DeviceCountBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    DeviceCount = this._dllWrapper.DeviceCount();
                    return result = this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS);
                }
                finally { this._logger.FuncEnd(result, DeviceCount); }
            }
            private FUNC_RESULT DeviceCountBaseCheck(int DeviceCount)
            {
                if (DeviceCount >= DEVICE_COUNT_MIN && DeviceCount <= DEVICE_COUNT_MAX) return FUNC_RESULT.SUCCESS;
                this._errorManager.ErrorSet(ERROR_CODE.DEVICE_COUNT, $"Device Count = {DeviceCount}");
                return FUNC_RESULT.FAIL;
            }

            /// <summary>
            /// Selects the device using the current Runtime DeviceIndex.
            /// </summary>
            /// <returns>The result of the operation.</returns>
            /// <remarks>
            /// Calls SelectByIndex(int, bool, bool) with:
            /// - DeviceIndex: Runtime USBInterface.DeviceIndex.
            ///   Index limited from MIN to MAX
            ///   Index UNSELECT = MAX resereved for Unselect Device
            /// - CheckDeviceNumber: uses its default value (true).
            /// - InternalValueSet: uses its default value (true).
            ///   Specifies whether the Runtime value should be updated.
            /// </remarks>
            internal FUNC_RESULT SelectByIndex() => this.SelectByIndex(this._runtimeProperties.DeviceIndex, CheckDeviceNumber: true, InternalValueSet: true);
            internal FUNC_RESULT SelectByIndex(int DeviceIndex, bool CheckDeviceNumber = true, bool InternalValueSet = true)
            {
                int deviceNumber = CommonDefinitions.NUMBER_INVALID;
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SelectByIndex), FUNC_TYPE.UNCLASSIFIED);
                    result = this.SelectByIndexExecute(DeviceIndex, (int)OPERATION_DELAY_MS.SHORT);
                    if (result == FUNC_RESULT.SUCCESS && CheckDeviceNumber)
                    {
                        result = this.DeviceNumberGetExecute((int)TRY_COUNT.NORMAL, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref deviceNumber);
                        if (result == FUNC_RESULT.SUCCESS) this._stateManager.USBSelectedByIndex(); else this._stateManager.USBNotSelected();
                        this._runtimeProperties.DeviceNumber = Helper.SetInternalValue(result, InternalValueSet, deviceNumber, CommonDefinitions.NUMBER_INVALID, this._runtimeProperties.DeviceNumber);
                    }
                    //--------decision for internal Index set to invalid
                    this._runtimeProperties.DeviceIndex = Helper.SetInternalValue(result, InternalValueSet, DeviceIndex, CommonDefinitions.NUMBER_INVALID, this._runtimeProperties.DeviceIndex);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { DeviceIndex, CheckDeviceNumber }); }
            }
            private FUNC_RESULT SelectByIndexExecute(int DeviceIndex, int Delay)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SelectByIndexExecute), FUNC_TYPE.UNCLASSIFIED);
                    Thread.Sleep(Delay);
                    return result = this.SelectByIndexBase(DeviceIndex);
                }
                finally { this._logger.FuncEnd(result, DeviceIndex); }
            }
            private FUNC_RESULT SelectByIndexBase(int DeviceIndex)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SelectByIndexBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.SelectByIndexBaseInputCheck(DeviceIndex);
                    return result = result == FUNC_RESULT.SUCCESS ? this.SelectByIndexBaseDll(DeviceIndex) : result;
                }
                finally { this._logger.FuncEnd(result, DeviceIndex); }
            }
            private FUNC_RESULT SelectByIndexBaseInputCheck(int DeviceIndex)
            {
                if (this.DeviceIndexRangeCheck(DeviceIndex)) return FUNC_RESULT.SUCCESS;
                this._errorManager.ErrorSet(ERROR_CODE.INVALID_INPUT, $"Device Index = {DeviceIndex} -> out of range");
                return FUNC_RESULT.MAJOR_ERROR;
            }
            private FUNC_RESULT SelectByIndexBaseDll(int DeviceIndex)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SelectByIndexBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    this._dllWrapper.SelectByDeviceIndex(Convert.ToInt16(DeviceIndex));
                    return result = this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS);
                }
                finally { this._logger.FuncEnd(result, DeviceIndex); }
            }

            /// <summary>
            /// Selects the device using the current Runtime DeviceNumber.
            /// </summary>
            /// <returns>The result of the operation.</returns>
            /// <remarks>
            /// Calls SelectByDeviceNumber(int, bool, bool) with:
            /// - DeviceNumber: Runtime USBInterface.DeviceNumber.
            ///   Device Number from MIN to MAX
            /// - CheckDeviceNumber: uses its default value (true).
            /// - InternalValueSet: uses its default value (true).
            ///   Specifies whether the Runtime value should be updated.
            /// </remarks>
            internal FUNC_RESULT SelectByDeviceNumber() => this.SelectByDeviceNumber(this._runtimeProperties.DeviceNumber, CheckDeviceNumber: true, InternalValueSet: true);
            internal FUNC_RESULT SelectByDeviceNumber(int DeviceNumber, bool CheckDeviceNumber = true, bool InternalValueSet = true)
            {
                int oldDeviceNumber = this._runtimeProperties.DeviceNumber;
                int deviceNumber = CommonDefinitions.NUMBER_INVALID;
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SelectByDeviceNumber), FUNC_TYPE.UNCLASSIFIED);
                    result = this.SelectByDeviceNumberExecute(DeviceNumber, (int)OPERATION_DELAY_MS.SHORT);
                    if (CheckDeviceNumber)
                    {
                        result = (result == FUNC_RESULT.SUCCESS) ? this.DeviceNumberGetExecute((int)TRY_COUNT.NORMAL, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref deviceNumber) : result;
                        if (result == FUNC_RESULT.SUCCESS) this._stateManager.USBSelectedByDeviceNumber(); else this._stateManager.USBNotSelected();
                        result = (result == FUNC_RESULT.SUCCESS && (DeviceNumber != oldDeviceNumber && oldDeviceNumber != CommonDefinitions.NUMBER_INVALID || DeviceNumber != deviceNumber)) ? FUNC_RESULT.MAJOR_ERROR : result;
                        this._runtimeProperties.DeviceNumber = Helper.SetInternalValue(result, InternalValueSet, DeviceNumber, CommonDefinitions.NUMBER_INVALID, this._runtimeProperties.DeviceNumber);
                    }
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { DeviceNumber, oldDeviceNumber, CheckDeviceNumber }); }
            }
            private FUNC_RESULT SelectByDeviceNumberExecute(int DeviceNumber, int Delay)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SelectByDeviceNumberExecute), FUNC_TYPE.UNCLASSIFIED);
                    Thread.Sleep(Delay);
                    return result = this.SelectByDeviceNumberBase(DeviceNumber);
                }
                finally { this._logger.FuncEnd(result, new { DeviceNumber }); }
            }
            private FUNC_RESULT SelectByDeviceNumberBase(int DeviceNumber)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SelectByDeviceNumberBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.SelectByDeviceNumberBaseInputCheck(DeviceNumber);
                    return result = result == FUNC_RESULT.SUCCESS ? this.SelectByDeviceNumberBaseDll(DeviceNumber) : result;
                }
                finally { this._logger.FuncEnd(result, new { DeviceNumber }); }
            }
            private FUNC_RESULT SelectByDeviceNumberBaseInputCheck(int DeviceNumber)
            {
                if (this.DeviceNumberRangeCheck(DeviceNumber)) return FUNC_RESULT.SUCCESS;
                this._errorManager.ErrorSet(ERROR_CODE.INVALID_INPUT, $"Device Number = {DeviceNumber} -> out of range");
                return FUNC_RESULT.MAJOR_ERROR;
            }
            private FUNC_RESULT SelectByDeviceNumberBaseDll(int DeviceNumber)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.SelectByDeviceNumberBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    this._dllWrapper.SelectByDeviceNumber(Convert.ToInt16(DeviceNumber));
                    return result = this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS);
                }
                finally { this._logger.FuncEnd(result, new { DeviceNumber }); }
            }

            /// <summary>
            /// Gets the DeviceNumber of the currently selected device.
            /// </summary>
            /// <returns>The result of the operation.</returns>
            /// <remarks>
            /// Calls DeviceNumberGet(ref int, bool) with:
            /// - DeviceNumber: initialized to NUMBER_INVALID.
            /// - InternalValueSet: uses its default value (true).
            ///   Specifies whether the Runtime value should be updated.
            ///   </remarks>
            internal FUNC_RESULT DeviceNumberGet() { int DeviceNumber = CommonDefinitions.NUMBER_INVALID; return this.DeviceNumberGet(ref DeviceNumber, InternalValueSet: true); }
            internal FUNC_RESULT DeviceNumberGet(ref int DeviceNumber, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.DeviceNumberGet), FUNC_TYPE.UNCLASSIFIED);
                    result = this.DeviceNumberGetExecute(!this._deviceConfiguration.Buffer.BufferCheck ? (int)TRY_COUNT.NORMAL : (int)TRY_COUNT.BUFFER_CHECK, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref DeviceNumber);
                    DeviceNumber = Helper.SetValue(result, DeviceNumber, CommonDefinitions.NUMBER_INVALID);
                    this._runtimeProperties.DeviceNumber = Helper.SetInternalValue(result, InternalValueSet, DeviceNumber, CommonDefinitions.NUMBER_INVALID, this._runtimeProperties.DeviceNumber);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { DeviceNumber }); }
            }
            private FUNC_RESULT DeviceNumberGetExecute(int loopCount, int Delay, ref int DeviceNumber)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.DeviceNumberGetExecute), FUNC_TYPE.UNCLASSIFIED);
                    return result = (this._deviceConfiguration.Buffer.BufferCheck) ?
                        this.DeviceNumberGetExecuteBufferCheck(loopCount, Delay, ref DeviceNumber) :
                        this.DeviceNumberGetExecuteNormal(loopCount, Delay, ref DeviceNumber);
                }
                finally { this._logger.FuncEnd(result, new { DeviceNumber, this._deviceConfiguration.Buffer.BufferCheck }); }
            }
            private FUNC_RESULT DeviceNumberGetExecuteNormal(int loopCount, int Delay, ref int DeviceNumber)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN, result1 = FUNC_RESULT.UNKNOWN, result2 = FUNC_RESULT.UNKNOWN;
                int deviceNumber = CommonDefinitions.NUMBER_INVALID;
                try
                {
                    this._logger.FuncStart(nameof(this.DeviceNumberGetExecuteNormal), FUNC_TYPE.UNCLASSIFIED);
                    while (loopCount-- > 0 && (result1 != FUNC_RESULT.SUCCESS || result2 != FUNC_RESULT.SUCCESS))
                    {
                        Thread.Sleep(Delay);
                        if (result1 != FUNC_RESULT.SUCCESS) result1 = this.DeviceNumberGetBase(ref DeviceNumber);
                        else if (this._deviceConfiguration.Execution.EnableDoubleReadValidation) result2 = this.DeviceNumberGetBase(ref deviceNumber);
                        else break;
                        if (result1 == FUNC_RESULT.MAJOR_ERROR || result2 == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    }
                    return result = Helper.ExecuteReturn(this._deviceConfiguration.Execution.EnableDoubleReadValidation, result1, result2, ref DeviceNumber, deviceNumber, CommonDefinitions.NUMBER_INVALID);
                }
                finally { this._logger.FuncEnd(result, new { DeviceNumber }); }
            }
            //--------------------------InComplete----------------------------------
            private FUNC_RESULT DeviceNumberGetExecuteBufferCheck(int loopCount, int Delay, ref int DeviceNumber)
            {
                return FUNC_RESULT.FAIL;
            }
            private FUNC_RESULT DeviceNumberGetBase(ref int DeviceNumber)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.DeviceNumberGetBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.DeviceNumberGetBaseDll(ref DeviceNumber);
                    result = result == FUNC_RESULT.SUCCESS ? this.DeviceNumberGetBaseCheck(DeviceNumber) : result;
                    DeviceNumber = Helper.SetValue(result, DeviceNumber, CommonDefinitions.NUMBER_INVALID);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { DeviceNumber }); }
            }
            private FUNC_RESULT DeviceNumberGetBaseDll(ref int DeviceNumber)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.DeviceNumberGetBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    if (this._dllWrapper.DeviceNumberGet(ref DeviceNumber)) return result = FUNC_RESULT.SUCCESS;
                    if (this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS) == FUNC_RESULT.MAJOR_ERROR) return result = FUNC_RESULT.MAJOR_ERROR;
                    this._errorManager.ErrorSet(ERROR_CODE.DEVICE_NUMBER_GET, $"Device Number = {DeviceNumber}");
                    return result = FUNC_RESULT.FAIL;
                }
                finally { this._logger.FuncEnd(result, new { DeviceNumber }); }
            }
            private FUNC_RESULT DeviceNumberGetBaseCheck(int DeviceNumber)
            {
                if (this.DeviceNumberRangeCheck(DeviceNumber)) return FUNC_RESULT.SUCCESS;
                this._errorManager.ErrorSet(ERROR_CODE.INVALID_INPUT, $"Device Number = {DeviceNumber} -> out of range");
                return FUNC_RESULT.MAJOR_ERROR;
            }

            /// <summary>
            /// Sets the DeviceNumber of the modem selected by its DeviceIndex.
            /// Select the target modem using its physical DeviceIndex.
            /// Read DeviceNumber to verify the initial selection.
            /// Stop if the target modem cannot be verified.
            /// Skip the update if the requested DeviceNumber is already assigned.
            /// </summary>
            internal FUNC_RESULT DeviceNumberSet(int DeviceNumber, bool DeviceNumberCheck = true, bool InternalValueSet = true)
            {
                int deviceNumber = CommonDefinitions.NUMBER_INVALID;
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.DeviceNumberSet), FUNC_TYPE.UNCLASSIFIED);
                    //Device Select By Index
                    result = this.SelectByIndexExecute(this._runtimeProperties.DeviceIndex, (int)OPERATION_DELAY_MS.SHORT);
                    //Device Number Get for check
                    result = (result == FUNC_RESULT.SUCCESS) ? this.DeviceNumberGetExecute((int)TRY_COUNT.NORMAL, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref deviceNumber) : result;
                    //check Device Index Selected correctly
                    if (result != FUNC_RESULT.SUCCESS) { this._stateManager.USBNotSelected(); return result; }
                    //check new Device Number is not equal prior Device Number
                    if (DeviceNumber == deviceNumber)
                    {
                        this._runtimeProperties.DeviceNumber = Helper.SetInternalValue(result, InternalValueSet, deviceNumber, CommonDefinitions.NUMBER_INVALID, this._runtimeProperties.DeviceNumber);
                        this._stateManager.USBSelectedByIndex();
                        return result;
                    }
                    //Set new Device Number
                    result = (result == FUNC_RESULT.SUCCESS) ? this.DeviceNumberSetExecute(DeviceNumber, (int)OPERATION_DELAY_MS.SHORT) : result;
                    //Set new Device Number check
                    if (DeviceNumberCheck && result == FUNC_RESULT.SUCCESS)
                    {
                        //Device Select by Index after long time, because after Device Number Set -> Hardware restart happen
                        result = this.SelectByIndexExecute(this._runtimeProperties.DeviceIndex, (int)OPERATION_DELAY_MS.AFTER_DEVICE_NUM_CHANGE);
                        //Device Number Get for check
                        result = (result == FUNC_RESULT.SUCCESS) ? this.DeviceNumberGetExecute((int)TRY_COUNT.NORMAL, (int)OPERATION_DELAY_MS.NORMAL_SHORT, ref deviceNumber) : result;
                        //what is Device Select status ?
                        if (result == FUNC_RESULT.SUCCESS) this._stateManager.USBSelectedByIndex(); else this._stateManager.USBNotSelected();
                        //Device Number Get value is equal Device Number Set value ?
                        result = (result == FUNC_RESULT.SUCCESS && DeviceNumber != deviceNumber) ? FUNC_RESULT.MAJOR_ERROR : result;
                    }
                    //if New Device Number NOT checked then set Device Select Status
                    if (!DeviceNumberCheck) this._stateManager.USBSelectedByIndex();
                    this._runtimeProperties.DeviceNumber = Helper.SetInternalValue(result, InternalValueSet, DeviceNumber, CommonDefinitions.NUMBER_INVALID, this._runtimeProperties.DeviceNumber);
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { DeviceNumberNew = DeviceNumber, DeviceNumberCheck = DeviceNumberCheck, DeviceNumberCheckValue = deviceNumber }); }
            }
            private FUNC_RESULT DeviceNumberSetExecute(int DeviceNumber, int Delay)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.DeviceNumberSetExecute), FUNC_TYPE.UNCLASSIFIED);
                    Thread.Sleep(Delay);
                    return result = this.DeviceNumberSetBase(DeviceNumber);
                }
                finally { this._logger.FuncEnd(result, new { DeviceNumber }); }
            }
            private FUNC_RESULT DeviceNumberSetBase(int DeviceNumber)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.DeviceNumberSetBase), FUNC_TYPE.UNCLASSIFIED);
                    result = this.DeviceNumberSetBaseInputCheck(DeviceNumber);
                    return result = result == FUNC_RESULT.SUCCESS ? this.DeviceNumberSetBaseDll(DeviceNumber) : result;
                }
                finally { this._logger.FuncEnd(result, new { DeviceNumber }); }
            }
            private FUNC_RESULT DeviceNumberSetBaseInputCheck(int DeviceNumber)
            {
                if (this.DeviceNumberRangeCheck(DeviceNumber)) return FUNC_RESULT.SUCCESS;
                this._errorManager.ErrorSet(ERROR_CODE.INVALID_INPUT, $"Device Number = {DeviceNumber}");
                return FUNC_RESULT.MAJOR_ERROR;
            }
            private FUNC_RESULT DeviceNumberSetBaseDll(int DeviceNumber)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.DeviceNumberSetBaseDll), FUNC_TYPE.UNCLASSIFIED);
                    this._dllWrapper.DeviceNumberSet(DeviceNumber);
                    return result = this._errorManager.DllWrapperHasError(FUNC_RESULT.SUCCESS);
                }
                finally { this._logger.FuncEnd(result, new { DeviceNumber }); }
            }

            // ================== Device Unselection ==================
            internal FUNC_RESULT DeviceUnselect()
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.DeviceUnselect), FUNC_TYPE.UNCLASSIFIED);
                    result = this.SelectByIndex(DEVICE_INDEX_UNSELECT, CheckDeviceNumber: false, InternalValueSet: false);
                    this._stateManager.USBNotSelected();
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { this._runtimeProperties.DeviceIndex }); }
            }

            //Device Index
            internal bool DeviceIndexRangeCheck(int DeviceIndex) => (DeviceIndex >= DEVICE_INDEX_MIN && DeviceIndex <= DEVICE_INDEX_MAX) ? true : false;

            //Device Number
            private bool DeviceNumberRangeCheck(int DeviceNumber) => (DeviceNumber >= DEVICE_NUMBER_MIN && DeviceNumber <= DEVICE_NUMBER_MAX) ? true : false;
        }
    }
}

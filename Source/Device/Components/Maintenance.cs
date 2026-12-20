using GSM.Core.Source.Common;
using System;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        /// <summary>
        /// Coordinates device identification, refresh, and recovery workflows.
        /// </summary>
        /// <remarks>
        /// This component combines lower-level operations provided by other device
        /// components to identify the device, verify its operational state, and
        /// restore its runtime information.
        /// </remarks>
        internal sealed partial class Maintenance
        {
            private readonly Logger _logger;
            private readonly ErrorManager _errorManager;
            private readonly StateManager _stateManager;
            private readonly USBInterface _usbInterface;
            private readonly Properties _properties;
            private readonly RuntimeProperties _runtimeProperties;
            // Dependencies
            /// <summary>
            /// Initializes a new instance of the <see cref="Maintenance"/> class.
            /// </summary>
            /// <param name="logger">
            /// The device logger used to record workflow execution.
            /// </param>
            /// <param name="usbInterface">
            /// The USB interface component used to select and verify the device.
            /// </param>
            /// <param name="properties">
            /// The properties component used to test the GSM connection, control GSM
            /// power, and retrieve device properties.
            /// </param>
            /// <param name="runtimeProperties">
            /// The runtime properties instance used to access and reset the device's
            /// stored property values.
            /// </param>
            internal Maintenance(Logger logger, ErrorManager errorManager, StateManager stateManager, USBInterface usbInterface, Properties properties, RuntimeProperties runtimeProperties)
            { this._logger = logger; this._errorManager = errorManager; this._stateManager = stateManager; this._usbInterface = usbInterface; this._properties = properties; this._runtimeProperties = runtimeProperties; }

            /// <summary>
            /// Identifies a device by its USB device index.
            /// </summary>
            /// <param name="DeviceIndex">
            /// The USB device index used to select the device.
            /// </param>
            /// <returns>
            /// <see cref="FUNC_RESULT.SUCCESS"/> if the device is selected, the GSM
            /// connection is established, and the IMEI is retrieved successfully;
            /// otherwise, the corresponding failure result.
            /// </returns>
            internal FUNC_RESULT DeviceIdentity(int DeviceIndex) { int DeviceNumber = CommonDefinitions.NUMBER_INVALID; string IMEI = CommonDefinitions.STRING_INVALID; return this.DeviceIdentity(DeviceIndex, ref DeviceNumber, ref IMEI); }
            /// <summary>
            /// Identifies a device by its USB device index and retrieves its device number
            /// and IMEI.
            /// </summary>
            /// <param name="DeviceIndex">
            /// The USB device index used to select the device.
            /// </param>
            /// <param name="DeviceNumber">
            /// Returns the device number stored in the device runtime properties.
            /// </param>
            /// <param name="IMEI">
            /// Returns the IMEI stored in the device runtime properties.
            /// </param>
            /// <returns>
            /// <see cref="FUNC_RESULT.SUCCESS"/> if the device is selected, the GSM
            /// connection is established, and the IMEI is retrieved successfully.
            /// <see cref="FUNC_RESULT.FAIL"/> indicates that the operation could not be
            /// completed. Major errors and unknown results are returned without proceeding
            /// to subsequent identity operations.
            /// </returns>
            internal FUNC_RESULT DeviceIdentity(int DeviceIndex, ref int DeviceNumber, ref string IMEI)
            {
                GSM_CONNECTION_STATUS gsmConnectionStatus = GSM_CONNECTION_STATUS.UNKNOWN;
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                try
                {
                    this._logger.FuncStart(nameof(this.DeviceIdentity), FUNC_TYPE.UNCLASSIFIED);
                    RuntimePropertiesReset();
                    result = this._usbInterface.SelectByIndex(DeviceIndex, CheckDeviceNumber: true, InternalValueSet: true);
                    if (result == FUNC_RESULT.SUCCESS)
                    {
                        result = this._properties.GSMConnectionTest(ref gsmConnectionStatus, InternalValueSet: true);
                        if (gsmConnectionStatus == GSM_CONNECTION_STATUS.ON) result = this._properties.IMEI();
                        else if (result == FUNC_RESULT.FAIL)
                        {
                            result = this._properties.GSMPowerSet();
                            if (result == FUNC_RESULT.SUCCESS)
                            {
                                result = this._properties.GSMConnectionTest(ref gsmConnectionStatus, InternalValueSet: true);
                                if (gsmConnectionStatus == GSM_CONNECTION_STATUS.ON) result = this._properties.IMEI();
                            }
                        }
                    }
                    DeviceNumber = this._runtimeProperties.USBInterface.DeviceNumber;
                    IMEI = this._runtimeProperties.Hardware.IMEI;
                    return result;
                }
                finally { this._logger.FuncEnd(result, new { DeviceIndex = DeviceIndex }); }
            }

            /// <summary>
            /// Refreshes the device runtime properties and verifies its operational state.
            /// </summary>
            /// <param name="PowerOnAllow">
            /// Specifies whether the modem is allowed to be powered on when the refresh
            /// workflow determines that powering on may resolve the detected problem.
            /// </param>
            /// <returns>
            /// <see cref="FUNC_RESULT.SUCCESS"/> if the refresh workflow completes
            /// successfully; <see cref="FUNC_RESULT.FAIL"/> if the device requires
            /// power-on or the SIM is not ready; otherwise,
            /// <see cref="FUNC_RESULT.MAJOR_ERROR"/>.
            /// </returns>
            internal FUNC_RESULT DeviceRefresh(bool PowerOnAllow = true)
            {
                REFRESH_RESULT refreshResult = REFRESH_RESULT.UNKNOWN_ERROR;
                refreshResult = this.DeviceRefreshHelper(ErrorStop: true, InternalValueSet: true);
                if ((refreshResult == REFRESH_RESULT.NEED_POWER_ON || refreshResult == REFRESH_RESULT.MAYBE_POWER_ON_SOLVE) && PowerOnAllow)
                    if (this._properties.GSMPowerSet(PowerSet: true, PowerCheck: true, InternalValueSet: true) == FUNC_RESULT.SUCCESS) refreshResult = this.DeviceRefreshHelper(true);
                return this.DeviceRefreshResult(refreshResult);
            }
            /// <summary>
            /// Converts the refresh workflow result into a function result.
            /// </summary>
            /// <param name="RefreshResult">
            /// The final result produced by the refresh workflow.
            /// </param>
            /// <returns>
            /// <see cref="FUNC_RESULT.SUCCESS"/> when the refresh succeeds;
            /// <see cref="FUNC_RESULT.FAIL"/> when the device requires power-on or the SIM
            /// is not ready; otherwise, <see cref="FUNC_RESULT.MAJOR_ERROR"/>.
            /// </returns>
            private FUNC_RESULT DeviceRefreshResult(REFRESH_RESULT RefreshResult)
            {
                if (RefreshResult == REFRESH_RESULT.SUCCEED) return FUNC_RESULT.SUCCESS;
                else if (RefreshResult == REFRESH_RESULT.NEED_POWER_ON || RefreshResult == REFRESH_RESULT.SIM_NOT_READY) return FUNC_RESULT.FAIL;
                else return FUNC_RESULT.MAJOR_ERROR;
            }
            /// <summary>
            /// Executes the device refresh workflow by verifying device selection,
            /// resetting runtime properties, and retrieving the device properties.
            /// </summary>
            /// <param name="ErrorStop">
            /// Specifies whether the workflow stops when an operation returns
            /// <see cref="FUNC_RESULT.FAIL"/>. Major errors always stop the workflow.
            /// </param>
            /// <param name="InternalValueSet">
            /// Specifies whether the results of individual property operations are
            /// applied to their corresponding runtime properties. When false, those
            /// operations do not update the runtime properties.
            /// </param>
            /// <returns>
            /// The refresh result representing the most significant condition detected
            /// during the workflow.
            /// </returns>
            private FUNC_RESULT DeviceRefreshHelper(bool ErrorStop = true, bool InternalValueSet = true)
            {
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN, result1 = FUNC_RESULT.UNKNOWN;
                //Device Selection check
                result = this._usbInterface.SelectByDeviceNumber(this._runtimeProperties.USBInterface.DeviceNumber, CheckDeviceNumber: true, InternalValueSet: false);
                if (result != FUNC_RESULT.SUCCESS) return result;
                //Reset internal value
                this.RuntimePropertiesReset();
                //Connection Check
                result = this._properties.GSMPowerGet();
                if ((result == FUNC_RESULT.FAIL && ErrorStop) || result == FUNC_RESULT.MAJOR_ERROR) return result;
                result1 = this._properties.GSMConnectionTest();
                if ((result1 == FUNC_RESULT.FAIL && ErrorStop) || result1 == FUNC_RESULT.MAJOR_ERROR) return result = result1;
                result = (result1 != FUNC_RESULT.SUCCESS) ? result1 : result;
                //Hardware
                result1 = this._properties.IMEI();
                if ((result1 == FUNC_RESULT.FAIL && ErrorStop) || result1 == FUNC_RESULT.MAJOR_ERROR) return result = result1;
                result = (result1 != FUNC_RESULT.SUCCESS) ? result1 : result;
                result1 = this._properties.SoftwareVersion();
                result1 = this._properties.HardwareModel();
                result1 = this._properties.GSMDateTimeGet();
                //SIM
                result1 = this._properties.SimID();
                if ((result1 == FUNC_RESULT.FAIL && ErrorStop) || result1 == FUNC_RESULT.MAJOR_ERROR) return result = result1;
                result = (result1 != FUNC_RESULT.SUCCESS) ? result1 : result;
                result1 = this._properties.SimStatus();
                if ((result1 == FUNC_RESULT.FAIL && ErrorStop) || result1 == FUNC_RESULT.MAJOR_ERROR) return result = result1;
                result = (result1 != FUNC_RESULT.SUCCESS) ? result1 : result;
                result1 = this._properties.NationalMobileID();
                if ((result1 == FUNC_RESULT.FAIL && ErrorStop) || result1 == FUNC_RESULT.MAJOR_ERROR) return result = result1;
                result = (result1 != FUNC_RESULT.SUCCESS) ? result1 : result;
                //Network
                result1 = this._properties.Signal();
                if ((result1 == FUNC_RESULT.FAIL && ErrorStop) || result1 == FUNC_RESULT.MAJOR_ERROR) return result = result1;
                result = (result1 != FUNC_RESULT.SUCCESS) ? result1 : result;
                result1 = this._properties.NetworkNameGet();
                if ((result1 == FUNC_RESULT.FAIL && ErrorStop) || result1 == FUNC_RESULT.MAJOR_ERROR) return result = result1;
                result = (result1 != FUNC_RESULT.SUCCESS) ? result1 : result;
                result1 = this._properties.SMSCenterGet();
                return result;
            }
            /// <summary>
            /// Resets runtime properties that are retrieved during device identification
            /// and refresh operations.
            /// </summary>
            /// <remarks>
            /// USB interface properties, including the device index and device number,
            /// are intentionally preserved because they are required to identify and
            /// select the device.
            /// </remarks>
            private void RuntimePropertiesReset()
            {
                this._runtimeProperties.Hardware.IMEI = CommonDefinitions.STRING_INVALID;
                this._runtimeProperties.Hardware.GsmPower = GSM_POWER_STATUS.UNKNOWN;
                this._runtimeProperties.Hardware.GsmConnectionTest = GSM_CONNECTION_STATUS.UNKNOWN;
                this._runtimeProperties.SIM.SIMStatus = CommonDefinitions.SIM_STATUS.UNKNOWN;
                this._runtimeProperties.SIM.MobileNumber = CommonDefinitions.STRING_INVALID;
                this._runtimeProperties.SIM.SIMID = CommonDefinitions.STRING_INVALID;
                this._runtimeProperties.Network.ModemSignal = CommonDefinitions.NUMBER_INVALID;
                this._runtimeProperties.Hardware.SoftwareVersion = CommonDefinitions.STRING_INVALID;
                this._runtimeProperties.Hardware.HardwareModel = CommonDefinitions.STRING_INVALID;
                this._runtimeProperties.Hardware.GsmDateTime = CommonDefinitions.STRING_INVALID;
                this._runtimeProperties.Network.SMSCenter = CommonDefinitions.STRING_INVALID;
                this._runtimeProperties.Network.NetworkName = CommonDefinitions.STRING_INVALID;
                this._runtimeProperties.SIM.NationalMobileID = CommonDefinitions.STRING_INVALID;
                this._runtimeProperties.Inbox.TotalSpace = CommonDefinitions.NUMBER_INVALID;
                this._runtimeProperties.Inbox.SMSNumber = CommonDefinitions.NUMBER_INVALID;
            }
        }
    }
}

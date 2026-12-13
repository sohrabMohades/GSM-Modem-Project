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
            internal Maintenance(Logger logger, USBInterface usbInterface, Properties properties, RuntimeProperties runtimeProperties)
            { this._logger = logger; this._usbInterface = usbInterface; this._properties = properties; this._runtimeProperties = runtimeProperties; }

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
            private REFRESH_RESULT DeviceRefreshHelper(bool ErrorStop = true, bool InternalValueSet = true)
            {
                int deviceNumber = CommonDefinitions.NUMBER_INVALID;
                GSM_POWER_STATUS gsmPowerStatus = GSM_POWER_STATUS.UNKNOWN;
                GSM_CONNECTION_STATUS gsmConnectionStatus = GSM_CONNECTION_STATUS.UNKNOWN;
                CommonDefinitions.SIM_STATUS simStatus = CommonDefinitions.SIM_STATUS.UNKNOWN;
                FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
                REFRESH_RESULT refreshResult = REFRESH_RESULT.SUCCEED;
                //Device Selection check
                result = this._usbInterface.DeviceNumberGet(ref deviceNumber, InternalValueSet: false);
                if (result == FUNC_RESULT.MAJOR_ERROR) return REFRESH_RESULT.DEVICE_NOT_SELECT;
                if (result != FUNC_RESULT.SUCCESS)
                {
                    result = this._usbInterface.SelectByDeviceNumber(this._runtimeProperties.USBInterface.DeviceNumber, CheckDeviceNumber: true, InternalValueSet: false);
                    if (result != FUNC_RESULT.SUCCESS) return REFRESH_RESULT.DEVICE_NOT_SELECT;
                }
                else if (deviceNumber != this._runtimeProperties.USBInterface.DeviceNumber) return REFRESH_RESULT.DEVICE_NUMBER_CHANGED;
                //Reset internal value
                this.RuntimePropertiesReset();
                //Hardware Check
                //Power ON Check
                result = this._properties.GSMPowerGet(ref gsmPowerStatus, InternalValueSet: InternalValueSet);
                if (result != FUNC_RESULT.SUCCESS && gsmPowerStatus == GSM_POWER_STATUS.STARTUP) ;// ****** need decision for wait and check power again ******
                refreshResult = DeviceRefreshCheck(result, refreshResult, REFRESH_RESULT.NEED_POWER_ON);
                if ((result == FUNC_RESULT.FAIL && ErrorStop) || result == FUNC_RESULT.MAJOR_ERROR) return refreshResult;
                //Connection Test
                result = this._properties.GSMConnectionTest(ref gsmConnectionStatus, InternalValueSet: InternalValueSet);
                refreshResult = DeviceRefreshCheck(result, refreshResult, REFRESH_RESULT.MAYBE_POWER_ON_SOLVE);
                if ((result == FUNC_RESULT.FAIL && ErrorStop) || result == FUNC_RESULT.MAJOR_ERROR) return refreshResult;
                //IMEI
                result = this._properties.IMEI();
                refreshResult = DeviceRefreshCheck(result, refreshResult, REFRESH_RESULT.MAYBE_POWER_ON_SOLVE);
                if ((result == FUNC_RESULT.FAIL && ErrorStop) || result == FUNC_RESULT.MAJOR_ERROR) return refreshResult;
                //Software Version
                result = this._properties.SoftwareVersion();
                refreshResult = DeviceRefreshCheck(result, refreshResult);
                //Hardware Model
                result = this._properties.HardwareModel();
                refreshResult = DeviceRefreshCheck(result, refreshResult);
                //SIM ID
                result = this._properties.SimID();
                refreshResult = DeviceRefreshCheck(result, refreshResult, REFRESH_RESULT.MAYBE_POWER_ON_SOLVE);
                if ((result == FUNC_RESULT.FAIL && ErrorStop) || result == FUNC_RESULT.MAJOR_ERROR) return refreshResult;
                //SIM Status
                result = this._properties.SimStatus(ref simStatus, InternalValueSet: InternalValueSet);
                refreshResult = DeviceRefreshCheck(result, refreshResult, simStatus == CommonDefinitions.SIM_STATUS.PIN_PUK_ERROR ? REFRESH_RESULT.SIM_NOT_READY : REFRESH_RESULT.MAYBE_POWER_ON_SOLVE);
                if ((result == FUNC_RESULT.FAIL && ErrorStop) || result == FUNC_RESULT.MAJOR_ERROR) return refreshResult;
                //National Mobile ID
                result = this._properties.NationalMobileID();
                refreshResult = DeviceRefreshCheck(result, refreshResult);
                //Signal
                result = this._properties.Signal();
                refreshResult = DeviceRefreshCheck(result, refreshResult, REFRESH_RESULT.MAYBE_POWER_ON_SOLVE);
                if ((result == FUNC_RESULT.FAIL && ErrorStop) || result == FUNC_RESULT.MAJOR_ERROR) return refreshResult;
                //Network Name
                result = this._properties.NetworkNameGet();
                refreshResult = DeviceRefreshCheck(result, refreshResult, REFRESH_RESULT.MAYBE_POWER_ON_SOLVE);
                if ((result == FUNC_RESULT.FAIL && ErrorStop) || result == FUNC_RESULT.MAJOR_ERROR) return refreshResult;
                //SMS Center
                result = this._properties.SMSCenterGet();
                refreshResult = DeviceRefreshCheck(result, refreshResult);
                //GSM DateTime Get -> GSMDateTime NOT important so NOT allow change Refresh Result, only update
                result = this._properties.GSMDateTimeGet();
                return refreshResult;
            }
            /// <summary>
            /// Updates the refresh result when an operation fails.
            /// </summary>
            /// <param name="Result">
            /// The result of the operation being evaluated.
            /// </param>
            /// <param name="RefreshResult">
            /// The current accumulated refresh result.
            /// </param>
            /// <returns>
            /// The current refresh result when the operation succeeds or an existing
            /// refresh result already represents a detected problem; otherwise,
            /// <see cref="REFRESH_RESULT.MINOR_ERROR"/>.
            /// </returns>
            private static REFRESH_RESULT DeviceRefreshCheck(FUNC_RESULT Result, REFRESH_RESULT RefreshResult)
            {
                //Note : bigger RefreshResult number say Problem is Major from less number, So NEVER Bigger number replace with Smaller number
                if (Result == FUNC_RESULT.SUCCESS || (int)RefreshResult > (int)REFRESH_RESULT.MINOR_ERROR) return RefreshResult;
                else return REFRESH_RESULT.MINOR_ERROR;
            }
            /// <summary>
            /// Updates the refresh result using the severity of the detected condition.
            /// </summary>
            /// <param name="Result">
            /// The result of the operation being evaluated.
            /// </param>
            /// <param name="RefreshResult">
            /// The current accumulated refresh result.
            /// </param>
            /// <param name="RefreshResultNew">
            /// The refresh result associated with the operation being evaluated.
            /// </param>
            /// <returns>
            /// The current refresh result when the operation succeeds or the current
            /// result has higher severity; otherwise, the new refresh result.
            /// </returns>
            private static REFRESH_RESULT DeviceRefreshCheck(FUNC_RESULT Result, REFRESH_RESULT RefreshResult, REFRESH_RESULT RefreshResultNew)
            {
                //Note : bigger RefreshResult number say Problem is Major from less number, So NEVER Bigger number replace with Smaller number
                if (Result == FUNC_RESULT.SUCCESS || (int)RefreshResult > (int)RefreshResultNew) return RefreshResult;
                else return RefreshResultNew;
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

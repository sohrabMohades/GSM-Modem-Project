using GSM.Core.Source.Common;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {

        //DeviceManager -> Discovery Scope
        //Device Identity
        private FUNC_RESULT DeviceIdentityComplexWorkflow(int DeviceIndex, ref int DeviceNumber, ref string IMEI)
        {
            bool internalValueSet = true, checkDeviceNumber = true, gsmIsConnect = false, power = true, powerCheck = true;
            int tempInt = 0;
            string tempStr = string.Empty;
            FUNC_RESULT result = FUNC_RESULT.UNKNOWN;
            try
            {
                this._logger.FuncStart(nameof(this.DeviceIdentityComplexWorkflow), this.FuncType(nameof(this.DeviceIdentityComplexWorkflow)));
                result = this.DeviceSelectByIndexWorkflow(DeviceIndex, checkDeviceNumber, internalValueSet);
                if (result == FUNC_RESULT.SUCCESS)
                {
                    result = this.GSMIsConnectWorkflow(ref gsmIsConnect, internalValueSet);
                    if (gsmIsConnect)
                        result = this.IMEIGetWorkflow(ref IMEI, internalValueSet);
                    else if (result == FUNC_RESULT.FAIL)
                    {
                        result = this.GSMPowerSetWorkflow(power, powerCheck, internalValueSet);
                        if (result == FUNC_RESULT.SUCCESS)
                        {
                            result = this.GSMIsConnectWorkflow(ref gsmIsConnect, internalValueSet);
                            if (result == FUNC_RESULT.SUCCESS) result = this.IMEIGetWorkflow(ref IMEI, internalValueSet);
                        }
                    }
                }
                this.XXXSetValue(result, this._runtime.Properties.USBInterface.DeviceNumber, CommonDefinitions.NUMBER_INVALID, ref DeviceNumber, ref tempInt, internalValueSet);
                this.XXXSetValue(result, this._runtime.Properties.Hardware.IMEI, CommonDefinitions.STRING_INVALID, ref IMEI, ref tempStr, internalValueSet);
                return result;
            }
            finally { this._logger.FuncEnd(result, new { DeviceIndex, DeviceNumber, IMEI, checkDeviceNumber, power, powerCheck }); }
        }
        //End : Device Identity
        //End : DeviceManager -> Discovery Scope


    }
}

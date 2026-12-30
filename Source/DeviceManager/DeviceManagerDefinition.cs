namespace GSM.Core.Source.DeviceManager
{
    public partial class DeviceManager
    {
        /// <summary>
        /// Defines the result status of a discovered modem.
        /// </summary>
        public enum DEVICE_DETECTION_STATUS
        {
            FAIL = 0,
            IMEI_FAIL = 1,
            OK = 2,
            DUPLICATE = 3
        }
    }
}

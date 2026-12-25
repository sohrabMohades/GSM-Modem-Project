using GSM.Core.Source.Common;
using GSM.Core.Source.FileManager;  
using System;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        public ERROR_CODE ErrorCode
        {
            get => this._runtime.State.Error.ErrorCode;
        }
        public string ErrorMessage
        {
            get => this._runtime.State.Error.ErrorMessage;
        }
        public string DllFileName
        {
            get => this._deviceLifecycle._dllFileName;
        }
        public int DeviceCount { get => this._runtime.Properties.USBInterface.DeviceCount; }
        public int DeviceIndex { get => this._runtime.Properties.USBInterface.DeviceIndex; }
        public int DeviceNumber { get => this._runtime.Properties.USBInterface.DeviceNumber; }
        public string IMEI { get => this._runtime.Properties.Hardware.IMEI; }
        public bool GsmPower { get => this._runtime.Properties.Hardware.GsmPower == GSM_POWER_STATUS.ON ? true : false; }
        public bool GsmConnectionTest { get => this._runtime.Properties.Hardware.GsmConnectionTest == GSM_CONNECTION_STATUS.ON ? true : false; }
        public string SoftwareModel { get => this._runtime.Properties.Hardware.SoftwareVersion; }
        public string HardwareModel { get => this._runtime.Properties.Hardware.HardwareModel; }
        public string GSMDateTime { get => this._runtime.Properties.Hardware.GsmDateTime; }
        public CommonDefinitions.SIM_STATUS SimStatus { get => this._runtime.Properties.SIM.SIMStatus; }
        public string SimID { get => this._runtime.Properties.SIM.SIMID; }
        public string NationalMobileID { get => this._runtime.Properties.SIM.NationalMobileID; }
        public string MobileNumber { get => this._runtime.Properties.SIM.MobileNumber; }
        public string SMSCenter { get => this._runtime.Properties.Network.SMSCenter; }
        public string NetworkName { get => this._runtime.Properties.Network.NetworkName; }
        public int Signal { get => this._runtime.Properties.Network.ModemSignal; }
        public int InboxTotalSpace { get => this._runtime.Properties.Inbox.TotalSpace; }
        public int InboxFreeSpace
        {
            get => (this._runtime.Properties.Inbox.TotalSpace > CommonDefinitions.NUMBER_INVALID && this._runtime.Properties.Inbox.SMSNumber > CommonDefinitions.NUMBER_INVALID)
                ? (this._runtime.Properties.Inbox.TotalSpace - this._runtime.Properties.Inbox.SMSNumber) : CommonDefinitions.NUMBER_INVALID;
        }
        public int InboxSMSNumber { get => this._runtime.Properties.Inbox.SMSNumber; }
        public CommonDefinitions.SMS_TYPE SMSType { get => this._configuration.Communication.SmsType; }
        public CommonDefinitions.SMS_CHAR_MODE SMSCharMode { get => this._configuration.Communication.SmsCharMode; }
        public bool SmsSendDeliveryReport
        {
            get => this._configuration.SMS.DeliveryReport;
            set => this._configuration.SMS.DeliveryReport = value;
        }
        public int SmsSendSendInterval
        {
            get => this._configuration.SMS.SendInterval;
            set => this._configuration.SMS.SendInterval = (value >= SMS_SEND_SEND_INTERVAL_MIN && value <= SMS_SEND_SEND_INTERVAL_MAX) ? value : this._configuration.SMS.SendInterval;
        }
        public int SmsSendRetryTimes
        {
            get => this._configuration.SMS.RetryTimes;
            set => this._configuration.SMS.RetryTimes = (value >= SMS_SEND_RETRY_TIMES_MIN && value <= SMS_SEND_RETRY_TIMES_MAX) ? value : this._configuration.SMS.RetryTimes;
        }
        public CommonDefinitions.SMS_VALIDITY SmsSendSmsValidity
        {
            get => this._configuration.SMS.SmsValidity;
            set => this._configuration.SMS.SmsValidity = Enum.IsDefined(typeof(CommonDefinitions.SMS_VALIDITY), value) ? value : this._configuration.SMS.SmsValidity;
        }
        public int ATCommandDelay { get => this._configuration.ATCommandBasic.AtCommandDelay; }
        public bool NewInboxAlarm { get => this._configuration.Inbox.NewInboxAlarm; }
        public int SignalMinValue
        {
            get => this._configuration.Network.SignalMinAcceptableValue;
            set => this._configuration.Network.SignalMinAcceptableValue = (value >= SIGNAL_MIN && value <= SIGNAL_MAX) ? value : this._configuration.Network.SignalMinAcceptableValue;
        }

        public int DeviceIndexMax => Math.Min(DEVICE_INDEX_UNSELECT - 1, Math.Min(DEVICE_INDEX_MAX, DEVICE_NUMBER_MAX));
        public int DeviceIndexMin => DEVICE_INDEX_MIN;

        //constructor
        public Device(FileManager.FileManager fileManager, DEVICE_DLL_MODE DllMode)
        {
            string dllFileName = string.Empty;
            bool result = false;
            this._fileManager = fileManager;
            this._errorTracer = new ErrorTracer();
            this._logger = new Logger();
            this._errorManager = new ErrorManager(this._runtime.State.Error, this._logger, null, this._errorTracer);
            this._lifecycle = new Lifecycle(null, this._fileManager, this._errorManager, this._logger, this._runtime.State.Device, this._deviceLifecycle);
            this._stateManager = new StateManager(this._errorManager, this._runtime.State.Device, this._runtime.Flags, this._runtime.Info, this._configuration.SMS, this._runtime.State.Error);
            this._execution = new Execution(this._errorManager, this._runtime.Execution, this._runtime.State.Device, this._configuration.Execution);
            try
            {
                this._logger.FuncStart("Constructor", FUNC_TYPE.UNCLASSIFIED);
                this._errorManager.ErrorReset();
                //FileManager
                try
                {
                    if (fileManager == null || !fileManager.IsReady) throw new ArgumentException("Invalid File Manager instance.", nameof(fileManager));
                    if (!Enum.IsDefined(typeof(DEVICE_DLL_MODE), DllMode)) throw new ArgumentException("Invalid DLL mode.", nameof(DllMode));
                    if (DllMode == DEVICE_DLL_MODE.MAIN) { if (!fileManager.MainFileGet(out this._deviceLifecycle._dllFileName)) throw new ArgumentException("Main DLL file not found."); }
                    else { if (!fileManager.CreateNewFile(out this._deviceLifecycle._dllFileName)) throw new ArgumentException("Failed to create new DLL file."); }
                    result = true;
                }
                catch (Exception ex) { result = false; this._errorManager.ErrorSet(ERROR_CODE.FILE_MANAGER, $"Device Constructor Error : {ex.Message}", ex); }
                //Load DLL
                if (result)
                    try
                    {
                        this._dllWrapper = new DllWrapper.ManshoorGsmDllWrapper(this._deviceLifecycle._dllFileName);
                        // Initialize Lifecycle with DLL Wrapper
                        this._lifecycle = new Lifecycle(this._dllWrapper, this._fileManager, this._errorManager, this._logger, this._runtime.State.Device, this._deviceLifecycle);
                        result = this._lifecycle.DllLoadCheck();
                    }
                    catch (Exception ex) { result = false; this._errorManager.ErrorSet(ERROR_CODE.DLL_WRAPPER, $"Device Constructor Error : {ex.Message}", ex); }
                // Initialize Components with DLL Wrapper
                if (result)
                {
                    this._errorManager = new ErrorManager(this._runtime.State.Error, this._logger, this._dllWrapper, this._errorTracer);
                    this._lifecycle = new Lifecycle(this._dllWrapper, this._fileManager, this._errorManager, this._logger, this._runtime.State.Device, this._deviceLifecycle);
                    this._stateManager = new StateManager(this._errorManager, this._runtime.State.Device, this._runtime.Flags, this._runtime.Info, this._configuration.SMS, this._runtime.State.Error);
                    this._execution = new Execution(this._errorManager, this._runtime.Execution, this._runtime.State.Device, this._configuration.Execution);
                    this._buffer = new Buffer(this._logger, this._errorManager, this._dllWrapper, this._configuration.Buffer);
                    this._usbInterface = new USBInterface(this._logger, this._errorManager, this._dllWrapper, this._stateManager, this._runtime.Properties.USBInterface, this._configuration);
                    this._properties = new Properties(this._logger, this._errorManager, this._dllWrapper, this._runtime.Properties, this._configuration);
                    this._maintenance = new Maintenance(this._logger, this._errorManager, this._stateManager, this._usbInterface, this._properties, this._runtime.Properties);
                    this._communicationConfiguration = new CommunicationConfiguration(this._logger, this._dllWrapper, this._errorManager, this._configuration.Communication);
                    this._smsSend = new SMSSend(this._logger, this._stateManager, this._dllWrapper, this._errorManager, this._communicationConfiguration, this._configuration.SMS, this._runtime.Properties.Network);
                    this._aTCommandBasic = new ATCommandBasic(this._logger, this._dllWrapper, this._errorManager, this._runtime.State.ATCommand, this._configuration.ATCommandBasic);
                }
            }
            finally
            {
                this._stateManager.ConstructorStatusUpdate(result);
                this._logger.FuncEnd(Helper.FuncResult(result));
                if (!result)
                {
                    this._lifecycle.Dispose();
                    if (fileManager != null) fileManager.DeleteFile(this._deviceLifecycle._dllFileName);
                }
            }
        }

        //Dispose
        public void Dispose() 
        {
            this._lifecycle.Dispose(); 
        }
    }
}

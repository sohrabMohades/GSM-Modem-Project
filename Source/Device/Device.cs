using GSM.Core.Source.Common;
using GSM.Core.Source.FileManager;  
using System;

namespace GSM.Core.Source.Device
{
    internal partial class Device : IDisposable
    {
        internal ERROR_CODE ErrorCode => this._runtime.State.Error.ErrorCode;
        internal string ErrorMessage => this._runtime.State.Error.ErrorMessage;
        internal STATUS Status => this._runtime.State.Device.Status;
        internal bool SmsSendIsAllowed => this._runtime.State.Device.Busy == 0 && (this._stateManager.StatusCheck(nameof(Device.SmsSend), false) || this._stateManager.StatusCheck(nameof(Device.SmsSendRetry), false));
        internal bool DeviceIsOperational => this._runtime.State.Device.Busy == 0 && (this._runtime.State.Device.Status == STATUS.READY || this._runtime.State.Device.Status == STATUS.SMS_BLOCKED);

        internal int DeviceCount => this._runtime.Properties.USBInterface.DeviceCount;
        internal int DeviceIndex => this._runtime.Properties.USBInterface.DeviceIndex;
        internal int DeviceNumber => this._runtime.Properties.USBInterface.DeviceNumber;
        
        internal RuntimeProperties PropertiesGet()
        {
            RuntimeProperties properties = new RuntimeProperties();

            // USB Interface
            properties.USBInterface.DeviceCount = this._runtime.Properties.USBInterface.DeviceCount;
            properties.USBInterface.DeviceIndex = this._runtime.Properties.USBInterface.DeviceIndex;
            properties.USBInterface.DeviceNumber = this._runtime.Properties.USBInterface.DeviceNumber;

            // Hardware
            properties.Hardware.IMEI = this._runtime.Properties.Hardware.IMEI;
            properties.Hardware.SoftwareVersion = this._runtime.Properties.Hardware.SoftwareVersion;
            properties.Hardware.HardwareModel = this._runtime.Properties.Hardware.HardwareModel;
            properties.Hardware.GsmPower = this._runtime.Properties.Hardware.GsmPower;
            properties.Hardware.GsmConnectionTest = this._runtime.Properties.Hardware.GsmConnectionTest;
            properties.Hardware.GsmDateTime = this._runtime.Properties.Hardware.GsmDateTime;

            // SIM
            properties.SIM.SIMStatus = this._runtime.Properties.SIM.SIMStatus;
            properties.SIM.SIMID = this._runtime.Properties.SIM.SIMID;
            properties.SIM.NationalMobileID = this._runtime.Properties.SIM.NationalMobileID;
            properties.SIM.MobileNumber = this._runtime.Properties.SIM.MobileNumber;
            properties.SIM.RemainBalance = this._runtime.Properties.SIM.RemainBalance;

            // Network
            properties.Network.ModemSignal = this._runtime.Properties.Network.ModemSignal;
            properties.Network.NetworkName = this._runtime.Properties.Network.NetworkName;
            properties.Network.SMSCenter = this._runtime.Properties.Network.SMSCenter;

            // Inbox
            properties.Inbox.TotalSpace = this._runtime.Properties.Inbox.TotalSpace;
            properties.Inbox.SMSNumber = this._runtime.Properties.Inbox.SMSNumber;

            return properties;
        }
        internal RuntimeFlags FlagsGet()
        {
            RuntimeFlags flags = new RuntimeFlags();

            //Execution
            flags.Execution.TimeoutConsecutive = this._runtime.Flags.Execution.TimeoutConsecutive;

            //GSM
            flags.GSM.ModemReady = this._runtime.Flags.GSM.ModemReady;
            flags.GSM.ModemStartup = this._runtime.Flags.GSM.ModemStartup;

            //Inbox
            flags.Inbox.NewInboxNotification = this._runtime.Flags.Inbox.NewInboxNotification;

            //Refresh
            flags.Refresh.RefreshFailConsecutive = this._runtime.Flags.Refresh.RefreshFailConsecutive;
            flags.Refresh.Status = this._runtime.Flags.Refresh.Status;

            //SIM
            flags.SIM.LowCredit = this._runtime.Flags.SIM.LowCredit;
            flags.SIM.NeedSimChange = this._runtime.Flags.SIM.NeedSimChange;

            //SMS
            flags.Sms.SmsSendFailConsecutive = this._runtime.Flags.Sms.SmsSendFailConsecutive;
            flags.Sms.SmsSendSuccessToday = this._runtime.Flags.Sms.SmsSendSuccessToday;

            //USB Interface
            flags.USBInterface.DeviceSelectFailConsecutive = this._runtime.Flags.USBInterface.DeviceSelectFailConsecutive;

            return flags;
        }
        internal RuntimeInfo InfoGet()
        {
            RuntimeInfo info = new RuntimeInfo();

            //Counters
            info.Counters.RefreshFailTotal = this._runtime.Info.Counters.RefreshFailTotal;
            info.Counters.SmsSendFailTotal = this._runtime.Info.Counters.SmsSendFailTotal;
            info.Counters.TimeoutTotal = this._runtime.Info.Counters.TimeoutTotal;

            //Timestamps
            info.Timestamps.CreateDateTime = this._runtime.Info.Timestamps.CreateDateTime;
            info.Timestamps.LastInboxReadTime = this._runtime.Info.Timestamps.LastInboxReadTime;
            info.Timestamps.LastRecoveryTime = this._runtime.Info.Timestamps.LastRecoveryTime;
            info.Timestamps.LastRefreshTime = this._runtime.Info.Timestamps.LastRefreshTime;
            info.Timestamps.LastSmsSendTime = this._runtime.Info.Timestamps.LastSmsSendTime;

            return info;
        }


        internal bool SmsSendDeliveryReport
        {
            get => this._configuration.SMS.DeliveryReport;
            set => this._configuration.SMS.DeliveryReport = value;
        }
        internal int SmsSendSendInterval
        {
            get => this._configuration.SMS.SendInterval;
            set => this._configuration.SMS.SendInterval = (value >= SMS_SEND_SEND_INTERVAL_MIN && value <= SMS_SEND_SEND_INTERVAL_MAX) ? value : this._configuration.SMS.SendInterval;
        }
        internal int SmsSendRetryTimes
        {
            get => this._configuration.SMS.RetryTimes;
            set => this._configuration.SMS.RetryTimes = (value >= SMS_SEND_RETRY_TIMES_MIN && value <= SMS_SEND_RETRY_TIMES_MAX) ? value : this._configuration.SMS.RetryTimes;
        }
        internal CommonDefinitions.SMS_VALIDITY SmsSendSmsValidity
        {
            get => this._configuration.SMS.SmsValidity;
            set => this._configuration.SMS.SmsValidity = Enum.IsDefined(typeof(CommonDefinitions.SMS_VALIDITY), value) ? value : this._configuration.SMS.SmsValidity;
        }
        internal int SignalMinValue
        {
            get => this._configuration.Network.SignalMinAcceptableValue;
            set => this._configuration.Network.SignalMinAcceptableValue = (value >= SIGNAL_MIN && value <= SIGNAL_MAX) ? value : this._configuration.Network.SignalMinAcceptableValue;
        }
        internal int DeviceIndexMax => Math.Min(DEVICE_INDEX_UNSELECT - 1, Math.Min(DEVICE_INDEX_MAX, DEVICE_NUMBER_MAX));
        internal int DeviceIndexMin => DEVICE_INDEX_MIN;

        //constructor
        internal Device(FileManager.FileManager fileManager, DEVICE_DLL_MODE DllMode)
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

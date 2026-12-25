using GSM.Core.Source.Common;
using System;
using System.Diagnostics;

namespace GSM.Core.Source.Device
{
    public partial class Device : IDisposable
    {
        /*
        ================================================================================
        DEVICE DATA STRUCTURE
        ================================================================================

        Device
        │
        ├── Runtime
        │   │
        │   │   Runtime contains the current operational data of the Device.
        │   │
        │   │   Rules:
        │   │   1. Runtime data belongs to the Device and is managed by the Device.
        │   │   2. DeviceManager may provide initial values or update values through
        │   │      Device methods, but Runtime remains owned by the Device.
        │   │   3. Runtime contains data that can change during the Device lifecycle.
        │   │   4. Do not store fixed configuration values inside Runtime.
        │   │
        │   ├── State
        │   │   │
        │   │   │   State contains the evaluated current condition of the Device.
        │   │   │   These values represent the result of operational decisions.
        │   │   │
        │   │   ├── Device
        │   │   │   Device-level operational state.
        │   │   │   Examples: Busy, Status.
        │   │   │
        │   │   ├── GSM
        │   │   │   Evaluated GSM modem state.
        │   │   │
        │   │   ├── Error
        │   │   │   Current error state of the Device.
        │   │   │   Examples: ErrorCode, ErrorMessage.
        │   │   │
        │   │   ├── Recovery
        │   │   │   Current recovery state, when applicable.
        │   │   │
        │   │   ├── SIM
        │   │   │   Evaluated SIM card state.
        │   │   │
        │   │   └── Operator
        │   │       Evaluated mobile network operator state.
        │   │
        │   │
        │   ├── Flags
        │   │   │
        │   │   │   Flags contain operational indicators, evaluated values,
        │   │   │   counters, or metrics used directly by Device decision logic.
        │   │   │
        │   │   │   Rules:
        │   │   │   1. A Flag is an input to operational decisions; it is not
        │   │   │      necessarily a final Device state.
        │   │   │   2. Flags are not limited to Boolean values.
        │   │   │   3. Do not duplicate a Property here only because it is used
        │   │   │      by a decision function.
        │   │   │   4. Store derived indicators here when they represent an
        │   │   │      operational condition or decision input.
        │   │   │
        │   │   ├── GSM
        │   │   │   Modem indicators detected from modem responses or Buffer data.
        │   │   │   Examples: ModemStartup, ModemReady, ModemATE.
        │   │   │
        │   │   ├── Refresh
        │   │   │   Indicators and counters related to Refresh operations.
        │   │   │   Example: RefreshFailConsecutive.
        │   │   │
        │   │   ├── SIM
        │   │   │   SIM-related operational indicators.
        │   │   │   Example: LowCredit.
        │   │   │
        │   │   ├── Operator
        │   │   │   Operator-related operational indicators, when required.
        │   │   │
        │   │   └── General
        │   │       General operational indicators not belonging to another group.
        │   │       Examples: SmsSendFailConsecutive, TimeoutConsecutive.
        │   │
        │   │
        │   ├── Info
        │   │   │
        │   │   │   Info contains historical and statistical information.
        │   │   │   These values describe what happened during the Device lifecycle.
        │   │   │
        │   │   ├── Counters
        │   │   │   Total or historical operation counters.
        │   │   │   Examples: RefreshFailTotal, SmsSendFailTotal,
        │   │   │   SmsSendSuccessTotal, TimeoutTotal.
        │   │   │
        │   │   └── Timestamps
        │   │       Dates and times of important Device events.
        │   │       Examples: CreateDateTime, LastRefreshTime,
        │   │       LastSmsSendTime, LastInboxReadTime, LastRecoveryTime.
        │   │
        │   │
        │   ├── Execution
        │   │   │
        │   │   │   Execution contains information about operation execution
        │   │   │   and its lifecycle.
        │   │   │
        │   │   ├── CurrentOperation
        │   │   │   Information about the operation currently being executed.
        │   │   │
        │   │   ├── LastOperation
        │   │   │   Information about the most recently completed operation.
        │   │   │   Examples: LastOperation, LastOperationResult,
        │   │   │   LastOperationTime.
        │   │   │
        │   │   └── Timeout
        │   │       Timeout-related execution data.
        │   │       Example: TimeOutCounter.
        │   │
        │   │
        │   ├── Properties
        │   │   │
        │   │   │   Properties contain factual data and values obtained from
        │   │   │   the modem, SIM card, network, or hardware.
        │   │   │
        │   │   │   Rules:
        │   │   │   1. A Property represents actual data, not an evaluated decision.
        │   │   │   2. Properties may change during operation and still remain
        │   │   │      Properties.
        │   │   │   3. Properties may be used directly by decision functions.
        │   │   │   4. Do not move a Property into Flags only because it is used
        │   │   │      by operational logic.
        │   │   │   5. Keep the original data here; store derived indicators
        │   │   │      in Flags when necessary.
        │   │   │
        │   │   ├── USBInterface
        │   │   │   USB-related identity and connection data.
        │   │   │
        │   │   ├── Hardware
        │   │   │   Modem hardware information.
        │   │   │   Examples: IMEI, HardwareModel, GsmDateTime.
        │   │   │
        │   │   ├── SIM
        │   │   │   SIM card information and properties.
        │   │   │   Examples: MobileNumber, RemainBalance.
        │   │   │
        │   │   ├── Network
        │   │   │   Mobile network information.
        │   │   │   Examples: ModemSignal, NetworkName, SMSCenter.
        │   │   │
        │   │   └── Inbox
        │   │       Inbox-related data obtained from the modem.
        │   │
        │   │
        │   └── Buffer
        │       │
        │       │   Buffer contains the runtime data collected from the modem
        │       │   and the results of Buffer processing.
        │       │
        │       ├── RawData
        │       │   Original Buffer data collected from the modem.
        │       │   Keep the source data available for further analysis.
        │       │
        │       ├── AnalyzedData
        │       │   Data produced by analyzing the raw Buffer data.
        │       │
        │       └── Status
        │           Current Buffer processing status or related runtime information.
        │
        │
        └── Configuration
            │
            │   Configuration contains fixed or configurable Device settings.
            │   These values control how the Device performs its operations.
            │
            │   Rules:
            │   1. Configuration is separate from Runtime.
            │   2. Configuration belongs to the Device.
            │   3. DeviceManager may provide or change configuration values.
            │   4. Do not store temporary operational results or historical data here.
            │   5. Keep configuration values grouped by their functional purpose.
            │
            ├── General
            │   General Device configuration.
            │
            ├── Hardware
            │   Hardware-related configuration, when required.
            │
            ├── Network
            │   Network-related settings.
            │   Example: SignalMinAcceptableValue.
            │
            ├── Buffer
            │   Buffer processing settings.
            │   Example: BufferCheck.
            │
            ├── Execution
            │   Operation execution settings.
            │   Examples: TimeoutMaxMs, TimeoutCheck,
            │   EnableDoubleReadValidation, PowerONDoubleCheck.
            │
            ├── Automation
            │   Automatic operation settings.
            │   Examples: AutoRefreshEnabled, AutoSmsSendEnabled,
            │   AutoInboxEnabled.
            │
            ├── Communication
            │   Modem communication settings.
            │   Examples: AtCommandDelay, SmsType, SmsCharMode.
            │
            ├── SMS
            │   SMS sending settings.
            │   Examples: DeliveryReport, SendInterval, RetryTimes,
            │   SmsValidity, SmsReference, CountryCode.
            │
            ├── Inbox
            │   Inbox-related settings.
            │   Example: NewInboxAlarm.
            │
            └── SIM
                SIM-related configuration.
                Example: MinAcceptableBalance.


        ================================================================================
        DATA OWNERSHIP AND UPDATE RULES
        ================================================================================

        1. Runtime Ownership
           Runtime is created and owned by Device.
           Device controls the lifetime of Runtime.
           Components may update only the Runtime groups explicitly
           provided to them through their constructors.
           Components must not access the entire Device to update Runtime.

        2. Properties vs. Flags
           Properties store factual data obtained from the modem or hardware.
           Flags store operational indicators and derived values used by decisions.
           Do not duplicate the same information in both groups without a clear reason.

        3. Flags vs. State
           Flags provide inputs to decision logic.
           State represents the evaluated result of that logic.

        4. Info vs. Flags
           Info stores historical and total statistics.
           Flags stores operational indicators and counters used by current decisions.
           For example:
           - RefreshFailTotal belongs to Info.
           - RefreshFailConsecutive belongs to Flags.

        5. Runtime vs. Configuration
           Runtime stores changing operational data.
           Configuration stores settings that control Device behavior.

        6. Workflow and Runtime Updates
           A Workflow should update the relevant Runtime data after obtaining a result.
           Decision functions such as StatusUpdate should read the required data
           from Runtime instead of depending on unnecessary direct return values
           from other Workflows.

        7. Data Validity
           Before using a Property in a decision, consider whether its value is
           valid and sufficiently recent.
           Do not treat an old value as a current result without validation.

        8. Buffer Processing
           Raw Buffer data and analyzed Buffer data belong to Runtime.Buffer.
           Indicators extracted from Buffer data belong to Runtime.Flags.
           Evaluated modem conditions belong to Runtime.State.

        9. Naming and Grouping
           Group data by its actual responsibility.
           Do not create additional classes or groups without a clear need.
           A logical group does not always require a separate class.

        10. Physical Structure
            Runtime and Configuration definitions must remain in this file.
            Their logical groups should be reflected in the code structure.


        ================================================================================
        */


        //================================================================================
        //DEVICE RUNTIME AND CONFIGURATION
        //================================================================================
        //DeviceRuntime:
        //    Stores the current operational data of the Device.
        //    Runtime data belongs to Device and is managed by Device.
        //DeviceConfiguration:
        //    Stores fixed and configurable values that control Device behavior.
        //    Configuration belongs to Device but can be provided or updated by
        //    DeviceManager through Device methods.
        //General rules:
        //    1. Runtime and Configuration must remain in this file.
        //    2. Runtime stores operational data, not configuration values.
        //    3. Configuration stores settings, not temporary operation results.
        //    4. Each group contains only data related to its responsibility.
        //    5. A logical group does not always require additional nested classes.
        //================================================================================

        //================================================================================
        //DEVICE RUNTIME
        //================================================================================
        internal sealed class DeviceRuntime
        {
            // Evaluated current conditions of the Device.
            public readonly RuntimeState State = new RuntimeState();
            // Operational indicators and derived values used by decision logic.
            public readonly RuntimeFlags Flags = new RuntimeFlags();
            // Historical information, statistics and total counters.
            public readonly RuntimeInfo Info = new RuntimeInfo();
            // Current and previous operation execution information.
            public readonly RuntimeExecution Execution = new RuntimeExecution();
            // Factual data obtained from the modem, SIM, network or hardware.
            public readonly RuntimeProperties Properties = new RuntimeProperties();
            // Raw Buffer data and the results of Buffer processing.
            public readonly RuntimeBuffer Buffer = new RuntimeBuffer();
        }

        // ============================================================================
        // RUNTIME.STATE
        // Contains evaluated current conditions, not raw modem data.
        // ============================================================================
        internal sealed class RuntimeState
        {
            // General Device operating condition.
            public readonly RuntimeStateDevice Device = new RuntimeStateDevice();
            // Evaluated GSM modem condition.
            public readonly RuntimeStateGSM GSM = new RuntimeStateGSM();
            // Current error state.
            public readonly RuntimeStateError Error = new RuntimeStateError();
            // Current Device recovery condition.
            public readonly RuntimeStateRecovery Recovery = new RuntimeStateRecovery();
            // Evaluated SIM card condition.
            public readonly RuntimeStateSIM SIM = new RuntimeStateSIM();
            // Evaluated mobile Network condition.
            public readonly RuntimeStateNetwork Network = new RuntimeStateNetwork();
            // Evaluated AT Command result.
            public readonly RuntimeATCommand ATCommand = new RuntimeATCommand();
        }
        internal sealed class RuntimeStateDevice
        {
            public STATUS Status = STATUS.INVALID;
            public int Busy = 0;
            public USB_SELECTION_STATE USBSelection = USB_SELECTION_STATE.UNKNOWN;
        }
        internal sealed class RuntimeStateGSM
        {
        }
        internal sealed class RuntimeStateError
        {
            public ERROR_CODE ErrorCode = ERROR_CODE.NO_ERROR;
            public string ErrorMessage = string.Empty;
        }
        internal sealed class RuntimeStateRecovery
        {
            // Current recovery state and result.
        }
        internal sealed class RuntimeStateSIM
        {
            // Final evaluated state of the SIM card.
        }
        internal sealed class RuntimeStateNetwork
        {
            // Final evaluated state of the mobile Network.
        }
        internal sealed class RuntimeATCommand
        {
            public string Result = CommonDefinitions.STRING_INVALID;
            public int ResultLen = CommonDefinitions.NUMBER_INVALID;
        }

        // ============================================================================
        // RUNTIME.FLAGS
        // Contains operational indicators and derived values used by decisions.
        //
        // Rules:
        // 1. Flags are inputs to decision logic, not necessarily final states.
        // 2. Flags are not limited to Boolean values.
        // 3. Do not duplicate Properties here only because they are used in decisions.
        // 4. Store derived operational indicators here when needed.
        // ============================================================================
        internal sealed class RuntimeFlags
        {
            // Modem indicators detected from modem responses or Buffer data.
            public readonly RuntimeFlagsGSM GSM = new RuntimeFlagsGSM();
            // Refresh-related indicators and consecutive counters.
            public readonly RuntimeFlagsRefresh Refresh = new RuntimeFlagsRefresh();
            public readonly RuntimeFlagsUSBInterface USBInterface = new RuntimeFlagsUSBInterface();
            public readonly RuntimeFlagsSms Sms = new RuntimeFlagsSms();
            // SIM-related operational indicators.
            public readonly RuntimeFlagsSIM SIM = new RuntimeFlagsSIM();
            // General operational indicators and counters.
            public readonly RuntimeFlagsInbox Inbox = new RuntimeFlagsInbox();
            public readonly RuntimeFlagsExecution Execution = new RuntimeFlagsExecution();
        }
        internal sealed class RuntimeFlagsGSM
        {
            // Modem indicators detected from modem responses or Buffer data.
            public bool ModemStartup = false;
            public bool ModemReady = false;
        }
        internal sealed class RuntimeFlagsRefresh
        {
            public REFRESH_STATUS Status = REFRESH_STATUS.UNKNOWN; 
            public int RefreshFailConsecutive = 0;
        }
        internal sealed class RuntimeFlagsUSBInterface
        {
            public int DeviceSelectFailConsecutive = 0;
        }
        internal sealed class RuntimeFlagsSms
        {
            public int SmsSendFailConsecutive = 0;
            public int SmsSendSuccessToday = 0;
        }
        internal sealed class RuntimeFlagsSIM
        {
            public bool NeedSimChange = false;
            public bool LowCredit = false;
        }
        internal sealed class RuntimeFlagsInbox
        {
            public bool NewInboxNotification = false;
        }
        internal sealed class RuntimeFlagsExecution
        {
            public int TimeoutConsecutive = 0;
        }

        // ============================================================================
        // RUNTIME.INFO
        // Contains historical and statistical information.
        // These values describe past events and accumulated results.
        // ============================================================================
        internal sealed class RuntimeInfo
        {
            // Total and historical operation counters.
            public readonly RuntimeInfoCounters Counters = new RuntimeInfoCounters();
            // Timestamps of important Device events.
            public readonly RuntimeInfoTimestamps Timestamps = new RuntimeInfoTimestamps();
        }
        internal sealed class RuntimeInfoCounters
        {
            public int RefreshFailTotal = 0;
            public int SmsSendFailTotal = 0;
            public int TimeoutTotal = 0;
        }
        internal sealed class RuntimeInfoTimestamps
        {
            public DateTime LastRefreshTime = DateTime.MinValue;
            public DateTime LastSmsSendTime = DateTime.MinValue;
            public DateTime LastInboxReadTime = DateTime.MinValue;
            public DateTime CreateDateTime = DateTime.MinValue;
            public DateTime LastRecoveryTime = DateTime.MinValue;
        }

        // ============================================================================
        // RUNTIME.EXECUTION
        // Contains information about operation execution and its lifecycle.
        // ============================================================================
        internal sealed class RuntimeExecution
        {
            // Information about the operation currently being executed.
            public readonly RuntimeExecutionOperation CurrentOperation = new RuntimeExecutionOperation();
            // Information about the most recently completed operation.
            public readonly RuntimeExecutionOperation LastOperation = new RuntimeExecutionOperation();
            // Timeout-related execution data.
            public readonly RuntimeExecutionTimeout Timeout = new RuntimeExecutionTimeout();
        }
        internal sealed class RuntimeExecutionOperation
        {
            public DEVICE_OPERATION Operation = DEVICE_OPERATION.UNKNOWN;
            public FUNC_RESULT OperationResult = FUNC_RESULT.UNKNOWN;
            public DateTime OperationTime = DateTime.MinValue;
        }
        internal sealed class RuntimeExecutionTimeout
        {
            public Stopwatch TimeoutTimer = new Stopwatch();
        }

        // ============================================================================
        // RUNTIME.PROPERTIES
        // Contains factual data obtained from the modem, SIM, network or hardware.
        //
        // Rules:
        // 1. Properties represent actual data, not evaluated decisions.
        // 2. Properties may change during operation and remain Properties.
        // 3. Decision functions may read Properties directly.
        // 4. Derived operational indicators belong in Flags, not duplicated here.
        // 5. Consider data validity and freshness before using a Property.
        // ============================================================================
        internal sealed class RuntimeProperties
        {
            // USB identity and connection-related data.
            public readonly RuntimePropertiesUSBInterface USBInterface = new RuntimePropertiesUSBInterface();
            // Physical modem and hardware information.
            public readonly RuntimePropertiesHardware Hardware = new RuntimePropertiesHardware();
            // SIM card information.
            public readonly RuntimePropertiesSIM SIM = new RuntimePropertiesSIM();
            // Mobile network information.
            public readonly RuntimePropertiesNetwork Network = new RuntimePropertiesNetwork();
            // Inbox-related data obtained from the modem.
            public readonly RuntimePropertiesInbox Inbox = new RuntimePropertiesInbox();
        }
        internal sealed class RuntimePropertiesUSBInterface
        {
            public int DeviceCount = CommonDefinitions.NUMBER_INVALID;
            public int DeviceIndex = CommonDefinitions.NUMBER_INVALID;
            public int DeviceNumber = CommonDefinitions.NUMBER_INVALID;
        }
        internal sealed class RuntimePropertiesHardware
        {
            public string IMEI = CommonDefinitions.STRING_INVALID;
            public string SoftwareVersion = CommonDefinitions.STRING_INVALID;
            public string HardwareModel = CommonDefinitions.STRING_INVALID;
            public GSM_POWER_STATUS GsmPower = GSM_POWER_STATUS.UNKNOWN;
            public GSM_CONNECTION_STATUS GsmConnectionTest = GSM_CONNECTION_STATUS.UNKNOWN;
            public string GsmDateTime = CommonDefinitions.STRING_INVALID;
        }
        internal sealed class RuntimePropertiesSIM
        {
            public CommonDefinitions.SIM_STATUS SIMStatus = CommonDefinitions.SIM_STATUS.UNKNOWN;
            public string SIMID = CommonDefinitions.STRING_INVALID;
            public string NationalMobileID = CommonDefinitions.STRING_INVALID;
            public string MobileNumber = CommonDefinitions.STRING_INVALID;
            public decimal RemainBalance = CommonDefinitions.NUMBER_INVALID;
        }
        internal sealed class RuntimePropertiesNetwork
        {
            public int ModemSignal = CommonDefinitions.NUMBER_INVALID;
            public string NetworkName = CommonDefinitions.STRING_INVALID;
            public string SMSCenter = CommonDefinitions.STRING_INVALID;
        }
        internal sealed class RuntimePropertiesInbox
        {
            public int TotalSpace = CommonDefinitions.NUMBER_INVALID;
            public int SMSNumber = CommonDefinitions.NUMBER_INVALID;
        }

        // ============================================================================
        // RUNTIME.BUFFER
        // Contains Buffer data and its processing information.
        //
        // Rules:
        // 1. Keep original modem Buffer data in RawData.
        // 2. Keep analysis results in AnalyzedData.
        // 3. Do not store derived modem indicators here; they belong in Flags.
        // 4. Keep Buffer processing status separate from GSM State.
        // ============================================================================
        internal sealed class RuntimeBuffer
        {
            // Original data collected from the modem Buffer.
            public readonly RuntimeBufferRawData RawData = new RuntimeBufferRawData();
            // Results produced by analyzing raw Buffer data.
            public readonly RuntimeBufferAnalyzedData AnalyzedData = new RuntimeBufferAnalyzedData();
            // Current Buffer processing status and related runtime information.
            public readonly RuntimeBufferStatus Status = new RuntimeBufferStatus();
        }
        internal sealed class RuntimeBufferRawData
        {
            // Original raw modem Buffer messages.
        }
        internal sealed class RuntimeBufferAnalyzedData
        {
            // Analyzed Buffer messages and processing results.
        }
        internal sealed class RuntimeBufferStatus
        {
            // Buffer update and processing status.
        }

        // ============================================================================
        // DEVICE CONFIGURATION
        // Contains fixed and configurable values that control Device behavior.
        //
        // Rules:
        // 1. Configuration is separate from Runtime.
        // 2. Configuration belongs to Device.
        // 3. DeviceManager may provide or update values through Device methods.
        // 4. Do not store temporary operation results or historical data here.
        // ============================================================================
        internal sealed class DeviceConfiguration
        {
            // General Device settings.
            public readonly ConfigurationGeneral General = new ConfigurationGeneral();
            // Hardware-related settings.
            public readonly ConfigurationHardware Hardware = new ConfigurationHardware();
            // Mobile network settings.
            public readonly ConfigurationNetwork Network = new ConfigurationNetwork();
            // Buffer processing settings.
            public readonly ConfigurationBuffer Buffer = new ConfigurationBuffer();
            // Operation execution settings.
            public readonly ConfigurationExecution Execution = new ConfigurationExecution();
            // Automatic operation settings.
            public readonly ConfigurationAutomation Automation = new ConfigurationAutomation();
            // Modem communication settings.
            public readonly ConfigurationCommunication Communication = new ConfigurationCommunication();
            // Basic AT Command settings.
            public readonly ConfigurationATCommandBasic ATCommandBasic = new ConfigurationATCommandBasic();
            // SMS sending settings.
            public readonly ConfigurationSMS SMS = new ConfigurationSMS();
            // Inbox-related settings.
            public readonly ConfigurationInbox Inbox = new ConfigurationInbox();
            // SIM-related settings.
            public readonly ConfigurationSIM SIM = new ConfigurationSIM();
        }
        internal sealed class ConfigurationGeneral
        {
            // General Device configuration values.
        }
        internal sealed class ConfigurationHardware
        {
            // Hardware-related configuration values.
        }
        internal sealed class ConfigurationNetwork
        {
            public int SignalMinAcceptableValue = 10;
        }
        internal sealed class ConfigurationBuffer
        {
            public bool BufferCheck = true;
            public int TimeoutMaxMsBuffer = (int)BUFFER_TIME_OUT_MS.TIMEOUT_MAX_MS;
            public bool BufferAutoUpdate = true;
        }
        internal sealed class ConfigurationExecution
        {
            public bool EnableDoubleReadValidation = false;
            public bool TimeoutCheck = true;
            public int TimeoutMaxMs = (int)BUFFER_TIME_OUT_MS.TIMEOUT_MAX_MS;
            public bool PowerONDoubleCheck = true;
        }
        internal sealed class ConfigurationAutomation
        {
            public bool AutoRefreshEnabled = true;
            public bool AutoSmsSendEnabled = true;
            public bool AutoInboxEnabled = true;
        }
        internal sealed class ConfigurationCommunication
        {
            public CommonDefinitions.SMS_TYPE SmsType = CommonDefinitions.SMS_TYPE.UNKHOWN;
            public CommonDefinitions.SMS_CHAR_MODE SmsCharMode = CommonDefinitions.SMS_CHAR_MODE.UNKHOWN;
        }
        internal sealed class ConfigurationATCommandBasic
        {
            public int AtCommandDelay = AT_COMMAND_DELAY_INVALID;
        }
        internal sealed class ConfigurationSMS
        {
            public bool DeliveryReport = SMS_SEND_DELIVERY_REPORT_DEFAULT;
            public int SendInterval = SMS_SEND_SEND_INTERVAL_DEFAULT;
            public int RetryTimes = SMS_SEND_RETRY_TIMES_DEFAULT;
            public CommonDefinitions.SMS_VALIDITY SmsValidity = SMS_SEND_VALIDITY_DEFAULT;
            public int SmsReference = SMS_SEND_REFERENCE_DEFAULT;
            public string CountryCode = SMS_SEND_COUNTRY_CODE_DEFAULT;
            public int SmsSendFailConsecutiveMax = SMS_SEND_FAIL_CONSECUTIVE_MAX;
        }
        internal sealed class ConfigurationInbox
        {
            public bool NewInboxAlarm = false;
        }
        internal sealed class ConfigurationSIM
        {
            // SIM-related configuration values.
            // Example: MinAcceptableBalance.
        }

        // ============================================================================
        // Manages Device initialization, DLL loading, and disposal lifecycle.
        // ============================================================================
        internal sealed class DeviceLifecycle
        {
            public string _dllFileName;
            public bool _disposed;
        }

        // ============================================================================
        // DEVICE DATA INSTANCES
        // One Runtime and one Configuration instance belong to each Device.
        // ============================================================================
        internal readonly DeviceRuntime _runtime = new DeviceRuntime();
        internal readonly DeviceConfiguration _configuration = new DeviceConfiguration();
        internal readonly DeviceLifecycle _deviceLifecycle = new DeviceLifecycle();

        internal readonly DllWrapper.ManshoorGsmDllWrapper _dllWrapper;
        internal readonly FileManager.FileManager _fileManager;

        internal readonly Lifecycle _lifecycle;
        internal readonly Logger _logger;
        internal readonly ErrorTracer _errorTracer;
        internal readonly Buffer _buffer;
        internal readonly ErrorManager _errorManager;
        internal readonly USBInterface _usbInterface;
        internal readonly Properties _properties;
        internal readonly Execution _execution;
        internal readonly StateManager _stateManager;
        internal readonly Maintenance _maintenance;
        internal readonly SMSSend _smsSend;
        internal readonly ATCommandBasic _aTCommandBasic;
        internal readonly CommunicationConfiguration _communicationConfiguration;







        //Need reflector
        private delegate void DeviceOperationCompletedEventHandler(Device sender, DEVICE_OPERATION operation, FUNC_RESULT result);
        private event DeviceOperationCompletedEventHandler DeviceOperationCompleted;
        private void OnOperationCompleted(DEVICE_OPERATION operation, FUNC_RESULT result)
        {
            this.DeviceOperationCompleted?.Invoke(this, operation, result);
        }
        //End : Event definition

        //End : Variable
    }
}

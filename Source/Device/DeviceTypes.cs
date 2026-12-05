using GSM.Core.Source.Common;
using System;
using System.Collections.Generic;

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
        │   │   │
        │   │   ├── Network
        │   │   │   Mobile network information.
        │   │   │   Example: Signal.
        │   │   │
        │   │   ├── Operator
        │   │   │   Operator-related data obtained from the modem or network.
        │   │   │   Examples: NetworkName, MobileNumber, SimBalance.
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
           Runtime is owned and maintained by Device.
           Other components must use Device methods to update its data.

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
        private sealed class DeviceRuntime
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
        private sealed class RuntimeState
        {
            // General Device operating condition.
            public readonly RuntimeStateDevice Device = new RuntimeStateDevice();
            // Evaluated GSM modem condition.
            public readonly RuntimeStateGSM GSM = new RuntimeStateGSM();
            // Current Device error information.
            public readonly RuntimeStateError Error = new RuntimeStateError();
            // Current Device recovery condition.
            public readonly RuntimeStateRecovery Recovery = new RuntimeStateRecovery();
            // Evaluated SIM card condition.
            public readonly RuntimeStateSIM SIM = new RuntimeStateSIM();
            // Evaluated mobile Network condition.
            public readonly RuntimeStateNetwork Network = new RuntimeStateNetwork();
        }
        private sealed class RuntimeStateDevice
        {
            // Device-level state.
            // Examples: Busy, Status.
        }
        private sealed class RuntimeStateGSM
        {
            // Final evaluated state of the GSM modem.
        }
        private sealed class RuntimeStateError
        {
            // Current error state.
            // Examples: ErrorCode, ErrorMessage.
        }
        private sealed class RuntimeStateRecovery
        {
            // Current recovery state and result.
        }
        private sealed class RuntimeStateSIM
        {
            // Final evaluated state of the SIM card.
        }
        private sealed class RuntimeStateNetwork
        {
            // Final evaluated state of the mobile Network.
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
        private sealed class RuntimeFlags
        {
            // Modem indicators detected from modem responses or Buffer data.
            public readonly RuntimeFlagsGSM GSM = new RuntimeFlagsGSM();
            // Refresh-related indicators and consecutive counters.
            public readonly RuntimeFlagsRefresh Refresh = new RuntimeFlagsRefresh();
            // SIM-related operational indicators.
            public readonly RuntimeFlagsSIM SIM = new RuntimeFlagsSIM();
            // Mobile Network-related operational indicators.
            public readonly RuntimeFlagsNetwork Network = new RuntimeFlagsNetwork();
            // General operational indicators and counters.
            public readonly RuntimeFlagsGeneral General = new RuntimeFlagsGeneral();
        }
        private sealed class RuntimeFlagsGSM
        {
            // Modem indicators extracted from Buffer data.
            // Examples: ModemStartup, ModemReady, ModemATE.
        }
        private sealed class RuntimeFlagsRefresh
        {
            // Refresh-related operational indicators.
            // Example: RefreshFailConsecutive.
        }
        private sealed class RuntimeFlagsSIM
        {
            // SIM-related derived indicators.
            // Example: LowCredit.
        }
        private sealed class RuntimeFlagsNetwork
        {
            // Network-related operational indicators.
        }
        private sealed class RuntimeFlagsGeneral
        {
            // General indicators not belonging to another group.
            // Examples: SmsSendFailConsecutive, TimeoutConsecutive.
        }

        // ============================================================================
        // RUNTIME.INFO
        // Contains historical and statistical information.
        // These values describe past events and accumulated results.
        // ============================================================================
        private sealed class RuntimeInfo
        {
            // Total and historical operation counters.
            public readonly RuntimeInfoCounters Counters = new RuntimeInfoCounters();
            // Timestamps of important Device events.
            public readonly RuntimeInfoTimestamps Timestamps = new RuntimeInfoTimestamps();
        }
        private sealed class RuntimeInfoCounters
        {
            // Total counters accumulated during the Device lifecycle.
            // Examples: RefreshFailTotal, SmsSendFailTotal,
            // SmsSendSuccessTotal, TimeoutTotal.
        }
        private sealed class RuntimeInfoTimestamps
        {
            // Dates and times of important Device events.
            // Examples: CreateDateTime, LastRefreshTime,
            // LastSmsSendTime, LastInboxReadTime, LastRecoveryTime.
        }

        // ============================================================================
        // RUNTIME.EXECUTION
        // Contains information about operation execution and its lifecycle.
        // ============================================================================
        private sealed class RuntimeExecution
        {
            // Information about the operation currently being executed.
            public readonly RuntimeExecutionOperation CurrentOperation = new RuntimeExecutionOperation();
            // Information about the most recently completed operation.
            public readonly RuntimeExecutionOperation LastOperation = new RuntimeExecutionOperation();
            // Timeout-related execution data.
            public readonly RuntimeExecutionTimeout Timeout = new RuntimeExecutionTimeout();
        }
        private sealed class RuntimeExecutionOperation
        {
            // Current operation information.
        }
        private sealed class RuntimeExecutionTimeout
        {
            // Timeout execution data.
            // Example: TimeOutCounter.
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
        private sealed class RuntimeProperties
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
        private sealed class RuntimePropertiesUSBInterface
        {
            // USB identity and connection data.
            // Examples: DeviceIndex, DeviceNumber.
        }
        private sealed class RuntimePropertiesHardware
        {
            // Physical modem and hardware information.
            // Examples: IMEI, HardwareModel, GsmDateTime.
        }
        private sealed class RuntimePropertiesSIM
        {
            // SIM card information obtained from the modem.
            // Examples: SIMStatus, SIMID.
        }
        private sealed class RuntimePropertiesNetwork
        {
            // Current mobile network information.
            // Examples: Signal, NetworkName, SMSCenter.
        }
        private sealed class RuntimePropertiesInbox
        {
            // Inbox information obtained from the modem.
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
        private sealed class RuntimeBuffer
        {
            // Original data collected from the modem Buffer.
            public readonly RuntimeBufferRawData RawData = new RuntimeBufferRawData();
            // Results produced by analyzing raw Buffer data.
            public readonly RuntimeBufferAnalyzedData AnalyzedData = new RuntimeBufferAnalyzedData();
            // Current Buffer processing status and related runtime information.
            public readonly RuntimeBufferStatus Status = new RuntimeBufferStatus();
        }
        private sealed class RuntimeBufferRawData
        {
            // Original raw modem Buffer messages.
        }
        private sealed class RuntimeBufferAnalyzedData
        {
            // Analyzed Buffer messages and processing results.
        }
        private sealed class RuntimeBufferStatus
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
        private sealed class DeviceConfiguration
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
            // SMS sending settings.
            public readonly ConfigurationSMS SMS = new ConfigurationSMS();
            // Inbox-related settings.
            public readonly ConfigurationInbox Inbox = new ConfigurationInbox();
            // SIM-related settings.
            public readonly ConfigurationSIM SIM = new ConfigurationSIM();
        }
        private sealed class ConfigurationGeneral
        {
            // General Device configuration values.
        }
        private sealed class ConfigurationHardware
        {
            // Hardware-related configuration values.
        }
        private sealed class ConfigurationNetwork
        {
            // Network configuration values.
            // Example: SignalMinAcceptableValue.
        }
        private sealed class ConfigurationBuffer
        {
            // Buffer processing configuration values.
            // Example: BufferCheck.
        }
        private sealed class ConfigurationExecution
        {
            // Operation execution configuration values.
            // Examples: TimeoutMaxMs, TimeoutCheck,
            // EnableDoubleReadValidation, PowerONDoubleCheck.
        }
        private sealed class ConfigurationAutomation
        {
            // Automatic operation settings.
            // Examples: AutoRefreshEnabled, AutoSmsSendEnabled,
            // AutoInboxEnabled.
        }
        private sealed class ConfigurationCommunication
        {
            // Modem communication settings.
            // Examples: AtCommandDelay, SmsType, SmsCharMode.
        }
        private sealed class ConfigurationSMS
        {
            // SMS sending configuration values.
            // Examples: DeliveryReport, SendInterval, RetryTimes,
            // SmsValidity, SmsReference, CountryCode.
        }
        private sealed class ConfigurationInbox
        {
            // Inbox configuration values.
            // Example: NewInboxAlarm.
        }
        private sealed class ConfigurationSIM
        {
            // SIM-related configuration values.
            // Example: MinAcceptableBalance.
        }

        // ============================================================================
        // DEVICE DATA INSTANCES
        // One Runtime and one Configuration instance belong to each Device.
        // ============================================================================
        private readonly DeviceRuntime _runtime = new DeviceRuntime();
        private readonly DeviceConfiguration _configuration = new DeviceConfiguration();
        private ErrorTracer _errorTracer;
        private DeviceLogger _logger;












        //Event definition
        //Send SMS Data group
        private class SmsSendData
        {
            public string PhoneNumber;
            public string SmsText;
            public bool DeliveryReport;
            public int SendInterval;
            public int RetryTimes;
            public SMS_VALIDITY SmsValidity;
            public int SmsReference;
            public string SmsCenter;
        }
        //End : Send SMS Data group

        private delegate void DeviceOperationCompletedEventHandler(Device sender, DEVICE_OPERATION operation, FUNC_RESULT result);
        private event DeviceOperationCompletedEventHandler DeviceOperationCompleted;
        private void OnOperationCompleted(DEVICE_OPERATION operation, FUNC_RESULT result)
        {
            this.DeviceOperationCompleted?.Invoke(this, operation, result);
        }
        //End : Event definition

        /// <summary>
        /// Defines a sequence of expected buffer records and its matching mode.
        /// </summary>
        internal class BufferPattern
        {
            /// <summary>
            /// Gets or sets the matching strictness between pattern items.
            /// </summary>
            public BUFFER_PATTERN_MODE Mode { get; set; }
            /// <summary>
            /// Gets or sets the ordered sequence of expected buffer items.
            /// </summary>
            public List<BufferPatternItem> Items { get; set; }
        }
        /// <summary>
        /// Represents one expected buffer record within a pattern.
        /// </summary>
        internal class BufferPatternItem
        {
            /// <summary>
            /// Gets or sets the expected buffer action.
            /// </summary>
            public BUFFER_ACTION? Action { get; set; }
            /// <summary>
            /// Gets or sets the expected buffer status.
            /// </summary>
            public BUFFER_ACTION_STATUS? Status { get; set; }
        }
        /// <summary>
        /// Represents the final result produced by buffer analysis.
        /// </summary>
        internal class BufferAnalyzeResult
        {
            /// <summary>
            /// Gets or sets the result of pattern recognition.
            /// </summary>
            public FUNC_RESULT Result { get; set; }
            /// <summary>
            /// Gets or sets the operational result or modem state
            /// inferred from the recognized response.
            /// </summary>
            public BUFFER_OPERATION_RESULT OperationResult { get; set; }
            /// <summary>
            /// Gets the collected output values extracted from matched buffer details.
            /// </summary>
            public List<string> BufferResults { get; private set; }
            /// <summary>
            /// Initializes a new instance of the BufferAnalyzeResult class.
            /// </summary>
            public BufferAnalyzeResult()
            {
                this.Result = FUNC_RESULT.UNKNOWN;
                this.OperationResult = BUFFER_OPERATION_RESULT.UNKNOWN;
                this.BufferResults = new List<string>();
            }
        }

        private sealed class DeviceRuntimeState
        {
            public int Busy = 0;
            public ERROR_CODE ErrorCode = ERROR_CODE.NO_ERROR;
            public string ErrorMessage = string.Empty;
            public STATUS InternalStatus = STATUS.INVALID;
        }
        //End : Group 1 : Status
        //Group 2 : Flags & Counters & information & configuration
        //class for flags
        private sealed class DeviceRuntimeFlags
        {
            public bool NeedRefresh = false;
            public bool NeedSimChange = false;
            public bool LowCredit = false;
            public bool AutoRefreshEnabled = true;
            public bool AutoSmsSendEnabled = true;
            public bool AutoInboxEnabled = true;
        }
        //End : class for flags -> Group 1 : Status
        //class for Device information
        private sealed class DeviceRuntimeInfo
        {
            public int RefreshFailConsecutive = 0;
            public int RefreshFailTotal = 0;
            public int SmsSendFailConsecutive = 0;
            public int SmsSendFailTotal = 0;
            public int SmsSendSuccessTotal = 0;
            public int TimeoutConsecutive = 0;
            public int TimeoutTotal = 0;

            public DateTime LastRefreshTime = DateTime.MinValue;
            public DateTime LastSmsSendTime = DateTime.MinValue;
            public DateTime LastInboxReadTime = DateTime.MinValue;
            public DateTime CreateDateTime = DateTime.MinValue;
            public DateTime LastRecoveryTime = DateTime.MinValue;

            public DEVICE_OPERATION LastOperation = DEVICE_OPERATION.UNKNOWN;
            public FUNC_RESULT LastOperationResult = FUNC_RESULT.UNKNOWN;
            public DateTime LastOperationTime = DateTime.MinValue;

            public DateTime TimeOutCounter = DateTime.MinValue;

            public GsmStatus GsmStatus = new GsmStatus();
        }
        private sealed class GsmStatus
        {
            public bool ModemStartup = false;
            public bool ModemReady = false;
            public int ModemATE = CommonDefinitions.NUMBER_INVALID;
        }
        //End : class for Device information
        //class Device Runtime Configuration
        private sealed class DeviceRuntimeConfiguration
        {
            public bool BufferCheck = true;
            public int SignalMinAcceptableValue = 10;
            public bool EnableDoubleReadValidation = false;
            public bool TimeoutCheck = true;
            public int TimeoutMaxMs = (int)BUFFER_TIME_OUT_MS.TIMEOUT_MAX_MS;
            public bool PowerONDoubleCheck = true;
        }
        //End : class Device Runtime Configuration
        //End : Group 2 : Flags & Counters & information & configuration

        //Group 3 : Device Properties
        //identity
        private sealed class DeviceRuntimePropertiesIdentity
        {
            public int DeviceCount = CommonDefinitions.NUMBER_INVALID;
            public int DeviceIndex = CommonDefinitions.NUMBER_INVALID;
            public int DeviceNumber = CommonDefinitions.NUMBER_INVALID;
        }
        //End : identity
        //Hardware
        private sealed class DeviceRuntimePropertiesHardware
        {
            public string IMEI = CommonDefinitions.STRING_INVALID;
            public string SoftwareVersion = CommonDefinitions.STRING_INVALID;
            public string HardwareModel = CommonDefinitions.STRING_INVALID;
            public BOOL_TYPE GsmPower = BOOL_TYPE.UNKNOWN;
            public BOOL_TYPE GsmIsConnect = BOOL_TYPE.UNKNOWN;
            public BOOL_TYPE GsmIsReady = BOOL_TYPE.UNKNOWN;
        }
        //End :Hardware
        //SIM
        private sealed class DeviceRuntimePropertiesSIM
        {
            public CommonDefinitions.SIM_STATUS SIMStatus = CommonDefinitions.SIM_STATUS.UNKHOWN;
            public string SIMID = CommonDefinitions.STRING_INVALID;
            public string NationalMobileID = CommonDefinitions.STRING_INVALID;
        }
        //End : SIM
        //Network
        private sealed class DeviceRuntimePropertiesNetwork
        {
            public int ModemSignal = CommonDefinitions.NUMBER_INVALID;
            public string NetworkName = CommonDefinitions.STRING_INVALID;
            public string SMSCenter = CommonDefinitions.STRING_INVALID;
        }
        //End : Network
        //Operator
        private sealed class DeviceRuntimePropertiesOperator
        {
            public string MobileNumber = CommonDefinitions.STRING_INVALID;
            public decimal RemainBalance = CommonDefinitions.NUMBER_INVALID;
        }
        //End : Operator
        //Ungrouped Properties
        private sealed class DeviceRuntimePropertiesUngrouped
        {
            public string GsmDateTime = CommonDefinitions.STRING_INVALID;
        }
        //End : Ungrouped Properties
        //End : Group 3 : Device Properties

        //Group 4 : Device Working
        //Working Configuration
        private sealed class DeviceRuntimeWorkingConfiguration
        {
            public int AtCommandDelay = AT_COMMAND_DELAY_INVALID;
            public CommonDefinitions.SMS_TYPE SmsType = CommonDefinitions.SMS_TYPE.UNKHOWN;
            public CommonDefinitions.SMS_CHAR_MODE SmsCharMode = CommonDefinitions.SMS_CHAR_MODE.UNKHOWN;
        }
        //End : Working Configuration
        //SMS Send Configuration
        private sealed class DeviceRuntimeSmsSendConfiguration
        {
            public bool DeliveryReport = SMS_SEND_DELIVERY_REPORT_DEFAULT;
            public int SendInterval = SMS_SEND_SEND_INTERVAL_DEFAULT;
            public int RetryTimes = SMS_SEND_RETRY_TIMES_DEFAULT;
            public SMS_VALIDITY SmsValidity = SMS_SEND_VALIDITY_DEFAULT;
            public int SmsReference = SMS_SEND_REFERENCE_DEFAULT;
            public string CountryCode = SMS_SEND_COUNTRY_CODE_DEFAULT;
        }
        //End : SMS Send Configuration
        //Inbox Property
        private sealed class DeviceRuntimePropertiesInbox
        {
            public int TotalSpace = CommonDefinitions.NUMBER_INVALID;
            public int SMSNumber = CommonDefinitions.NUMBER_INVALID;
        }
        //End : Inbox Property
        //Inbox Configuration
        private sealed class DeviceRuntimeInboxConfiguration
        {
            public bool NewInboxAlarm = false;
        }
        //End : Inbox Configuration
        //class Device Runtime Buffer
        private sealed class DeviceRuntimeBuffer
        {
            public bool BufferAutoUpdate = true;
            public bool BufferNewData = false;
            public int BufferLastIndex = CommonDefinitions.NUMBER_INVALID;
            public string BufferMessage = CommonDefinitions.STRING_INVALID;             //only for singel read or test
            public int BufferMessageLen = CommonDefinitions.NUMBER_INVALID;             //only for singel read or test
            public DateTime BufferLastUpdate = DateTime.MinValue;
            public DateTime BufferLastCheck = DateTime.MinValue;
            public List<BufferRawData> BufferDataRaw = new List<BufferRawData>();       //RAW Message list, without any Analyze, ONLY REMOVE NULL string from this list
            public List<BufferDataGroup> BufferDataGroup = new List<BufferDataGroup>(); //this list is Analyze of BufferDataRaw list
            public bool NewInboxNotifiction = false;
            public bool ModemStartup = false;
            public bool ModemReady = false;
            public List<string> NewInboxSlot = new List<string>();
        }
        //End : class Device Runtime Buffer
        //Class Buffer Data -> Analyze RAW Message
        private sealed class BufferRawData
        {
            public string Message = CommonDefinitions.STRING_INVALID;
            public int MessageLen = CommonDefinitions.NUMBER_INVALID;
            public DateTime ReceivedTime = DateTime.MinValue;
        }
        //End : Class Buffer Data
        private sealed class BufferDataGroup
        {
            public BufferRawData BufferRawData = new BufferRawData();
            public List<BufferData> BufferData = new List<BufferData>();
        }
        /*
         * MessageAnalyzed = all string after pattern detection to end of detection
         * List Detail = all variable in MessageAnalyzed
         * sample :
         * AT+CSQ
         * +CSQ: 15,3
         * OK
         * After Analyze -> MessageAnalyzed = +CSQ: 15,3 / Detail[0] = "15" / Detail[1] = "3"
        */
        private sealed class BufferData
        {
            public BUFFER_ACTION Action = BUFFER_ACTION.UNKNOWN;
            public BUFFER_ACTION_STATUS Status = BUFFER_ACTION_STATUS.UNKNOWN;
            public string Message = CommonDefinitions.STRING_INVALID;
            public List<string> Detail = new List<string>();
            public DateTime ReceivedTime = DateTime.MinValue;
        }
        //End : Class Buffer Data -> Analyze RAW Message
        //End : Group 4 : Device Working

        //Fields
        //Variable
        private readonly string _dllFileName;
        private DllWrapper.ManshoorGsmDllWrapper _dllWrapper;
        private bool _disposed;

        private DeviceRuntimeState _state = new DeviceRuntimeState();
        private DeviceRuntimeFlags _runtimeFlags = new DeviceRuntimeFlags();
        private DeviceRuntimeInfo _runtimeInfo = new DeviceRuntimeInfo();
        private DeviceRuntimeConfiguration _runtimeConfig = new DeviceRuntimeConfiguration();

        private DeviceRuntimePropertiesIdentity _runtimeIdentity = new DeviceRuntimePropertiesIdentity();
        private DeviceRuntimePropertiesHardware _runtimeHardware = new DeviceRuntimePropertiesHardware();
        private DeviceRuntimePropertiesSIM _runtimeSim = new DeviceRuntimePropertiesSIM();
        private DeviceRuntimePropertiesNetwork _runtimeNetwork = new DeviceRuntimePropertiesNetwork();
        private DeviceRuntimePropertiesOperator _runtimeOperator = new DeviceRuntimePropertiesOperator();
        private DeviceRuntimePropertiesUngrouped _runtimeUngroup = new DeviceRuntimePropertiesUngrouped();
        private DeviceRuntimeWorkingConfiguration _runtimeWorkingConfig = new DeviceRuntimeWorkingConfiguration();
        private DeviceRuntimeSmsSendConfiguration _runtimeSmsSendConfig = new DeviceRuntimeSmsSendConfiguration();
        private DeviceRuntimePropertiesInbox _runtimeInboxProperty = new DeviceRuntimePropertiesInbox();
        private DeviceRuntimeInboxConfiguration _runtimeInboxConfig = new DeviceRuntimeInboxConfiguration();
        private DeviceRuntimeBuffer _runtimeBuffer = new DeviceRuntimeBuffer();


        private static readonly Dictionary<BUFFER_UPDATE_TYPE, int> BufferCheckTimeoutMap = new Dictionary<BUFFER_UPDATE_TYPE, int>
        {
            { BUFFER_UPDATE_TYPE.DEVICE_NUMBER_GET, (int)BUFFER_TIME_OUT_MS.SHORT },
            { BUFFER_UPDATE_TYPE.GSM_POWER_GET, (int)BUFFER_TIME_OUT_MS.SHORT },
            { BUFFER_UPDATE_TYPE.GSM_POWER_SET, (int)BUFFER_TIME_OUT_MS.SHORT },
            { BUFFER_UPDATE_TYPE.MODEM_STARTUP, (int)BUFFER_TIME_OUT_MS.MODEM_STARTUP },
            { BUFFER_UPDATE_TYPE.MODEM_STARTUP_READY, (int)BUFFER_TIME_OUT_MS.MODEM_STARTUP },
            { BUFFER_UPDATE_TYPE.MODEM_READY, (int)BUFFER_TIME_OUT_MS.MODEM_READY }
        };
        //End : Variable
    }
}

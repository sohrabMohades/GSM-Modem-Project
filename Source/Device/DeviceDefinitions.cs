using GSM.Core.Source.Common;

namespace GSM.Core.Source.Device
{
    public partial class Device
    {
        //Enum
        //-----------------Incomplete
        public enum DEVICE_OPERATION
        {
            UNKNOWN
        }
        /// <summary>
        /// Defines error codes reported by the Device component.
        /// </summary>
        public enum ERROR_CODE
        {
            NO_ERROR,                       // No error has occurred.
            DLL_WRAPPER,                    // An error occurred in the DLL Wrapper layer.
            INVALID_INPUT,                  // An input parameter has an invalid or unsupported value.
            DEVICE_COUNT,                   // Failed to retrieve or validate the connected Device count.
            DEVICE_INDEX,                   // DeviceIndex is invalid or could not be processed.
            DEVICE_NUMBER_GET,              // Failed to retrieve the selected DeviceNumber.
            DEVICE_NUMBER_SET,              // Failed to change the DeviceNumber.
            IMEI,                           // Failed to retrieve or validate the modem IMEI.
            SIM_STATUS,                     // Failed to retrieve or validate the SIM status.
            SIM_NUMBER,                     // Failed to retrieve the SIM mobile number.
            SIM_ID,                         // Failed to retrieve or validate the SIM ID.
            GSM_SIGNAL,                     // Failed to retrieve or validate the GSM signal level.
            SOFTWARE_VERSION,               // Failed to retrieve or validate the modem software version.            
            HARDWARE_MODEL,                 // Failed to retrieve or validate the modem hardware model.
            GSM_DATE_TIME_GET,              // Failed to retrieve the modem date and time.
            GSM_DATE_TIME_SET,              // Failed to set or verify the modem date and time.
            NETWORK_NAME_GET,               // Failed to retrieve the current network name.
            NETWORK_NAME_SET,               // Failed to select or verify the network automatically.
            SMS_CENTER_GET,                 // Failed to retrieve the SMS Service Center number.
            SMS_CENTER_SET,                 // Failed to set or verify the SMS Service Center number.
            NATIONAL_MOBILE_ID,             // Failed to retrieve or validate the National Mobile ID.
            SMS_TYPE_GET,                   // Failed to retrieve the SMS transmission type.
            SMS_TYPE_SET,                   // Failed to set the SMS transmission type.
            CHAR_MODE_GET,                  // Failed to retrieve the SMS character mode.
            CHAR_MODE_SET,                  // Failed to set the SMS character mode.
            AT_COMMAND_DELAY_SET,           // Failed to set the AT Command execution delay.
            INBOX_PROPERTY,                 // Failed to retrieve the Inbox storage properties.
            INBOX_ALARM_SET,                // Failed to configure the Inbox alarm.
            SEND_SMS_COMMON,                // An error occurred during the SMS sending workflow.
            SEND_SMS_RESULT,                // The SMS sending response could not be parsed or validated.
            SEND_SMS_INPUT,                 // SMS input data is invalid.           
            SEND_AT_COMMON,                 // An error occurred during the AT Command execution workflow.
            READ_INBOX_COMMON,              // An error occurred during the Inbox reading workflow.
            DEVICE_SELECT_INDEX,            // Failed to select a Device using its DeviceIndex.
            DEVICE_SELECT_NUMBER,           // Failed to select a Device using its DeviceNumber.
            DEVICE_NUMBER,                  // DeviceNumber is invalid or outside the supported range.
            EXECUTE_TIMEOUT,                // A Device operation exceeded its allowed execution time.
            BUSY,                           // The Device is busy executing another operation.
            INTERNAL_STATUS,                // The current internal Device status does not allow the operation.
            GSM_STATUS,                     // The modem GSM status does not meet the required condition.
            DEVICE_NUMBER_CHANGE_NOT_ALLOW, // Changing DeviceNumber is not allowed in the current condition.
            BUFFER_LAST_INDEX_GET,          // Failed to retrieve or validate the last Buffer index.
            BUFFER_ANALYZE_PATTERN,         // The Buffer analysis pattern is invalid or could not be processed.
            UNKNOWN_ERROR                   // An unspecified or unidentified error occurred.
        }
        /// <summary>
        /// Defines the operational status of a GSM device and determines
        /// which operations are permitted at each stage of the device lifecycle.
        /// </summary>
        internal enum STATUS
        {
            INVALID = 0,          // The device is unusable and must be disposed and recreated.
            BASIC_LEVEL = 1,      // The device is initialized but not bound to a specific DeviceNumber.
            DISCONNECTED = 2,     // The device was previously identified but is currently disconnected.
            DEVICE_SELECTED = 3,  // The device is selected and verified by its assigned DeviceNumber.
            READY = 4,            // The device has completed a successful refresh and is ready for normal operations.
            SMS_BLOCKED = 5       // SMS sending is blocked, while other permitted operations remain available.
        }
        /// <summary>
        /// Defines the current refresh condition of the Device.
        /// </summary>
        internal enum REFRESH_STATUS
        {
            UNKNOWN = 0,          // No refresh result or request has been recorded.
            REFRESH_SUCCESS = 1,  // The most recent refresh operation completed successfully.
            REFRESH_FAIL = 2,     // The most recent refresh operation failed.
            REFRESH_NEED = 3      // A refresh operation is required.
        }
        /// <summary>
                 /// Represents the current USB modem selection state within the DLL.
                 /// </summary>
        internal enum USB_SELECTION_STATE
        {
            UNKNOWN = 0,                            // The selection state has not yet been established during the current Device lifetime.
            INDEX = 1,                              // The modem was successfully selected using its DeviceIndex.
            DEVICE_NUMBER = 2,                      // The modem was successfully selected using its DeviceNumber.
            NOT_SELECTED = 3,                       // The modem was previously selected, but is currently confirmed as not selected.
            FAILED = 4                              // The selection or unselection operation failed, so the actual USB selection state is unknown.
        }
        //-----------------Incomplete
        /// <summary>
        /// Represents the result of a Device refresh operation.
        /// Higher numeric values indicate higher result severity.
        /// </summary>
        internal enum REFRESH_RESULT
        {
            SUCCEED = 0,
            MINOR_ERROR = 1,
            NEED_POWER_ON = 2,
            MAYBE_POWER_ON_SOLVE = 3,
            SIM_NOT_READY = 4,
            DEVICE_NOT_SELECT = 5,
            DEVICE_NUMBER_CHANGED = 6,
            UNKNOWN_ERROR = 7,
            UNKNOWN = 8
        }
        internal enum FUNC_RESULT
        {
            UNKNOWN,
            SUCCESS,
            FAIL,
            MAJOR_ERROR
        }
        internal enum FUNC_TYPE
        {
            UNCLASSIFIED            //Unclassified functions
        }
        /// <summary>
        /// Defines delays in milliseconds between Device operations and state checks.
        /// </summary>
        internal enum OPERATION_DELAY_MS
        {
            NO_DELAY = 0,                   // Executes without an additional delay.
            BUFFER_UPDATE_CONTINUE = 0,     // Legacy alias of NO_DELAY; no active usage found.
            BUFFER_UPDATE = 300,            // Delay between consecutive Buffer update operations.
            SHORT = 200,                    // Short delay before an operation or retry.
            NORMAL_SHORT = 400,             // Standard short delay for regular Device operations.
            NORMAL_LONG = 600,              // Longer delay for operations requiring additional response time.
            LONG = 1000,                    // Long delay before an operation or retry.
            AFTER_DEVICE_POWER_ON = 5000,   // Waits after powering on the modem before checking its state.
            AFTER_DEVICE_NUM_CHANGE = 10000,// Waits after changing DeviceNumber before reselecting and verifying the device.
        }
        /// <summary>
        /// Defines the maximum number of attempts used by Device operations.
        /// </summary>
        internal enum TRY_COUNT
        {
            IS_CONNECT = 2,       // Maximum attempts for checking modem connectivity; no active usage found.
            FAST = 3,             // Small retry count for quick operations and basic property reads.
            NORMAL = 5,           // Standard retry count for regular Device operations.
            POWER = 10,           // Retry count for reading and verifying modem power state.
            NETWORK_DATA = 30,    // Retry count for retrieving network-related properties that may need more time.
            BUFFER_CHECK = 2,     // Retry count when Buffer-based validation is enabled.
            BUFFER_COUNT_TRY = 3  // Retry count for reading an individual Buffer message.
        }
        /// <summary>
        /// Defines failure thresholds used to stop retry operations.
        /// </summary>
        internal enum FAIL_LIMIT
        {
            NUM_ERROR = 3,         // Maximum consecutive failures allowed before stopping a retry sequence.
            DEVICE_NUM_ERROR = 2  // Reserved failure threshold for DeviceNumber operations; no active usage found.
        }
        internal enum BOOL_TYPE
        {
            UNKNOWN = -1,
            FALSE = 0,
            TRUE = 1,
        }
        //-----------------Incomplete
        public enum GSM_STATUS
        {
            UNKNOWN = -1,
            OFF = 0,            //Nothing
            STARTUP = 1,        //only Startup
            NOT_READY = 2,      //Startup + AT
            READY = 3,          //Startup + Ready or only Ready
        }
        internal enum GSM_CONNECTION_STATUS
        {
            UNKNOWN = -1,
            OFF = 0,
            STARTUP = 1,
            ON = 2,
        }
        /// <summary>
        /// Represents the GSM power state.
        /// </summary>
        internal enum GSM_POWER_STATUS
        {
            UNKNOWN = -1,
            FAIL = 0,               // Power state operation failed.
            OFF = 1,                // Modem is confirmed to be powered off, either by software (Power OFF) or hardware (Power DC).
            STARTUP = 2,            // Modem is starting up.
            ON = 3,                 // Modem is powered on.
        }
        internal enum BUFFER_TIME_OUT_MS
        {
            MODEM_STARTUP = 10000,
            MODEM_READY = 30000,
            SHORT = 1000,
            NORMAL_SHORT = 2000,
            NORMAL = 4000,
            NORMAL_LONG = 6000,
            LONG = 8000,
            TIMEOUT_MAX_MS = 60000
        }
        internal enum BUFFER_ACTION
        {
            NULL,                       //string is NULL or white space -> "" or "   "
            UNKNOWN,                    //Response Message not obvious what action is doing
            MODEM_STARTUP,              //Modem is startup -> "MODEM:STARTUP"
            MODEM_READY,                //Modem is ready -> "+PBREADY"
            DEVICE_NUMBER_GET,          //Device Number Get response -> "(0010)OK(DeviceNumber)"
            GSM_CONNECTION,             //GSM Is Connect first response -> "(0012)OK"
            GSM_CONNECTION_ECHO,        //GSM buffer return values to send command -> "ATE0" => echo OFF, "ATE1" => echo ON
            GSM_CONNECTION_AT_TEST,     //Modem AT connection is okay -> "AT"
            POWER_GET,                  //Power status get and Modem Is Ready (same reaction and same response) -> "(000D)OK(0000)" / "(000D)OK(0001)" / "(000D)OK(0002)"
            POWER_SET,                  //Power ON and Power OFF -> "(000A)OK"
            PDU_MODE_SET,               //PDU Mode set -> "AT+CMGF=0" => 0 : UDU mode (Persian support) , "AT+CMGF=1" => 1 : Text Mode (NOT Persian support)
            CHAR_TYPE_SET,              //Char type set -> "AT+CSCS="XXX"" ,XXX => GSM, HEX, IRA, PCCP437, 8859-1, UCS2
            HARDWARE_MODEL,             //Hardware model -> "MS_SMS1402.12.01" => hardwareModel = "1402.12.01"

            GSM_DATE_TIME_GET,          //"AT+CCLK?" find in message -> request command and GSM response : +CCLK: "04/01/01,00:24:49" 
            GSM_SIGNAL_GET,             //"AT+CSQ" find in message -> GSM Signal request, response : +CSQ: 21,1
            GSM_SIGNAL_RESPONSE,        //"+CSQ:" find in message -> GSM Signal request, response : +CSQ: 21,1
            USSD_REQUEST,               //"AT+CUSD=" find in message -> sample : AT+CUSD=1,"*140*11#",15 (USSD request)
            USSD_RESPONSE,              //"+CUSD:" find in message -> sample : +CUSD: 2, "...",72 (1 sample , there is some model response)
            SMS_SEND_COMMAND,           //"AT+CMGS=" find in message -> sample : AT+CMGS=20
            SMS_SEND_RESPONSE,          //"+CMGS:" find in message -> sample : +CMGS: 144
            SMS_SEND_PROMPT,            //">" find in message -> in SMS Send
                                        //AT+CMGS=20 (Send start sample) , > , 06918919015000B1000C9189194519210000080B06062A0633 (part of Send data) , +CMGS: 144 (Send response sample)
            SMS_DELETE,                 //"AT+CMGD=" find in message -> sample : AT+CMGD=1,0
                                        //AT+CMGD=1,0 / AT+CMGD=X(Inbox slot),Y(0 to 4 -> Command type) (Delete request) , OK / ERROR (execute response, maybe delay)
            INBOX_READ_COMMAND,         //"AT+CMGR=" find in message -> sample : AT+CMGR=1
            INBOX_READ_RESPONSE,        //"+CMGR:" find in message -> sample : +CMGR: 1,,161
                                        //AT+CMGR=1 (Read command) , +CMGR: 1,,161 (response header sample) , 06918... (response Data)
            SMS_STORAGE_COMMAND,        //"AT+CPMS?" find in message -> sample : AT+CPMS?
            SMS_STORAGE_RESPONSE,       //"+CPMS:" find in message -> +CPMS: "SM",0,50,"SM",0,50,"SM",0,50 (sample response)
                                        //AT+CPMS? (command request) , +CPMS: "SM",0,50,"SM",0,50,"SM",0,50 (sample response)
            SMS_RECEIVED,               //"+SMSFLAG:"  find in message, after that is number of slot such : 1, 2, 3, ..., MAX
            SMS_DELIVERY_REPORT,        //"+CDS:"  find in message, +CDS: 25(PDU Len) 069189...(PDU)
        }
        internal enum BUFFER_ACTION_STATUS
        {
            UNKNOWN,
            SUCCEEDED,
            FAIL,
            OK
        }
        internal enum BUFFER_UPDATE_SOURCE
        {
            UNKNOWN = 0,
            WORKFLOW_START = 1,
            WORKFLOW = 2,
            TIMER = 3,
            DATA_UPDATE_ONLY = 4,
        }
        internal enum BUFFER_UPDATE_TYPE
        {
            DEVICE_NUMBER_GET,
            DEVICE_NUMBER_SET,
            GSM_POWER_GET,
            GSM_POWER_SET,
            GSM_IS_CONNECT,
            GSM_IS_READY,
            IMEI_GET,
            SOFTWARE_VERSION_GET,
            HARDWARE_MODEL_GET,
            SIM_ID_GET,
            NATIONAL_MOBILE_ID_GET,
            SIM_STATUS_GET,
            SIGNAL_GET,
            SMS_CENTER_GET,
            SMS_CENTER_SET,
            NETWORK_NAME_GET,
            NETWORK_NAME_SET,
            GSM_DATE_TIME_GET,
            GSM_DATE_TIME_SET,
            SMS_TYPE_SET,
            CHAR_MODE_SET,
            SMS_SEND,
            USSD_SEND,
            USSD_RESPONSE,
            MODEM_STARTUP,
            MODEM_READY,
            MODEM_STARTUP_READY,
            INBOX_SMS_RECEIVED,
            INBOX_SMS_DELIVERY_REPORT,
            SMS_DELIVERY_REPORT,
            UNKNOWN
        }
        /// <summary>
        /// Defines the matching strictness used when analyzing a buffer pattern.
        /// </summary>
        internal enum BUFFER_PATTERN_MODE
        {
            /// <summary>
            /// Requires all expected actions to appear consecutively without any
            /// intervening records.
            /// </summary>
            STRICT,
            /// <summary>
            /// Allows any number of NULL records between consecutive expected actions.
            /// Other actions are not allowed between pattern elements.
            /// </summary>
            NULL_ALLOWED,
            /// <summary>
            /// Allows any number of records, regardless of their action,
            /// between consecutive expected actions.
            /// </summary>
            FLEXIBLE
        }
        /// <summary>
        /// Represents the operational result or modem state inferred
        /// from the modem's response.
        /// </summary>
        internal enum BUFFER_OPERATION_RESULT
        {
            /// <summary>
            /// The operational result has not been determined.
            /// </summary>
            UNKNOWN,
            /// <summary>
            /// The requested operation completed successfully.
            /// </summary>
            SUCCESS,
            /// <summary>
            /// The requested operation failed.
            /// </summary>
            FAIL,
            /// <summary>
            /// The modem is identified as powered off.
            /// </summary>
            POWER_OFF,
            /// <summary>
            /// The modem reports an adapter disconnection or related condition.
            /// </summary>
            ADAPTOR_DC,
            /// <summary>
            /// The modem reports a USB disconnection or related condition.
            /// </summary>
            USB_DC
        }
        //End : Enum

        //Constants
        //Check Value
        private const int DEVICE_COUNT_MIN = 0;
        private const int DEVICE_COUNT_MAX = 255;
        private const int DEVICE_INDEX_MIN = 0;
        private const int DEVICE_INDEX_MAX = 127;
        private const int DEVICE_INDEX_UNSELECT = 127;
        private const int DEVICE_NUMBER_MIN = 0;
        private const int DEVICE_NUMBER_MAX = 96;
        private const int IMEI_LEN_MIN = 14;
        private const int IMEI_LEN_MAX = 16;
        private const int SIM_ID_LEN_MIN = 18;
        private const int SIM_ID_LEN_MAX = 22;
        private const int NATIONAL_MOBILE_ID_LEN_MIN = 14;
        private const int NATIONAL_MOBILE_ID_LEN_MAX = 15;
        private const int SIGNAL_MIN = 0;
        private const int SIGNAL_MAX = 100;
        private const int AT_COMMAND_DELAY_MIN = 0;
        private const int AT_COMMAND_DELAY_MAX = 60000;
        private const int DATETIME_YEAR_MIN = 0;
        private const int DATETIME_YEAR_MAX = 99;
        private const int DATETIME_MON_MIN = 1;
        private const int DATETIME_MON_MAX = 12;
        private const int DATETIME_DAY_MIN = 1;
        private const int DATETIME_DAY_MAX = 31;
        private const int DATETIME_HOUR_MIN = 0;
        private const int DATETIME_HOUR_MAX = 23;
        private const int DATETIME_MINUTE_MIN = 0;
        private const int DATETIME_MINUTE_MAX = 59;
        private const int DATETIME_SECOND_MIN = 0;
        private const int DATETIME_SECOND_MAX = 59;
        private const int BUFFER_LAST_INDEX_MIN = 1;
        private const int BUFFER_LAST_INDEX_MAX = 20;
        private const int AT_COMMAND_DELAY_INVALID = -1;
        private const int SMS_SEND_SEND_INTERVAL_MAX = 10000;
        private const int SMS_SEND_SEND_INTERVAL_MIN = 100;
        private const int SMS_SEND_RETRY_TIMES_MAX = 10;
        private const int SMS_SEND_RETRY_TIMES_MIN = 1;
        private const int SMS_SEND_FAIL_CONSECUTIVE_MAX = 5;
        //End : Check Value
        //Initial Values
        private const int AT_COMMAND_DELAY_DEFAULT = 5000;
        private const bool SMS_SEND_DELIVERY_REPORT_DEFAULT = true;
        private const int SMS_SEND_SEND_INTERVAL_DEFAULT = 1000;
        private const int SMS_SEND_RETRY_TIMES_DEFAULT = 1;
        private const CommonDefinitions.SMS_VALIDITY SMS_SEND_VALIDITY_DEFAULT = CommonDefinitions.SMS_VALIDITY.MAX;
        private const int SMS_SEND_REFERENCE_DEFAULT = 0;
        private const string SMS_SEND_COUNTRY_CODE_DEFAULT = "+98";
        //End : Initial Values
        //Constants

    }
}

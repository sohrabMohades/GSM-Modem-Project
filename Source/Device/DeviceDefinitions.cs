using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        public enum ERROR_CODE
        {
            NO_ERROR,
            DLL_WRAPPER,            //any undef DllWrapper Layer
            INVALID_INPUT,          //Invalid value for input parameters
            DEVICE_COUNT,           //Device count error
            DEVICE_INDEX,           //Device index invalid
            DEVICE_NUMBER_GET,      //device number get has error
            DEVICE_NUMBER_SET,      //device number set has error
            IMEI,                   //IMEI get has error
            SIM_STATUS,             //SIM status get has error
            SIM_NUMBER,             //SIM Number get has error
            SIM_ID,                 //SIM ID get has error
            GSM_SIGNAL,             //GSM signal get has error
            SOFTWARE_VERSION,       //software version get has error
            HARDWARE_MODEL,         //device information get has error
            GSM_DATE_TIME_GET,      //GSM date time get has error
            GSM_DATE_TIME_SET,      //GSM date time set has error
            NETWORK_NAME_GET,       //Network name get has error
            NETWORK_NAME_SET,       //Network name auto select has error
            SMS_CENTER_GET,         //SMS center get has error
            SMS_CENTER_SET,         //SMS center set has error
            NATIONAL_MOBILE_ID,     //National mobile ID get has error
            SMS_TYPE_GET,           //SMS type get error
            SMS_TYPE_SET,           //SMS type set error
            CHAR_MODE_GET,          //Char mode get error
            CHAR_MODE_SET,          //Char mode set error
            AT_COMMAND_DELAY_SET,   //AT Command delay set error
            INBOX_PROPERTY,         //Inbox total space get error
            INBOX_ALARM_SET,        //Inbox alarm set error
            SEND_SMS_COMMON,        //Send SMS common error
            SEND_SMS_RESULT,        //Send SMS return invalid result string
            SEND_SMS_INPUT,         //Send SMS invalid Input parameters
            SEND_AT_COMMON,         //Send AT Command common error
            READ_INBOX_COMMON,      //Read Inbox common error
            DEVICE_SELECT_INDEX,    //Device Select By Index Error
            DEVICE_SELECT_NUMBER,   //Device Select By Device Number Error
            DEVICE_NUMBER,          //Device Number out of range or error
            EXECUTE_TIMEOUT,        //Execute DLL function timeout
            BUSY,                   //Device is Busy wait untill current work end
            INTERNAL_STATUS,        //current Status NOT in correct Internal Status
            GSM_STATUS,             //GSM Status fail
            DEVICE_NUMBER_CHANGE_NOT_ALLOW,//Device Number not allow change
            BUFFER_LAST_INDEX_GET,  //Buffer last index is invalid
            BUFFER_ANALYZE_PATTERN, //Buffer Analyze pattern
            UNKNOWN_ERROR           //Unknown error 
        }
        //-----------------Incomplete
        internal enum STATUS
        {
            INVALID,
            BASIC_LEVEL,
            SINGLE_DEVICE
        }
        //-----------------Incomplete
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
            LOADER,                 //Device Loader layer functions
            CONTROLLER,             //Device Controller layer functions
            COMPLEX_WORKFLOW,       //Complex workflow layer functions
            WORKFLOW,               //Standard workflow layer functions
            COMPLEX_WORKFLOW_SUB,   //Complex workflow sub layers functions
            WORKFLOW_SUB,           //Standard workflow sub layers functions
            BASE,                   //Base layer functions
            BASE_DLL_CALL,          //Base call Dll functions
            BASE_SUB,               //Base sub layers functions
            BUFFER_UPDATE,          //Buffer Update functions
            BUFFER_ANALYZE,         //Buffer Analyze functions
            BUFFER_CHECK,           //Buffer Check functions
            UNCLASSIFIED            //Unclassified functions
        }
        internal enum OPERATION_DELAY_MS
        {
            NO_DELAY = 0,
            BUFFER_UPDATE_CONTINUE = 0,
            BUFFER_UPDATE = 300,
            SHORT = 200,
            NORMAL_SHORT = 400,
            NORMAL_LONG = 600,
            LONG = 1000,
            AFTER_DEVICE_POWER_ON = 5000,
            AFTER_DEVICE_NUM_CHANGE = 10000,
        }
        internal enum TRY_COUNT
        {
            IS_CONNECT = 2,
            FAST = 3,
            NORMAL = 5,
            POWER = 10,
            NETWORK_DATA = 30,
            BUFFER_CHECK = 2,
            BUFFER_COUNT_TRY = 3
        }
        internal enum FAIL_LIMIT
        {
            NUM_ERROR = 3,
            DEVICE_NUM_ERROR = 2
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
        internal enum GSM_POWER_STATUS
        {
            UNKNOWN = -1,
            FAIL = 0,
            OFF = 1,
            STARTUP = 2,
            ON = 3,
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
            GSM_CONNECTION_AT_TEST,     //Modem AT connection is okey -> "AT"
            POWER_GET,                  //Power status get and Modem Is Ready (same reaction and same response) -> "(000D)OK(0000)" / "(000D)OK(0001)" / "(000D)OK(0002)"
            POWER_SET,                  //Power ON and Power OFF -> "(000A)OK"
            PDU_MODE_SET,               //PDU Mode set -> "AT+CMGF=0" => 0 : UDU mode (Persian support) , "AT+CMGF=1" => 1 : Text Mode (NOT Persian support)
            CHAR_TYPE_SET,              //Char type set -> "AT+CSCS="XXX"" ,XXX => GSM, HEX, IRA, PCCP437, 8859-1, UCS2
            HARDWARE_MODEL,             //Hardware model -> "MS_SMS1402.12.01" => hardwareModel = "1402.12.01"

            GSM_DATE_TIME_GET,          //"AT+CCLK?" find in message -> request command and GSM response : +CCLK: "04/01/01,00:24:49" 
            GSM_SIGNAL_GET,             //"AT+CSQ" find in message -> GSM Signal request, response : +CSQ: 21,1
            GSM_SIGNAL_RESPONSE,        //"+CSQ:" find in message -> GSM Signal request, response : +CSQ: 21,1
            USSD_REQUEST,               //"AT+CUSD=" find in message -> sample : AT+CUSD=1,"*140*11#",15 (USSD request)
            USSD_RESPONSE,              //"+CUSD:" find in message -> sample : +CUSD: 2, "...",72 (1 sample , there is some model respose)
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
            UNKOWN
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

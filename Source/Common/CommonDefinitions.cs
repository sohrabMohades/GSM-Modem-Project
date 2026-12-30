using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM.Core.Source.Common
{
    internal class CommonDefinitions
    {
        internal enum SIM_STATUS
        {
            UNKNOWN = 0,
            IDENTITY_ERROR = 1,
            PIN_PUK_ERROR = 2,
            READY = 3,
        }
        internal enum SMS_TYPE
        {
            UNKHOWN = 0,
            ENGLISH = 1,
            PERSIAN = 2
        }
        internal enum SMS_CHAR_MODE
        {
            UNKHOWN = 0,
            GSM = 1,
            HEX = 2,
            IRA = 3,
            PCCP437 = 4,
            _8859_1 = 5,
            UCS2 = 6
        }
        internal enum SMS_VALIDITY
        {
            _1HOUR = 1,
            _3HOUR = 2,
            _6HOUR = 3,
            _12HOUR = 4,
            _1DAY = 5,
            _1WEEK = 6,
            MAX = 7
        }
        internal enum SMS_DELETE_TYPE
        {
            SMS_INDEX = 0,
            SMS_READED = 1,
            SMS_READED_SENDED = 2,
            SMS_READED_SENDED_UNSENDED = 3,
            ALL_SMS = 4
        }

        internal const int NUMBER_INVALID = -1;
        internal const string STRING_INVALID = "";
    }
}

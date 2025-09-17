using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simpsons_6068
{
    class Exception1 : Exception
    {
        private string errormessageM;

        public Exception1()
            : base()
        {
            errormessageM = "";
        }

        public Exception1(string errormessage)
            : base(errormessage)
        {

            errormessageM = errormessage;

        }


        public string ErrorMessageM
        {
            get
            {
                return errormessageM;
            }

            set
            {
                errormessageM = value;
            }

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Exceptions
{
    public class FusionException : ApplicationException
    {
        public  string Info { get; set; }

        public FusionException(string info) {
            Info = info;
        }
    }
}

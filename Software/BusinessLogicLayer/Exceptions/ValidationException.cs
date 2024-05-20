using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Exceptions {
    public class ValidationException : FusionException {
        public ValidationException(string info) : base(info) {
        }
    }
}

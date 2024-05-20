using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Exceptions
{
    public class PdfGenerationException : FusionException
    {
        /// <summary>
        /// <Author>Nino Lončar</Author>
        /// </summary>
        public PdfGenerationException(string info) : base(info)
        {
        }
    }
}

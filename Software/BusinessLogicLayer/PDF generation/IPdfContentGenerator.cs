using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.PDF_generation
{
    /// <summary>
    /// <Author>Nino Lončar</Author>
    /// </summary>
    public interface IPdfContentGenerator
    {
        string GenerateContent();
    }
}

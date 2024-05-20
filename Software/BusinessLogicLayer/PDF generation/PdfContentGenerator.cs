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
    public abstract class PdfContentGenerator : IPdfContentGenerator
    {
        public abstract string GenerateContent();

        protected virtual string GenerateHeader()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<header>");
            sb.Append("<h1>Fusion</h1>");
            sb.Append("</header>");

            return sb.ToString();
        }

        protected abstract string GenerateBody();

        protected virtual string GenerateFooter()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<footer>");
            sb.Append("<div class=\"text-center\"> Kontaktirajte nas na <br>");
            sb.Append("fusion.project.management.app@gmail.com </div>");
            sb.Append("</footer>");

            return sb.ToString();
        }

        protected virtual string GenerateCssStyle()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<style>");
            sb.Append("* { margin: 0;}");
            sb.Append("body { margin: 0; font-size: 24px; font-family: 'Arial', sans-serif;}");
            sb.Append("header { background: #011e4a; font-size: 48px; color: white; text-align: center; margin-bottom: 20px}");
            sb.Append("h1 {text-allignment: center;}");
            sb.Append("footer { background: #011e4a; color: white; margin-top: 20px; padding: 20px; text-allign: center;}");
            sb.Append("span { margin-bottom: 50px;}");
            sb.Append("table { border-collapse: collapse; min-width: 80%; }");
            sb.Append("td { border-style: solid; border-color: dimgray; padding: 5px}");
            sb.Append(".horizontal-center {margin-left: auto; margin-right: auto;}");
            sb.Append(".text-center {text-align: center}");
            sb.Append(".margin-top {margin-top: 10px;}");
            sb.Append("</style>");

            return sb.ToString();
        }

    }
}

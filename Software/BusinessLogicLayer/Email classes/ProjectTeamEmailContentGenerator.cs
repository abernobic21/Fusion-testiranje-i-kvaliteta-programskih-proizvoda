using EmailTest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Email_classes
{
    /// <summary>
    /// <Author>Gabriel Vesel</Author>
    /// </summary>
    public class ProjectTeamEmailContentGenerator : EmailContentGenerator
    {
        private readonly string ProjectName;

        public ProjectTeamEmailContentGenerator(string projectName)
        {
            ProjectName = projectName;
        }
        public override MailMessage GenerateEmailContent()
        {
            MailMessage message = new MailMessage();
            message.Subject = "Poziv na projekt";
            string messageBody = "<html> <body>" + GenerateHeader() + GenerateBody() + GenerateFooter() + " </body></html>";
            message.IsBodyHtml = true;
            message.Body = messageBody;

            return message;
        }

        protected override string GenerateHeader()
        {
            string header;
            header = "<header>";
            header += " <h1> Poziv za pridruživanje projektu </h1>";
            header += "</header>";

            return header;
        }

        protected override string GenerateBody()
        {
            string body;
            body = $"Poštovani, pozvani ste da se pridružite projektu {ProjectName}";

            return body;
        }

        protected override string GenerateFooter()
        {
            string footer;
            footer = "<footer>";
            footer += "<br>";
            footer += $"<b>S poštovanjem, projektni vođa</b>";
            footer += "<br><br>";
            footer += "</footer>";

            return footer;
        }

        
    }
}

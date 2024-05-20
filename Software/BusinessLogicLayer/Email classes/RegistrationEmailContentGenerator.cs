using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EmailTest
{
    /// <summary>
    /// <Author>Gabriel Vesel</Author>
    /// </summary>
    internal class RegistrationEmailContentGenerator : EmailContentGenerator
    {
        public string ConfirmationCode { get; set; }
        public RegistrationEmailContentGenerator(string confirmationCode) {
            this.ConfirmationCode = confirmationCode;
        }

        public override MailMessage GenerateEmailContent()
        {
            MailMessage message = new MailMessage();
            
            message.Subject = "Registracijski kod";

            string messageBody ="<html> <body>"+ GenerateHeader() + GenerateBody() + GenerateFooter() + " </body></html>";

            message.IsBodyHtml = true;
            message.Body = messageBody;


            return message;
        }

        protected override string GenerateHeader()
        {

            string header;
            header = "<header>";
            header += " <h1> Registracijski kod </h1>";
            header += "</header>";

            return header;


        }

        protected override string GenerateBody()
        {
            string body;

            body = $"Vaš kod je {ConfirmationCode}";

            return body;

        }

        protected override string GenerateFooter()
        {
            string footer;

            footer = "<footer>";
            footer += "<br>";
            footer += "<b>Vaš Fusion.</b>";
            footer += "<br><br>";
            footer += "</footer>";

            return footer;
        }


    }
}

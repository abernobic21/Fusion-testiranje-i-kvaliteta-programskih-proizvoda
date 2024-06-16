using EmailTest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Email_classes {
    
    public class AccountLockedEmailContentGenerator : EmailContentGenerator {

        protected override string GenerateHeader() {

            string header;
            header = "<header>";
            header += " <h1> Vaš korisnički račun je blokiran </h1>";
            header += "</header>";

            return header;

        }

        protected override string GenerateBody() {
            return "Zbog više neuspješnih pokušaja prijave Vaš račun je blokran. Za aktivaciju računa kontaktirajte <a href='mailto:fusion.project.management.app@gmail.com'>fusion.project.management.app@gmail.com</a>.";
        }

        protected override string GenerateFooter() {
            string footer;

            footer = "<footer>";
            footer += "<br>";
            footer += "<b>Vaš Fusion.</b>";
            footer += "<br><br>";
            footer += "</footer>";

            return footer;
        }

        public override MailMessage GenerateEmailContent() {
            MailMessage message = new MailMessage();

            message.Subject = "Blokirani račun";

            string messageBody = "<html> <body>" + GenerateHeader() + GenerateBody() + GenerateFooter() + " </body></html>";

            message.IsBodyHtml = true;
            message.Body = messageBody;


            return message;
        }
    }

}

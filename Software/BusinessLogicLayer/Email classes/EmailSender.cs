using BusinessLogicLayer.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace EmailTest
{
    /// <summary>
    /// <Author>Gabriel Vesel</Author>
    /// </summary>
    public class EmailSender
    {
        private string FromMailAdress;

        public IEmailContentGenerator EmailContentGenerator { get; set; }

        public EmailSender(IEmailContentGenerator emailContentGenerator) {
            
            FromMailAdress = "fusion.project.management.app@gmail.com";
            EmailContentGenerator = emailContentGenerator;

        }
        public void SendEmail(string toMailAdress)
        {

            try
            {

                SmtpClient smtp = new SmtpClient();

                MailMessage message = EmailContentGenerator.GenerateEmailContent();
                message.From = new MailAddress(FromMailAdress);
                message.To.Add(new MailAddress(toMailAdress));

                smtp.Port = 587;
                smtp.Host = "smtp.gmail.com";
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential("fusion.project.management.app@gmail.com", "gnvp qzib izek lzra");
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

                smtp.Send(message);
            }
            catch {
                throw new EmailException("Greška kod slanja maila. Provjerite internet vezu i probajte ponovno.");
            }
        }

    }
}

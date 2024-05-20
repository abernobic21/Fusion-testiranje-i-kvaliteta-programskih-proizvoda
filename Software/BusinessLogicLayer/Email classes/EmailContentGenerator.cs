using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace EmailTest
{
    /// <summary>
    /// <Author>Gabriel Vesel</Author>
    /// </summary>
    public abstract class EmailContentGenerator : IEmailContentGenerator
    {
        public abstract MailMessage GenerateEmailContent();

        protected abstract string GenerateHeader();

        protected abstract string GenerateBody();

        protected abstract string GenerateFooter();


    }
}

using System.Net.Mail;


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

using BusinessLogicLayer.Email_classes;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.PDF_generation;
using EmailTest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BusinessLogic.IntegrationTests.Email_classes {
    public class EmailSender_Tests {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("abc")]
        [InlineData("123")]
        [InlineData("!%$#%")]
        [InlineData("gmail.com")]
        [InlineData("email.com")] 
        [InlineData("email@.com")]
        [InlineData(".com")]
        public void SendEmail_GivenInvalidAddress_ThrowsException(string toEmailAddress) {
            //Arrange
            ProjectTeamEmailContentGenerator emailContentGenerator = new ProjectTeamEmailContentGenerator("Projekt");
            EmailSender emailSender = new EmailSender(emailContentGenerator);

            //Act
            Action act = () => { emailSender.SendEmail(toEmailAddress); };

            //Assert
            Assert.Throws<EmailException>(act);
        }
    }
}

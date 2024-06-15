using BusinessLogicLayer.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BusinessLogic.UnitTests.Authentication {
    public class GoogleAuthenticator_Tests {
        
        [Fact]
        public void GenerateGoogleAuthenticatorUri_GivenValidData_ReturnsUri() {
            //Arrange
            string issuer = "issuer";
            string accountTitle = "Title";
            byte[] secretKey = null;
            GoogleAuthenticator googleAuth = new GoogleAuthenticator(issuer, accountTitle, secretKey);
            string uri;
            string expectedUri = $"otpauth://totp/{issuer}:{accountTitle}?secret={secretKey}&issuer={issuer}&algorithm=SHA1&digits=6&period=30";
            
            //Act
            uri = googleAuth.GenerateGoogleAuthenticatorUri();

            //Assert
            Assert.Equal(expectedUri, uri);
        }

    }
}

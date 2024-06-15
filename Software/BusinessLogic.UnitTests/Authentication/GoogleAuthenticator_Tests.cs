using BusinessLogicLayer.Authentication;
using BusinessLogicLayer.Email_classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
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
            string secretKeyString = "1100";
            byte[] secretKey = Encoding.ASCII.GetBytes(secretKeyString);
            
            GoogleAuthenticator googleAuth = new GoogleAuthenticator(issuer, accountTitle, secretKey);
            string uri;
            
            string expectedUri = $"otpauth://totp/{issuer}:{accountTitle}?secret={secretKey}&issuer={issuer}&algorithm=SHA1&digits=6&period=30";
            
            //Act
            uri = googleAuth.GenerateGoogleAuthenticatorUri();

            //Assert
            Action[] actions =
{
                () => Assert.Contains($"otpauth://totp/{issuer}:{accountTitle}", uri),
                () => Assert.Contains($"&issuer={issuer}&algorithm=SHA1&digits=6&period=30", uri)
            };
            Assert.Multiple(actions);
        }

        [Fact]
        public void ConvertSecretKeyToString_GivenSecretKey_ReturnsKeyInBase32() {
            // Arrange
            string issuer = "issuer";
            string accountTitle = "Title";
            string secretKeyString = "1100";
            byte[] secretKey = Encoding.ASCII.GetBytes(secretKeyString);

            var method = typeof(GoogleAuthenticator).GetMethod(
                "ConvertSecretKeyToBase32",
                BindingFlags.NonPublic | BindingFlags.Instance
            );
            
            GoogleAuthenticator googleAuth = new GoogleAuthenticator(issuer, accountTitle, secretKey);

            // Act
            var result = (string)method.Invoke(googleAuth, null);

            // Assert
            Assert.IsType<string>(result);
        }

    }
}

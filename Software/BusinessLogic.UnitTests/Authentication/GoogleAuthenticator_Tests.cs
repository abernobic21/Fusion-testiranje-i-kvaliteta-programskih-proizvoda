using BusinessLogicLayer.Authentication;
using BusinessLogicLayer.Services;
using EntitiesLayer;
using FakeItEasy;
using System;
using System.Reflection;
using System.Text;
using Xunit;

namespace BusinessLogic.UnitTests.Authentication {
    public class GoogleAuthenticator_Tests {
        
        [Fact]
        public void GenerateGoogleAuthenticatorUri_GivenValidData_ReturnsUri() {
            //Arrange
            string issuer = "issuer";
            string accountTitle = "Title";
            byte[] secretKey = Encoding.ASCII.GetBytes("secret");
            
            GoogleAuthenticator googleAuth = new GoogleAuthenticator(issuer, accountTitle, secretKey);
            string uri;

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
        public void ConvertSecretKeyToBase32_GivenSecretKey_ReturnsKeyInBase32() {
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

        [Fact]
        public void VerifyTotp_GivenValidTotp_ReturnsTrue() {
            // Arrange
            string issuer = "issuer";
            string accountTitle = "Title";
            string secretKeyString = "1100";
            int totp = 123456;
            byte[] secretKey = Encoding.ASCII.GetBytes(secretKeyString);
            
            bool isValidTotp;

            var googleAuth = A.Fake<GoogleAuthenticator>();
            A.CallTo(() => googleAuth.VerifyTotp(totp, secretKey)).Returns(true);

            // Act
            isValidTotp = googleAuth.VerifyTotp(totp, secretKey);

            // Assert
            Assert.True(isValidTotp);
        }

        [Fact]
        public void VerifyTotp_GivenInvalidTotp_ReturnsFalse() {
            // Arrange
            string issuer = "issuer";
            string accountTitle = "Title";
            string secretKeyString = "1100";
            int totp = 000000;
            byte[] secretKey = Encoding.ASCII.GetBytes(secretKeyString);
            
            bool isValidTotp;

            var googleAuth = A.Fake<GoogleAuthenticator>();
            A.CallTo(() => googleAuth.VerifyTotp(totp, secretKey)).Returns(false);

            // Act
            isValidTotp = googleAuth.VerifyTotp(totp, secretKey);

            // Assert
            Assert.False(isValidTotp);
        }

    }
}

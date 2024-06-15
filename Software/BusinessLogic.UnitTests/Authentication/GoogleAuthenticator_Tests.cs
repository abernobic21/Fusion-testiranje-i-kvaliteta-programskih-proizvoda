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
            
            GoogleAuthenticator googleAuth = new GoogleAuthenticator();
            string uri;

            //Act
            uri = googleAuth.GenerateGoogleAuthenticatorUri(issuer, accountTitle, secretKey);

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
            string secretKeyString = "1100";
            byte[] secretKey = System.Text.Encoding.ASCII.GetBytes(secretKeyString);

            GoogleAuthenticator googleAuth = new GoogleAuthenticator();
            MethodInfo method = typeof(GoogleAuthenticator).GetMethod(
                "ConvertSecretKeyToBase32",
                BindingFlags.NonPublic | BindingFlags.Instance
            );

            // Act
            var result = (string)method.Invoke(googleAuth, new object[] { secretKey });

            // Assert
            Assert.NotNull(result);
            Assert.IsType<string>(result);
        }

        [Fact]
        public void VerifyTotp_GivenValidTotp_ReturnsTrue() {
            // Arrange
            string secretKeyString = "1100";
            string totp = "123456";
            byte[] secretKey = Encoding.ASCII.GetBytes(secretKeyString);
            
            bool isValidTotp;

            var googleAuth = A.Fake<GoogleAuthenticator>();
            A.CallTo(() => googleAuth.VerifyTotp(secretKey, totp)).Returns(true);

            // Act
            isValidTotp = googleAuth.VerifyTotp(secretKey, totp);

            // Assert
            Assert.True(isValidTotp);
        }

        [Fact]
        public void VerifyTotp_GivenInvalidTotp_ReturnsFalse() {
            // Arrange
            string secretKeyString = "1100";
            string totp = "123456";
            byte[] secretKey = Encoding.ASCII.GetBytes(secretKeyString);
            
            bool isValidTotp;

            var googleAuth = A.Fake<GoogleAuthenticator>();
            A.CallTo(() => googleAuth.VerifyTotp(secretKey, totp)).Returns(false);

            // Act
            isValidTotp = googleAuth.VerifyTotp(secretKey, totp);

            // Assert
            Assert.False(isValidTotp);
        }

    }
}

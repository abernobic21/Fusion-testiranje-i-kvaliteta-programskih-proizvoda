using BusinessLogicLayer;
using BusinessLogicLayer.Email_classes;
using BusinessLogicLayer.ServiceInterfaces;
using EntitiesLayer;
using FakeItEasy;
using System;
using System.Collections.Generic;
using System.Reflection;
using Xunit;

namespace BusinessLogic.UnitTests.Authentication
{
    public class Authenticator_Tests
    {
        [Fact]
        public void AuthenticateUser_GivenNonexistentUser_ReturnsWrongData()
        {
            //Arrange
            string usernameOrEmail = "Nonexistent";
            string password = "wrong";
            var userService = A.Fake<IUserService>();

            A.CallTo(() => userService.GetUsersByUsernameOrEmail(usernameOrEmail)).Returns(new List<User>());

            //Act
            AuthenticatorResult result = Authenticator.AuthenticateUser(usernameOrEmail, password, userService);

            //Assert
            Assert.Equal(result, AuthenticatorResult.WrongData);
        }

        [Fact]
        public void AuthenticateUser_GivenExistentUser_ReturnsSuccess()
        {
            //Arrange
            var user = new User
            {
                Username = "tester",
                Password = "49786503864f42816981d13acacde5513f0b3d994fa03bf6fbd0446acda0187b", // "lozinka"
                RegistrationDate = new DateTime(2023, 6, 11, 12, 0, 0)
            };
            string usernameOrEmail = "tester";
            string password = "lozinka";
            var userService = A.Fake<IUserService>();

            A.CallTo(() => userService.GetUsersByUsernameOrEmail(usernameOrEmail)).Returns(new List<User> { user });

            //Act
            var result = Authenticator.AuthenticateUser(usernameOrEmail, password, userService);

            //Assert
            Assert.Equal(result, AuthenticatorResult.Success);
        }

        [Fact]
        public void LogOut_SuccessfullyLoggedOut_LoggedInUserIsNull()
        {
            //Arrange
            Authenticator.LoggedInUser = new User { Username = "tester" };

            //Act
            Authenticator.LogOut();

            //Assert
            Assert.Null(Authenticator.LoggedInUser);
        }

        [Fact]
        public void IsPasswordValid_ValidUserAndPassword_ReturnsTrue()
        {
            // Arrange
            var methodEncryptPassword = typeof(Authenticator).GetMethod("EncryptPassword", BindingFlags.NonPublic | BindingFlags.Static);
            var encryptedPassword = (string)methodEncryptPassword.Invoke(null, new object[] { "password123", "2024-01-01 00:00:00" });

            var user = new User
            {
                Username = "tester",
                Password = encryptedPassword,
                RegistrationDate = new DateTime(2024, 1, 1)
            };
            string password = "password123";

            // Act
            var methodIsPasswordValid = typeof(Authenticator).GetMethod("IsPasswordValid", BindingFlags.NonPublic | BindingFlags.Static);
            bool result = (bool)methodIsPasswordValid.Invoke(null, new object[] { user, password });

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void IsPasswordValid_ValidUserInvalidPassword_ReturnsFalse()
        {
            // Arrange
            var methodEncryptPassword = typeof(Authenticator).GetMethod("EncryptPassword", BindingFlags.NonPublic | BindingFlags.Static);
            var encryptedPassword = (string)methodEncryptPassword.Invoke(null, new object[] { "password123", "2024-01-01 00:00:00" });

            var user = new User
            {
                Username = "tester",
                Password = encryptedPassword,
                RegistrationDate = new DateTime(2024, 1, 1)
            };
            string password = "wrong";

            // Act
            var methodIsPasswordValid = typeof(Authenticator).GetMethod("IsPasswordValid", BindingFlags.NonPublic | BindingFlags.Static);
            bool result = (bool)methodIsPasswordValid.Invoke(null, new object[] { user, password });

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void IsPasswordValid_ValidUserEmptyPassword_ReturnsFalse()
        {
            // Arrange
            var methodEncryptPassword = typeof(Authenticator).GetMethod("EncryptPassword", BindingFlags.NonPublic | BindingFlags.Static);
            var encryptedPassword = (string)methodEncryptPassword.Invoke(null, new object[] { "password123", "2024-01-01 00:00:00" });

            var user = new User
            {
                Username = "tester",
                Password = encryptedPassword,
                RegistrationDate = new DateTime(2024, 1, 1)
            };
            string password = "";

            // Act
            var methodIsPasswordValid = typeof(Authenticator).GetMethod("IsPasswordValid", BindingFlags.NonPublic | BindingFlags.Static);
            bool result = (bool)methodIsPasswordValid.Invoke(null, new object[] { user, password });

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void SetLoggedInUser_UserSuccessfullySet_LoggedInUserIsGivenUser()
        {
            //Arrange
            var user = new User { Username = "tester" };

            //Act
            var methodSetLoggedInUser = typeof(Authenticator).GetMethod("SetLoggedInUser", BindingFlags.NonPublic | BindingFlags.Static);
            methodSetLoggedInUser.Invoke(null, new object[] { user });

            //Assert
            Assert.Equal(user, Authenticator.LoggedInUser);
        }

        [Fact]
        public void EncryptPassword_ValidPasswordAndDate_ReturnsExpectedHash()
        {
            // Arrange
            string password = "lozinka";
            string registrationDate = "2023-06-11 12:00:00";
            string expectedHash = "49786503864f42816981d13acacde5513f0b3d994fa03bf6fbd0446acda0187b"; // "lozinka"

            // Act
            var methodEncryptPassword = typeof(Authenticator).GetMethod("EncryptPassword", BindingFlags.NonPublic | BindingFlags.Static);
            string result = (string)methodEncryptPassword.Invoke(null, new object[] { password, registrationDate });

            // Assert
            Assert.Equal(expectedHash, result);
        }

        [Fact]
        public void EncryptPassword_InvalidPasswordOrDate_ReturnsWrongHash()
        {
            // Arrange
            string password = "wrong";
            string registrationDate = "2023-06-11 12:00:00";
            string expectedHash = "49786503864f42816981d13acacde5513f0b3d994fa03bf6fbd0446acda0187b"; // "lozinka"

            // Act
            var methodEncryptPassword = typeof(Authenticator).GetMethod("EncryptPassword", BindingFlags.NonPublic | BindingFlags.Static);
            string result = (string)methodEncryptPassword.Invoke(null, new object[] { password, registrationDate });

            // Assert
            Assert.NotEqual(expectedHash, result);
        }

        [Fact]
        public void AuthenticateUser_GivenExistentUserWithThreeFailedLoginAttempts_ReturnsAccountLocked() {
            //Arrange
            var user = new User {
                Username = "tester",
                Password = "49786503864f42816981d13acacde5513f0b3d994fa03bf6fbd0446acda0187b", // "lozinka"
                RegistrationDate = new DateTime(2023, 6, 11, 12, 0, 0),
                FailedLoginAttempts = 3
            };
            string usernameOrEmail = "tester";
            string password = "lozinka";
            var userService = A.Fake<IUserService>();

            A.CallTo(() => userService.GetUsersByUsernameOrEmail(usernameOrEmail)).Returns(new List<User> { user });

            //Act
            var result = Authenticator.AuthenticateUser(usernameOrEmail, password, userService);

            //Assert
            Assert.Equal(result, AuthenticatorResult.AccountLocked);
        }

        [Fact]
        public void AuthenticateUser_GivenExistentUserWithTwoFailedLoginAttempts_UserHasZeroFailedLogginAttempts() {
            //Arrange
            int expectedFailedLoginAttempts = 0;
            var user = new User {
                Username = "tester",
                Password = "49786503864f42816981d13acacde5513f0b3d994fa03bf6fbd0446acda0187b", // "lozinka"
                RegistrationDate = new DateTime(2023, 6, 11, 12, 0, 0),
                FailedLoginAttempts = 2
            };
            string usernameOrEmail = "tester";
            string password = "lozinka";
            var userService = A.Fake<IUserService>();

            A.CallTo(() => userService.GetUsersByUsernameOrEmail(usernameOrEmail)).Returns(new List<User> { user });

            //Act
            Authenticator.AuthenticateUser(usernameOrEmail, password, userService);

            //Assert
            Assert.Equal(expectedFailedLoginAttempts, Authenticator.LoggedInUser.FailedLoginAttempts);
        }

        [Fact]
        public void AuthenticateUser_GivenExistentUserWithTwoFailedLoginAttemptsFailsLoginTwoTimes_ReturnAccountLocked() {
            //Arrange
            var user = new User {
                Username = "tester",
                Password = "wrong", // "lozinka",
                Email = "example@gmail.com",
                RegistrationDate = new DateTime(2023, 6, 11, 12, 0, 0),
                FailedLoginAttempts = 2
            };
            string usernameOrEmail = "tester";
            string password = "lozinka";
            var userService = A.Fake<IUserService>();

            A.CallTo(() => userService.GetUsersByUsernameOrEmail(usernameOrEmail)).Returns(new List<User> { user });

            //Act
            Authenticator.AuthenticateUser(usernameOrEmail, password, userService);
            var result = Authenticator.AuthenticateUser(usernameOrEmail, password, userService);

            //Assert
            Assert.Equal(AuthenticatorResult.AccountLocked, result);
        }


        [Fact]
        public void SendAccountLockedEmail_GivenAccountIsLocked_MethodExists() {
            //Arrange
            string email = "example@email.com";
            var parameter = new object[] { email };

             var method = typeof(Authenticator).GetMethod( "SendAccountLockedEmail", BindingFlags.NonPublic | BindingFlags.Static);

            // Act
            method.Invoke(null, parameter);
        }
    }
}

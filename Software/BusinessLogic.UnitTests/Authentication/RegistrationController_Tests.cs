using BusinessLogicLayer.Authentication;
using BusinessLogicLayer.Encrypting;
using BusinessLogicLayer.ServiceInterfaces;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.ValidationInterfaces;
using EntitiesLayer;
using FakeItEasy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BusinessLogic.UnitTests.Authentication {
    public class RegistrationController_Tests {
       
        [Fact]
        public void BeginRegistration_UsernameAndEmailAreAvailable_ReturnsTrue() {

            // Arrange
            var user = new User {
                Username = "AvailableName",
                Email = "AvailableEmail@example.com"
            };

            var userDataValidator = A.Fake<IUserDataValidator>();
            A.CallTo(() => userDataValidator.CheckUsernameAvailability(user.Username)).Returns(true);
            A.CallTo(() => userDataValidator.CheckEmailAvailability(user.Email)).Returns(true);

            var registrationController = new RegistrationController(null, userDataValidator, null);

            //Act
            bool result = registrationController.BeginRegistration(user);

            //Assert
            Assert.True(result);
        }

        [Fact]
        public void BeginRegistration_UsernameAndEmailAreUnavailable_ReturnsFalse() {

            // Arrange
            var user = new User {
                Username = "UnavailableName",
                Email = "UnavailableEmail@example.com"
            };

            var userDataValidator = A.Fake<IUserDataValidator>();
            A.CallTo(() => userDataValidator.CheckUsernameAvailability(user.Username)).Returns(false);
            A.CallTo(() => userDataValidator.CheckEmailAvailability(user.Email)).Returns(false);

            var registrationController = new RegistrationController(null, userDataValidator, null);

            //Act
            bool result = registrationController.BeginRegistration(user);

            //Assert
            Assert.False(result);
        }

        [Fact]
        public void BeginRegistration_UsernameIsUnavailable_ReturnsFalse() {

            // Arrange
            var user = new User {
                Username = "UnavailableName",
                Email = "AvailableEmail@example.com"
            };

            var userDataValidator = A.Fake<IUserDataValidator>();
            A.CallTo(() => userDataValidator.CheckUsernameAvailability(user.Username)).Returns(false);
            A.CallTo(() => userDataValidator.CheckEmailAvailability(user.Email)).Returns(true);

            var registrationController = new RegistrationController(null, userDataValidator, null);

            //Act
            bool result = registrationController.BeginRegistration(user);

            //Assert
            Assert.False(result);
        }

        [Fact]
        public void BeginRegistration_EmailIsUnavailable_ReturnsFalse() {

            // Arrange
            var user = new User {
                Username = "AvailableName",
                Email = "UnavailableEmail@example.com"
            };

            var userDataValidator = A.Fake<IUserDataValidator>();
            A.CallTo(() => userDataValidator.CheckUsernameAvailability(user.Username)).Returns(true);
            A.CallTo(() => userDataValidator.CheckEmailAvailability(user.Email)).Returns(false);

            var registrationController = new RegistrationController(null, userDataValidator, null);

            //Act
            bool result = registrationController.BeginRegistration(user);

            //Assert
            Assert.False(result);
        }

        [Fact]
        public void FinishRegistration_ValidConfirmationCode_ReturnsTrue() {

            // Arrange
            var userService = A.Fake<IUserService>();
            var passwordEncrypter = A.Fake<IPasswordEncrypter>();

            var registrationController = new RegistrationController(passwordEncrypter, null, userService);

            var expectedConfirmationCode = typeof(RegistrationController).GetField("_confirmationCode", BindingFlags.NonPublic | BindingFlags.Instance);
            expectedConfirmationCode.SetValue(registrationController, "123456");

            var confirmationCode = "123456";
            var user = new User { 
                Username = "username",
                Password = "password"
            };

            A.CallTo(() => userService.AddUser(user)).Returns(1);

            //Act
            bool result = registrationController.FinishRegistration(confirmationCode, user);

            //Assert
            Assert.True(result);
        }

        [Fact]
        public void FinishRegistration_InvalidConfirmationCode_ReturnsFalse() {

            // Arrange
            var userService = A.Fake<IUserService>();
            var passwordEncrypter = A.Fake<IPasswordEncrypter>();

            var registrationController = new RegistrationController(passwordEncrypter, null, userService);

            var expectedConfirmationCode = typeof(RegistrationController).GetField("_confirmationCode", BindingFlags.NonPublic | BindingFlags.Instance);
            expectedConfirmationCode.SetValue(registrationController, "123456");

            var confirmationCode = "000000";
            var user = new User {
                Username = "username",
                Password = "password"
            };

            A.CallTo(() => userService.AddUser(user)).Returns(1);

            //Act
            bool result = registrationController.FinishRegistration(confirmationCode, user);

            //Assert
            Assert.False(result);
        }

        [Fact]
        public void FinishRegistration_UserIsntAdded_ReturnsFalse() {

            // Arrange
            var userService = A.Fake<IUserService>();
            var passwordEncrypter = A.Fake<IPasswordEncrypter>();

            var registrationController = new RegistrationController(passwordEncrypter, null, userService);

            var expectedConfirmationCode = typeof(RegistrationController).GetField("_confirmationCode", BindingFlags.NonPublic | BindingFlags.Instance);
            expectedConfirmationCode.SetValue(registrationController, "123456");

            var confirmationCode = "123456";
            var user = new User {
                Username = "username",
                Password = "password"
            };

            A.CallTo(() => userService.AddUser(user)).Returns(0);

            //Act
            bool result = registrationController.FinishRegistration(confirmationCode, user);

            //Assert
            Assert.False(result);
        }
    }
}

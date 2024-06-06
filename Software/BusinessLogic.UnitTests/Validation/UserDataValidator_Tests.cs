using BusinessLogicLayer.Encrypting;
using BusinessLogicLayer.ServiceInterfaces;
using BusinessLogicLayer.Validation;
using EntitiesLayer;
using FakeItEasy;
using System;
using System.Linq;
using Xunit;

namespace BusinessLogic.UnitTests.Validation
{
	public class UserDataValidator_Tests
	{
		[Fact]
		public void CheckUsernameAvailability_UsernameIsAvailable_ReturnsTrue()
		{
			// Arrange
			string username = "ime";

			var userService = A.Fake<IUserService>();
			A.CallTo(() => userService.GetUserByUsername(username)).Returns(null);

			var userDataValidator = new UserDataValidator(userService);

			// Act
			bool result = userDataValidator.CheckUsernameAvailability(username);

			// Assert
			Assert.True(result);
		}

		[Fact]
		public void CheckUsernameAvailability_UsernameIsNotAvailable_ReturnsFalse()
		{
			// Arrange
			string username = "ime";
			var userWithUsername = new User {Username=username};

			var userService = A.Fake<IUserService>();
			A.CallTo(() => userService.GetUserByUsername(username)).Returns(userWithUsername);

			var userDataValidator = new UserDataValidator(userService);

			// Act
			bool result = userDataValidator.CheckUsernameAvailability(username);

			// Assert
			Assert.False(result);
		}

		[Fact]
		public void CheckEmailAvailability_EmailIsAvailable_ReturnsTrue()
		{
			// Arrange
			string email = "email@domena.com";

			var userService = A.Fake<IUserService>();
			A.CallTo(() => userService.GetUserByEmail(email)).Returns(null);

			var userDataValidator = new UserDataValidator(userService);

			// Act
			bool result = userDataValidator.CheckEmailAvailability(email);

			// Assert
			Assert.True(result);
		}

		[Fact]
		public void CheckEmailAvailability_EmailIsNotAvailable_ReturnsFalse()
		{
			// Arrange
			string email = "email@domena.com";
			var userWithEmail = new User { Email = email };

			var userService = A.Fake<IUserService>();
			A.CallTo(() => userService.GetUserByEmail(email)).Returns(userWithEmail);

			var userDataValidator = new UserDataValidator(userService);

			// Act
			bool result = userDataValidator.CheckEmailAvailability(email);

			// Assert
			Assert.False(result);
		}

		[Fact]
		public void CheckIsPasswordEqualToCurrent_PasswordAreEqual_ReturnsTrue()
		{
			// Arrange
			string password = "lozinka123";
			string hashedPassword = "hashiranaLozinka";

			var registrationDate = DateTime.Now;
			var userWithPassword = new User {RegistrationDate= registrationDate,Password= hashedPassword};

			var passwordEncrypter = A.Fake<IPasswordEncrypter>();
			A.CallTo(() => passwordEncrypter.Encrypt(password, registrationDate.ToString("yyyy-MM-dd HH:mm:ss"))).Returns(hashedPassword);
			var userService = A.Fake<IUserService>();

			var userDataValidator = new UserDataValidator(userService);

			// Act
			bool result = userDataValidator.CheckIsPasswordEqualToCurrent(passwordEncrypter,password,userWithPassword);

			// Assert
			Assert.True(result);
		}

		[Fact]
		public void CheckIsPasswordEqualToCurrent_PasswordAreNotEqual_ReturnsFalse()
		{
			// Arrange
			string newPassword = "lozinka123";
			string newHashedPassword = "hashiranaLozinka";
			string originalHashedPassword = "hashiranaLozinka2";

			var registrationDate = DateTime.Now;
			var userWithPassword = new User { RegistrationDate = registrationDate, Password = originalHashedPassword };

			var passwordEncrypter = A.Fake<IPasswordEncrypter>();
			A.CallTo(() => passwordEncrypter.Encrypt(newPassword, registrationDate.ToString("yyyy-MM-dd HH:mm:ss"))).Returns(newHashedPassword);
			var userService = A.Fake<IUserService>();

			var userDataValidator = new UserDataValidator(userService);

			// Act
			bool result = userDataValidator.CheckIsPasswordEqualToCurrent(passwordEncrypter, newPassword, userWithPassword);

			// Assert
			Assert.False(result);
		}

	}
}

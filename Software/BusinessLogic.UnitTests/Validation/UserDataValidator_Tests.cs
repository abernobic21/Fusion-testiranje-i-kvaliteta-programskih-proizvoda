using BusinessLogicLayer.ServiceInterfaces;
using BusinessLogicLayer.Validation;
using EntitiesLayer;
using FakeItEasy;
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


	}
}

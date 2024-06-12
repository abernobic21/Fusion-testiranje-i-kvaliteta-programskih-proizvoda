using BusinessLogicLayer;
using BusinessLogicLayer.ServiceInterfaces;
using EntitiesLayer;
using FakeItEasy;
using System;
using System.Collections.Generic;
using Xunit;

namespace BusinessLogic.UnitTests.Authentication
{
    public class Authenticator_Tests
    {
        [Fact]
        public void AuthenticateUser_GivenNonexistentUser_ReturnsFalse()
        {
            //Arrange
            string usernameOrEmail = "Nonexistent";
            string password = "wrong";
            var userService = A.Fake<IUserService>();

            A.CallTo(() => userService.GetUsersByUsernameOrEmail(usernameOrEmail)).Returns(new List<User>());

            //Act
            var result = Authenticator.AuthenticateUser(usernameOrEmail, password, userService);

            //Assert
            Assert.False(result);
        }

        [Fact]
        public void AuthenticateUser_GivenExistentUser_ReturnsTrue()
        {
            //Arrange
            var user = new User
            {
                Username = "tester",
                Password = "49786503864f42816981d13acacde5513f0b3d994fa03bf6fbd0446acda0187b",
                RegistrationDate = new DateTime(2023, 6, 11, 12, 0, 0)
            };
            string usernameOrEmail = "tester";
            string password = "lozinka";
            var userService = A.Fake<IUserService>();

            A.CallTo(() => userService.GetUsersByUsernameOrEmail(usernameOrEmail)).Returns(new List<User> { user });

            //Act
            var result = Authenticator.AuthenticateUser(usernameOrEmail, password, userService);

            //Assert
            Assert.True(result);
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
    }
}

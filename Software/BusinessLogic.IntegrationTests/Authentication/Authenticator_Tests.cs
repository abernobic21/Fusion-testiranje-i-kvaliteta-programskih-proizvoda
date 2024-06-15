using BusinessLogicLayer;
using EntitiesLayer;
using System.Reflection;
using Xunit;

namespace BusinessLogic.IntegrationTests.Authentication
{
    public class Authenticator_Tests
    {
        public Authenticator_Tests()
        {
            DatabaseHelper.ResetDatabase();
        }

        [Fact]
        public void LogOut_GivenUserIsLoggedIn_LoggedInUserIsNull()
        {
            //Arrange
            var user = new User
            {
                Id = 1,
                Username = "Marko"
            };
            Authenticator.LoggedInUser = user;

            //Act
            Authenticator.LogOut();

            //Assert
            Assert.Null(Authenticator.LoggedInUser);
        }

        [Fact]
        public void LogOut_GivenNoUserIsLoggedIn_LoggedInUserIsNull()
        {
            //Act
            Authenticator.LogOut();

            //Assert
            Assert.Null(Authenticator.LoggedInUser);
        }

        [Fact]
        public void SetLoggedInUser_GivenValidUserData_LoggedInUserSet()
        {
            //Arrange
            var user = new User
            {
                Id = 1,
                Username = "Marko"
            };
            var methodSetLoggedInUser = typeof(Authenticator).GetMethod("SetLoggedInUser", BindingFlags.NonPublic | BindingFlags.Static);

            //Act
            methodSetLoggedInUser.Invoke(null, new object[] { user });

            //Assert
            Assert.NotNull(Authenticator.LoggedInUser);
        }
    }
}

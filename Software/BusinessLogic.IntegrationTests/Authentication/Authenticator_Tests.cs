using BusinessLogicLayer;
using EntitiesLayer;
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
    }
}

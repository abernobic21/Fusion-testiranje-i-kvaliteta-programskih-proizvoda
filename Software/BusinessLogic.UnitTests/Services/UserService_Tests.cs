using BusinessLogicLayer.Services;
using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using FakeItEasy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xunit;

namespace BusinessLogic.UnitTests.Services
{
    public class UserService_Tests
    {
        [Fact]
        public void GetUsersByUsernameOrEmail_GivenNonexistentUser_ReturnEmptyList()
        {
            var users = new List<User>();
            string usernameOrEmail = "invalid";

            var userRepository = A.Fake<IUserRepository>();
            A.CallTo(() => userRepository.GetUserByNameOrEmail(usernameOrEmail)).Returns(users.AsQueryable());

            var userService = new UserService(userRepository);

            //	Act
            var result = userService.GetUsersByUsernameOrEmail(usernameOrEmail);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetUsersByUsernameOrEmail_GivenValidUsername_ReturnListWithOneUser()
        {
            var user = new User { Username = "novi" };
            var users = new List<User>() { user };
            string username = "novi";

            var userRepository = A.Fake<IUserRepository>();
            A.CallTo(() => userRepository.GetUserByNameOrEmail(username)).Returns(users.AsQueryable());

            var userService = new UserService(userRepository);

            //	Act
            var result = userService.GetUsersByUsernameOrEmail(username);

            // Assert
            Action[] actions = {
                () => Assert.Contains(user, result),
                () => Assert.Single(result)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetUsersByUsernameOrEmail_GivenValidEmail_ReturnListWithOneUser()
        {
            var user = new User { Email = "novi@gmail.com" };
            var users = new List<User>() { user };
            string email = "novi@gmail.com";

            var userRepository = A.Fake<IUserRepository>();
            A.CallTo(() => userRepository.GetUserByNameOrEmail(email)).Returns(users.AsQueryable());

            var userService = new UserService(userRepository);

            //	Act
            var result = userService.GetUsersByUsernameOrEmail(email);

            // Assert
            Action[] actions = {
                () => Assert.Contains(user, result),
                () => Assert.Single(result)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetUserByUsername_GivenInvalidUsername_ReturnsNull()
        {
            string username = "krivo";

            var userRepository = A.Fake<IUserRepository>();
            A.CallTo(() => userRepository.GetUserByUsername(username)).Returns(Enumerable.Empty<User>().AsQueryable());

            var userService = new UserService(userRepository);

            //	Act
            var result = userService.GetUserByUsername(username);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetUserByUsername_GivenEmptyUsername_ReturnsNull()
        {
            // Arrange
            string username = "";

            var userRepository = A.Fake<IUserRepository>();
            A.CallTo(() => userRepository.GetUserByUsername(username)).Returns(Enumerable.Empty<User>().AsQueryable());

            var userService = new UserService(userRepository);

            // Act
            var result = userService.GetUserByUsername(username);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetUserByUsername_GivenValidUsername_ReturnsUser()
        {
            string username = "tester";
            var user = new User { Username = username };
            var users = new List<User> { user };

            var userRepository = A.Fake<IUserRepository>();
            A.CallTo(() => userRepository.GetUserByUsername(username)).Returns(users.AsQueryable());

            var userService = new UserService(userRepository);

            //	Act
            var result = userService.GetUserByUsername(username);

            // Assert
            Assert.Equal(user.Username, result.Username);
        }

        [Fact]
        public void GetUserByEmail_GivenInvalidEmail_ReturnsNull()
        {
            string email = "krivi";

            var userRepository = A.Fake<IUserRepository>();
            A.CallTo(() => userRepository.GetUserByUsername(email)).Returns(Enumerable.Empty<User>().AsQueryable());

            var userService = new UserService(userRepository);

            //	Act
            var result = userService.GetUserByUsername(email);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetUserByEmail_GivenEmptyEmail_ReturnsNull()
        {
            // Arrange
            string email = "";

            var userRepository = A.Fake<IUserRepository>();
            A.CallTo(() => userRepository.GetUserByEmail(email)).Returns(Enumerable.Empty<User>().AsQueryable());

            var userService = new UserService(userRepository);

            // Act
            var result = userService.GetUserByEmail(email);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetUserByEmail_GivenValidEmail_ReturnsUser()
        {
            string email = "tester@gmail.com";
            var user = new User { Username = email };
            var users = new List<User> { user };

            var userRepository = A.Fake<IUserRepository>();
            A.CallTo(() => userRepository.GetUserByUsername(email)).Returns(users.AsQueryable());

            var userService = new UserService(userRepository);

            //	Act
            var result = userService.GetUserByUsername(email);

            // Assert
            Assert.Equal(user.Username, result.Username);
        }

        [Fact]
        public void AddUser_UserSuccessfullyAdded_Returns1()
        {
            // Arrange
            var user = new User { Id = 1, Username = "user" };
            var rowsAffected = 1;

            var userRepository = A.Fake<IUserRepository>();
            A.CallTo(() => userRepository.Add(user)).Returns(rowsAffected);

            var userService = new UserService(userRepository);

            // Act

            var result = userService.AddUser(user);

            //Arrange
            Assert.Equal(1, result);
        }

        [Fact]
        public void AddUser_FailedToAddAnUser_Returns0()
        {
            // Arrange
            var user = new User { Id = -1, Username = "user" };
            var rowsAffected = 0;

            var userRepository = A.Fake<IUserRepository>();
            A.CallTo(() => userRepository.Add(user)).Returns(rowsAffected);

            var userService = new UserService(userRepository);

            // Act

            var result = userService.AddUser(user);

            //Arrange
            Assert.Equal(0, result);
        }

        [Fact]
        public void UpdateUser_FailedToUpdateAnUser_Returns0()
        {
            // Arrange
            var user = new User { Id = -1, Username = "user" };
            var rowsAffected = 0;

            var userRepository = A.Fake<IUserRepository>();
            A.CallTo(() => userRepository.Update(user)).Returns(rowsAffected);

            var userService = new UserService(userRepository);

            // Act

            bool successful = userService.UpdateUser(user);

            //Arrange
            Assert.False(successful);
        }

        [Fact]
        public void UpdateUser_UserSuccessfullyUpdated_Returns1()
        {
            // Arrange
            var user = new User { Id = 1, Username = "user" };
            var rowsAffected = 1;

            var userRepository = A.Fake<IUserRepository>();
            A.CallTo(() => userRepository.Update(user)).Returns(rowsAffected);

            var userService = new UserService(userRepository);

            // Act

            bool successful = userService.UpdateUser(user);

            //Arrange
            Assert.True(successful);
        }

        [Fact]
        public void SetUsersSecretKeyByUserId_GivenValidSecretKeyAndUserId_Returns1() {
            // Arrange
            var user = new User { Id = 1, Username = "user" };
            string secretKeyString = "1100";
            byte[] secretKey = System.Text.Encoding.ASCII.GetBytes(secretKeyString);
            var rowsAffected = 1;

            var userRepository = A.Fake<IUserRepository>();
            A.CallTo(() => userRepository.SetUsersSecretKeyByUserId(user.Id, secretKey)).Returns(rowsAffected);

            var userService = new UserService(userRepository);

            // Act
            var result = userService.SetUsersSecretKeyByUserId(user.Id, secretKey);

            //Arrange
            Assert.Equal(1, result);
        }

        [Fact]
        public void SetUsersSecretKeyByUserId_GivenInvalidUserId_Returns0() {
            // Arrange
            var user = new User { Id = 0, Username = "user" };
            string secretKeyString = "1100";
            byte[] secretKey = System.Text.Encoding.ASCII.GetBytes(secretKeyString);
            var rowsAffected = 0;

            var userRepository = A.Fake<IUserRepository>();
            A.CallTo(() => userRepository.SetUsersSecretKeyByUserId(user.Id, secretKey)).Returns(rowsAffected);

            var userService = new UserService(userRepository);

            // Act
            var result = userService.SetUsersSecretKeyByUserId(user.Id, secretKey);

            //Arrange
            Assert.Equal(0, result);
        }

        [Fact]
        public void GetUserSecretKeyByUserId_GivenValidUserIdAndUserHasSecretKey_ReturnsSecretKey() {
            // Arrange
            var secretKey = Encoding.ASCII.GetBytes("secret1");
            var user = new User { Id = 1, Username = "user", SecretKey = secretKey };
            List<byte[]> secretKeys = new List<byte[]>
            {
                 secretKey
            };

            var userRepository = A.Fake<IUserRepository>();
            A.CallTo(() => userRepository.GetUserSecretKeyByUserId(user.Id)).Returns(secretKeys.AsQueryable());

            var userService = new UserService(userRepository);

            // Act
            var result = userService.GetUserSecretKeyByUserId(user.Id);

            // Assert
            Assert.Equal(user.SecretKey, result);
        }

        [Fact]
        public void GetUserSecretKeyByUserId_GivenUserDoesntHaveSecretKey_ReturnsSecretKey() {
            // Arrange
            var user = new User { Id = 1, Username = "user", SecretKey = null };
            List<byte[]> secretKeys = new List<byte[]>();

            var userRepository = A.Fake<IUserRepository>();
            A.CallTo(() => userRepository.GetUserSecretKeyByUserId(user.Id)).Returns(secretKeys.AsQueryable());

            var userService = new UserService(userRepository);

            // Act
            var result = userService.GetUserSecretKeyByUserId(user.Id);

            // Assert
            Assert.Equal(user.SecretKey, result);
        }

        [Fact]
        public void GetUserSecretKeyByUserId_GivenInvalidUserId_ReturnsSecretKey() {
            // Arrange
            var user = new User { Id = 0};
            List<byte[]> secretKeys = new List<byte[]>();

            var userRepository = A.Fake<IUserRepository>();
            A.CallTo(() => userRepository.GetUserSecretKeyByUserId(user.Id)).Returns(secretKeys.AsQueryable());

            var userService = new UserService(userRepository);

            // Act
            var result = userService.GetUserSecretKeyByUserId(user.Id);

            // Assert
            Assert.Equal(user.SecretKey, result);
        }
    }
}

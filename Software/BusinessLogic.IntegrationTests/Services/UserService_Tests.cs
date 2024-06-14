using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using Xunit;

namespace BusinessLogic.IntegrationTests.Services
{
    public class UserService_Tests
    {
        public UserService_Tests()
        {
            DatabaseHelper.ResetDatabase();
        }

        [Fact]
        public void GetUsersByUsernameOrEmail_GivenValidUsername_ReturnsUserInList()
        {
            //Arrange
            string username = "Livaja";
            List<User> users;

            //Act
            users = GetUsersByUsernameOrEmail(username);

            //Assert
            Action[] actions =
            {
                () => Assert.NotEmpty(users),
                () => Assert.Equal(username, users[0].Username)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetUsersByUsernameOrEmail_GivenValidEmail_ReturnsUserInList()
        {
            //Arrange
            string email = "livaja@gmail.com";
            List<User> users;

            //Act
            users = GetUsersByUsernameOrEmail(email);

            //Assert
            Action[] actions =
            {
                () => Assert.NotEmpty(users),
                () => Assert.Equal(email, users[0].Email)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetUsersByUsernameOrEmail_GivenEmptyString_ReturnsEmptyList()
        {
            //Arrange
            string usernameOrEmail = "";
            List<User> users;

            //Act
            users = GetUsersByUsernameOrEmail(usernameOrEmail);

            //Assert
            Assert.Empty(users);
        }

        [Fact]
        public void GetUsersByUsernameOrEmail_GivenInvalidUsername_ReturnsEmptyList()
        {
            //Arrange
            string username = "krivo";
            List<User> users;

            //Act
            users = GetUsersByUsernameOrEmail(username);

            //Assert
            Assert.Empty(users);
        }

        [Fact]
        public void GetUsersByUsernameOrEmail_GivenInvalidEmail_ReturnsEmptyList()
        {
            //Arrange
            string email = "asda@asda.com";
            List<User> users;

            //Act
            users = GetUsersByUsernameOrEmail(email);

            //Assert
            Assert.Empty(users);
        }

        private List<User> GetUsersByUsernameOrEmail(string usernameOrEmail)
        {
            List<User> users;
            using (var repository = new UserRepository())
            {
                var userService = new UserService(repository);
                users = userService.GetUsersByUsernameOrEmail(usernameOrEmail);
            }
            return users;
        }

        [Fact]
        public void GetUserByUsername_GivenValidUsername_ReturnsUser()
        {
            //Arrange
            string username = "Livaja";
            User user;

            //Act
            user = GetUserByUsername(username);

            //Assert
            Action[] actions =
            {
                () => Assert.NotNull(user),
                () => Assert.Equal(username, user.Username)
            };

            Assert.Multiple(actions);
        }


        [Fact]
        public void GetUserByUsername_GivenEmptyUsername_ReturnsNull()
        {
            //Arrange
            string username = "";
            User user;

            //Act
            user = GetUserByUsername(username);

            //Assert
            Assert.Null(user);
        }


        [Fact]
        public void GetUserByUsername_GivenInvalidUsername_ReturnsNull()
        {
            //Arrange
            string username = "krivooo";
            User user;

            //Act
            user = GetUserByUsername(username);

            //Assert
            Assert.Null(user);
        }

        private User GetUserByUsername(string username)
        {
            User user;
            using (var repository = new UserRepository())
            {
                var userService = new UserService(repository);
                user = userService.GetUserByUsername(username);
            }
            return user;
        }

        [Fact]
        public void GetUserByEmail_GivenValidEmail_ReturnsUser()
        {
            //Arrange
            string email = "livaja@gmail.com";
            User user;

            //Act
            user = GetUserByEmail(email);

            //Assert
            Action[] actions =
            {
                () => Assert.NotNull(user),
                () => Assert.Equal(email, user.Email)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetUserByEmail_GivenEmptyEmail_ReturnsNull()
        {
            //Arrange
            string email = "";
            User user;

            //Act
            user = GetUserByEmail(email);

            //Assert
            Assert.Null(user);
        }

        [Fact]
        public void GetUserByEmail_GivenInvalidEmail_ReturnsNull()
        {
            //Arrange
            string email = "krivooo@asda.com";
            User user;

            //Act
            user = GetUserByEmail(email);

            //Assert
            Assert.Null(user);
        }

        private User GetUserByEmail(string email)
        {
            User user;
            using (var repository = new UserRepository())
            {
                var userService = new UserService(repository);
                user = userService.GetUserByEmail(email);
            }
            return user;
        }

        [Fact]
        public void AddUser_GivenValidUserData_ReturnsOneAffectedRow()
        {
            //Arrange
            var user = new User
            {
                Id = 3,
                Username = "novi",
                Email = "novi@gmail.com",
                Password = "novi123",
                RegistrationDate = DateTime.Now,
                OpenProfile = true
            };
            int affectedRows;

            //Act
            affectedRows = AddUser(user);

            //Assert
            Assert.Equal(1, affectedRows);

        }

        [Fact]
        public void AddUser_GivenInvalidUserData_ThrowsDBEntityValidationException()
        {
            //Arrange
            var user = new User
            {
                Id = 0
            };

            //Act
            Action code = () => AddUser(user);

            //Assert
            Assert.Throws<DbEntityValidationException>(code);

        }

        private int AddUser(User user)
        {
            int affectedRows;
            using (var repository = new UserRepository())
            {
                var userService = new UserService(repository);
                affectedRows = userService.AddUser(user);
            }
            return affectedRows;
        }

        [Fact]
        public void UpdateUser_GivenValidDataForValidUser_ReturnsTrue()
        {
            //Arrange
            var user = new User
            {
                Id = 1,
                Username = "Luka",
                Password = "nova123",
                OpenProfile = true
            };

            //Act
            bool successful = UpdateUser(user);

            //Assert
            Assert.True(successful);
        }

        [Fact]
        public void UpdateUser_GivenValidDataForInvalidUser_ReturnsFalse()
        {
            //Arrange
            var user = new User
            {
                Id = 555,
                Username = "Luka",
                Password = "nova123",
                OpenProfile = true
            };

            //Act
            bool successful = UpdateUser(user);

            //Assert
            Assert.False(successful);
        }

        [Fact]
        public void UpdateUser_GivenInvalidDataForValidUser_ThrowsDbEntityValidationException()
        {
            //Arrange
            var user = new User
            {
                Id = 1,
                Username = "Luka",
                //bez ostalih atributa
            };

            //Act
            Action code = () => UpdateUser(user);

            //Assert
            Assert.Throws<DbEntityValidationException>(code);
        }

        private bool UpdateUser(User user)
        {
            bool successful;
            using (var repo = new UserRepository())
            {
                var userService = new UserService(repo);
                successful = userService.UpdateUser(user);
            }
            return successful;
        }
    }
}

using BusinessLogicLayer.Authorization;
using BusinessLogicLayer.ServiceInterfaces;
using BusinessLogicLayer;
using EntitiesLayer;
using System;
using Xunit;
using FakeItEasy;

namespace BusinessLogic.UnitTests.Authorization {
    public class ProjectAuthorizer_Tests : IDisposable {

        public ProjectAuthorizer_Tests() {
            ResetState();
        }

        public void Dispose() {
            ResetState();
        }

        private void ResetState() {
            Authenticator.LogOut();
            ProjectAuthorizer.UsersProjectRole = null;
        }

        [Fact]
        public void SetProjectRole_GivenValidTeamMember_ReturnsProjectRole() {
            // Arrange
            Authenticator.LogOut();
            ProjectAuthorizer.UsersProjectRole = null;
            int projectId = 1;
            var fakeTeamMemberService = A.Fake<ITeamMemberService>();
            var expectedRole = new ProjectRole { Name = "Voditelj" };
            var loggedInUser = new User { Id = 123 };
            Authenticator.LoggedInUser = loggedInUser;

            var teamMember = new TeamMember { UserId = loggedInUser.Id, ProjectRole = expectedRole };
            A.CallTo(() => fakeTeamMemberService.GetTeamMember(loggedInUser.Id, projectId)).Returns(teamMember);

            // Act
            ProjectAuthorizer.SetProjectRole(projectId, fakeTeamMemberService);

            // Assert
            Assert.Equal(expectedRole, ProjectAuthorizer.UsersProjectRole);
        }

        [Fact]
        public void SetProjectRole_GivenInvalidProjectId_SetsProjectRoleToNull() {
            // Arrange
            Authenticator.LogOut();
            ProjectAuthorizer.UsersProjectRole = null;
            int projectId = 0;
            var fakeTeamMemberService = A.Fake<ITeamMemberService>();
            var loggedInUser = new User { Id = 1 };
            Authenticator.LoggedInUser = loggedInUser;

            A.CallTo(() => fakeTeamMemberService.GetTeamMember(loggedInUser.Id, projectId)).Returns(null);

            // Act
            ProjectAuthorizer.SetProjectRole(projectId, fakeTeamMemberService);

            // Assert
            Assert.Null(ProjectAuthorizer.UsersProjectRole);
        }

        [Fact]
        public void ResetProjectRole_GivenThereIsProjectRole_ProjectRoleIsNull() {
            //Arrange
            ProjectRole projectRole = new ProjectRole { Id = 1 };
            ProjectAuthorizer.UsersProjectRole = projectRole;

            //Act
            ProjectAuthorizer.ResetProjectRole();

            //Assert
            Assert.Null(ProjectAuthorizer.UsersProjectRole);
        }

        [Fact]
        public void ResetProjectRole_GivenProjectRoleIsNull_ProjectRoleIsNull() {
            //Arrange
            ProjectAuthorizer.UsersProjectRole = null;

            //Act
            ProjectAuthorizer.ResetProjectRole();

            //Assert
            Assert.Null(ProjectAuthorizer.UsersProjectRole);
        }

        [Fact]
        public void IsProjectLeader_GivenProjectRoleIsVoditelj_ReturnsTrue() {
            //Arrange
            ProjectRole projectRole = new ProjectRole { Id = 1, Name = "Voditelj" };
            ProjectAuthorizer.UsersProjectRole = projectRole;

            //Act
            bool result = ProjectAuthorizer.IsProjectLeader();

            //Assert
            Assert.True(result);
        }

        [Fact]
        public void IsProjectLeader_GivenProjectRoleIsNotVoditelj_ReturnsFalse() {
            //Arrange
            ProjectRole projectRole = new ProjectRole { Id = 1, Name = "Clan" };
            ProjectAuthorizer.UsersProjectRole = projectRole;

            //Act
            bool result = ProjectAuthorizer.IsProjectLeader();

            //Assert
            Assert.False(result);
        }

        [Fact]
        public void IsProjectLeader_GivenProjectRoleIsNull_ReturnsFalse() {
            //Arrange
            ProjectAuthorizer.UsersProjectRole = null;

            //Act
            bool result = ProjectAuthorizer.IsProjectLeader();

            //Assert
            Assert.False(result);
        }

    }
}

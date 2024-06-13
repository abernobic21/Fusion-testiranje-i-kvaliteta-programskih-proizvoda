using BusinessLogicLayer.Authorization;
using BusinessLogicLayer.ServiceInterfaces;
using EntitiesLayer;
using Xunit;
using FakeItEasy;
using System;

namespace BusinessLogic.UnitTests.Authorization {
    public class ProjectAuthorizer_Tests : IDisposable {

        [Fact]
        public void SetProjectRole_GivenValidUserIdAndProjectId_ReturnsProjectRole() {
            // Arrange
            var fakeTeamMemberService = A.Fake<ITeamMemberService>();
            var expectedRole = new ProjectRole { Name = "Voditelj" };
            var loggedInUser = new User { Id = 1 };
            var teamMember = new TeamMember { UserId = loggedInUser.Id, ProjectRole = expectedRole };
            int projectId = 1;

            A.CallTo(() => fakeTeamMemberService.GetTeamMember(loggedInUser.Id, projectId)).Returns(teamMember);

            // Act
            ProjectAuthorizer.SetProjectRole(projectId, loggedInUser.Id, fakeTeamMemberService);

            // Assert
            Assert.Equal(expectedRole, ProjectAuthorizer.UsersProjectRole);
        }

        [Fact]
        public void SetProjectRole_GivenProjectRoleIsAlreadySet_ReturnsProjectRole() {
            // Arrange
            var fakeTeamMemberService = A.Fake<ITeamMemberService>();
            var currentRole = new ProjectRole { Name = "Member" };
            var expectedRole = new ProjectRole { Name = "Voditelj" };
            var loggedInUser = new User { Id = 1 };
            var teamMember = new TeamMember { UserId = loggedInUser.Id, ProjectRole = expectedRole };
            int projectId = 1;

            ProjectAuthorizer.UsersProjectRole = currentRole;

            A.CallTo(() => fakeTeamMemberService.GetTeamMember(loggedInUser.Id, projectId)).Returns(teamMember);

            // Act
            ProjectAuthorizer.SetProjectRole(projectId, loggedInUser.Id, fakeTeamMemberService);

            // Assert
            Assert.Equal(expectedRole, ProjectAuthorizer.UsersProjectRole);
        }

        [Fact]
        public void SetProjectRole_GivenInvalidProjectId_SetsProjectRoleToNull() {
            // Arrange
            ProjectAuthorizer.UsersProjectRole = null;
            var fakeTeamMemberService = A.Fake<ITeamMemberService>();
            var loggedInUser = new User { Id = 1 };
            int projectId = 0;

            A.CallTo(() => fakeTeamMemberService.GetTeamMember(loggedInUser.Id, projectId)).Returns(null);

            // Act
            ProjectAuthorizer.SetProjectRole(projectId, loggedInUser.Id, fakeTeamMemberService);

            // Assert
            Assert.Null(ProjectAuthorizer.UsersProjectRole);
        }

        [Fact]
        public void SetProjectRole_GivenInvalidUserId_SetsProjectRoleToNull() {
            // Arrange
            ProjectAuthorizer.UsersProjectRole = null;
            var fakeTeamMemberService = A.Fake<ITeamMemberService>();
            var loggedInUser = new User { Id = 0 };
            int projectId = 1;

            A.CallTo(() => fakeTeamMemberService.GetTeamMember(loggedInUser.Id, projectId)).Returns(null);

            // Act
            ProjectAuthorizer.SetProjectRole(projectId, loggedInUser.Id, fakeTeamMemberService);

            // Assert
            Assert.Null(ProjectAuthorizer.UsersProjectRole);
        }

        [Fact]
        public void SetProjectRole_GivenInvalidIds_SetsProjectRoleToNull() {
            // Arrange
            ProjectAuthorizer.UsersProjectRole = null;
            var fakeTeamMemberService = A.Fake<ITeamMemberService>();
            var loggedInUser = new User { Id = 0 };
            int projectId = 0;

            A.CallTo(() => fakeTeamMemberService.GetTeamMember(loggedInUser.Id, projectId)).Returns(null);

            // Act
            ProjectAuthorizer.SetProjectRole(projectId, loggedInUser.Id, fakeTeamMemberService);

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

        public void Dispose() {
            ProjectAuthorizer.UsersProjectRole = null;
        }
    }
}

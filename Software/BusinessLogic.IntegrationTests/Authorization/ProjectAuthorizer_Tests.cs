using BusinessLogicLayer.Authorization;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using System;
using Xunit;

namespace BusinessLogic.IntegrationTests.Authorization {
    public class ProjectAuthorizer_Tests : IDisposable {

        public ProjectAuthorizer_Tests() {
            ProjectAuthorizer.UsersProjectRole = null;
        }

        [Fact]
        public void SetProjectRole_GivenUserTeamMemberThatIsLeader_SetsLeaderProjectRole() {
            // Arrange
            var loggedInUser = new User { Id = 1 };
            int projectId = 1;
            var expectedRoleName = "Voditelj";
            TeamMemberRepository teamMemberRepository = new TeamMemberRepository();
            TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);

            // Act
            ProjectAuthorizer.SetProjectRole(projectId, loggedInUser.Id, teamMemberService);

            // Assert
            Assert.Equal(expectedRoleName, ProjectAuthorizer.UsersProjectRole.Name);
        }


        [Fact]
        public void SetProjectRole_GivenUserTeamMemberThatIsMember_SetsMemberProjectRole() {
            // Arrange
            var loggedInUser = new User { Id = 2 };
            int projectId = 1;
            var expectedRoleName = "Član";
            TeamMemberRepository teamMemberRepository = new TeamMemberRepository();
            TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);

            // Act
            ProjectAuthorizer.SetProjectRole(projectId, loggedInUser.Id, teamMemberService);

            // Assert
            Assert.Equal(expectedRoleName, ProjectAuthorizer.UsersProjectRole.Name);
        }

        [Fact]
        public void SetProjectRole_GivenInvalidUserId_ReturnsNull() {
            // Arrange
            var loggedInUser = new User { Id = 0 };
            int projectId = 1;
            TeamMemberRepository teamMemberRepository = new TeamMemberRepository();
            TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);

            // Act
            ProjectAuthorizer.SetProjectRole(projectId, loggedInUser.Id, teamMemberService);

            // Assert
            Assert.Null(ProjectAuthorizer.UsersProjectRole);
        }

        [Fact]
        public void SetProjectRole_GivenInvalidProjectId_ReturnsNull() {
            // Arrange
            var loggedInUser = new User { Id = 1 };
            int projectId = 0;
            TeamMemberRepository teamMemberRepository = new TeamMemberRepository();
            TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);

            // Act
            ProjectAuthorizer.SetProjectRole(projectId, loggedInUser.Id, teamMemberService);

            // Assert
            Assert.Null(ProjectAuthorizer.UsersProjectRole);
        }

        [Fact]
        public void SetProjectRole_GivenInvalidIds_ReturnsNull() {
            // Arrange
            var loggedInUser = new User { Id = 0 };
            int projectId = 0;
            TeamMemberRepository teamMemberRepository = new TeamMemberRepository();
            TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);

            // Act
            ProjectAuthorizer.SetProjectRole(projectId, loggedInUser.Id, teamMemberService);

            // Assert
            Assert.Null(ProjectAuthorizer.UsersProjectRole);
        }

        public void Dispose() {
            ProjectAuthorizer.UsersProjectRole = null;
        }
    }
}

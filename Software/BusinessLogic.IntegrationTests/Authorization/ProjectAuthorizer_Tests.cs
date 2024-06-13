using BusinessLogicLayer.Authorization;
using BusinessLogicLayer.ServiceInterfaces;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BusinessLogic.IntegrationTests.Authorization {
    public class ProjectAuthorizer_Tests : IDisposable {

        [Fact]
        public void SetProjectRole_GivenValidUserIdAndProjectId_ReturnsProjectRole() {
            // Arrange
            ProjectAuthorizer.UsersProjectRole = null;
            var expectedRole = new ProjectRole { Name = "Voditelj" };
            var loggedInUser = new User { Id = 1 };
            int projectId = 1;
            TeamMemberRepository teamMemberRepository = new TeamMemberRepository();
            TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);

            // Act
            ProjectAuthorizer.SetProjectRole(projectId, loggedInUser.Id, teamMemberService);

            // Assert
            Assert.Equal(expectedRole, ProjectAuthorizer.UsersProjectRole);
        }

        [Fact]
        public void SetProjectRole_GivenInvalidUserId_ReturnsNull() {
            // Arrange
            ProjectAuthorizer.UsersProjectRole = null;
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
            ProjectAuthorizer.UsersProjectRole = null;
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
            ProjectAuthorizer.UsersProjectRole = null;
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

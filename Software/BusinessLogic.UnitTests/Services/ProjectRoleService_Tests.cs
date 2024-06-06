using BusinessLogicLayer.Services;
using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using FakeItEasy;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BusinessLogic.UnitTests.Services {
    public class ProjectRoleService_Tests {

        [Fact]
        public void GetProjectLeaderRole_ProjectLeaderRoleExists_ReturnsProjectLeaderRole() {
            // Arrange
            var projectRoleRepository = A.Fake<IProjectRoleRepository>();
            var projectLeaderRole = new ProjectRole { Id = 1};
            var projectRoles = new List<ProjectRole> { projectLeaderRole }.AsQueryable();
            A.CallTo(() => projectRoleRepository.GetProjectLeaderRole()).Returns(projectRoles);

            var projectRoleService = new ProjectRoleService(projectRoleRepository);

            // Act
            var result = projectRoleService.GetProjectLeaderRole();

            // Assert
            Assert.Equal(projectLeaderRole, result);
        }

        [Fact]
        public void GetProjectLeaderRole_ProjectLeaderRoleDoesNotExist_ReturnsNull() {
            // Arrange
            var projectRoleRepository = A.Fake<IProjectRoleRepository>();
            var projectRoles = new List<ProjectRole>().AsQueryable();
            A.CallTo(() => projectRoleRepository.GetProjectLeaderRole()).Returns(projectRoles);

            var projectRoleService = new ProjectRoleService(projectRoleRepository);

            // Act
            var result = projectRoleService.GetProjectLeaderRole();

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetProjectMemberRole_ProjectMemberExists_ReturnsProjectMemberRole() {
            // Arrange
            var projectRoleRepository = A.Fake<IProjectRoleRepository>();
            var projectMemberRole = new ProjectRole { Id = 2 };
            var projectRoles = new List<ProjectRole> { projectMemberRole }.AsQueryable();
            A.CallTo(() => projectRoleRepository.GetProjectMemberRole()).Returns(projectRoles);

            var projectRoleService = new ProjectRoleService(projectRoleRepository);

            // Act
            var result = projectRoleService.GetProjectMemberRole();

            // Assert
            Assert.Equal(projectMemberRole, result);
        }

        [Fact]
        public void GetProjectMemberRole_ProjectMemberDoesNotExist_ReturnsNull() {
            // Arrange
            var projectRoleRepository = A.Fake<IProjectRoleRepository>();
            var projectRoles = new List<ProjectRole>().AsQueryable();
            A.CallTo(() => projectRoleRepository.GetProjectMemberRole()).Returns(projectRoles);

            var projectRoleService = new ProjectRoleService(projectRoleRepository);

            // Act
            var result = projectRoleService.GetProjectMemberRole();

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetProjectRole_GivenValidId_ReturnsProjectRole() {
            // Arrange
            var projectRoleRepository = A.Fake<IProjectRoleRepository>();
            var projectRoleId = 1;
            var projectRole = new ProjectRole { Id = 1 };
            var projectRoles = new List<ProjectRole> { projectRole }.AsQueryable();
            A.CallTo(() => projectRoleRepository.GetProjectRole(projectRoleId)).Returns(projectRoles);

            var projectRoleService = new ProjectRoleService(projectRoleRepository);

            // Act
            var result = projectRoleService.GetProjectRole(projectRoleId);

            // Assert
            Assert.Equal(projectRole, result);
        }

        [Fact]
        public void GetProjectRole_GivenInvalidId_ReturnsNull() {
            // Arrange
            var projectRoleRepository = A.Fake<IProjectRoleRepository>();
            var projectRoleId = 1;
            var projectRoles = new List<ProjectRole>().AsQueryable();
            A.CallTo(() => projectRoleRepository.GetProjectRole(projectRoleId)).Returns(projectRoles);

            var projectRoleService = new ProjectRoleService(projectRoleRepository);

            // Act
            var result = projectRoleService.GetProjectRole(projectRoleId);

            // Assert
            Assert.Null(result);
        }
    }
}

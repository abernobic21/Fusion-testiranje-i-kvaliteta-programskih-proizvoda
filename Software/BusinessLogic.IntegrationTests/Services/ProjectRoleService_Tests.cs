using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BusinessLogic.IntegrationTests.Services {
    public class ProjectRoleService_Tests {
        public ProjectRoleService_Tests() {
            DatabaseHelper.ResetDatabase();
        }

        [Fact]
        public void GetProjectLeaderRole_RoleIsRequested_ReturnsLeaderRole() {
            //Arrange
            ProjectRole projectRole;

            //Act
            projectRole = GetProjectLeaderRole();

            //Assert
            Action[] actions = {
                ()=>Assert.Equal(1, projectRole.Id),
                ()=>Assert.Equal("Voditelj", projectRole.Name)

            };

            Assert.Multiple(actions);
        }

        private static ProjectRole GetProjectLeaderRole() {
            ProjectRole projectRole;
            using (var projectRoleRepository = new ProjectRoleRepository()) {
                var projectRoleService = new ProjectRoleService(projectRoleRepository);
                projectRole = projectRoleService.GetProjectLeaderRole();
            }

            return projectRole;
        }

        [Fact]
        public void GetProjectMemberRole_RoleIsRequested_ReturnsLeaderRole() {
            //Arrange
            ProjectRole projectRole;

            //Act
            projectRole = GetProjectMemberRole();

            //Assert
            Action[] actions = {
                ()=>Assert.Equal(2, projectRole.Id),
                ()=>Assert.Equal("Član", projectRole.Name)

            };

            Assert.Multiple(actions);
        }

        private static ProjectRole GetProjectMemberRole() {
            ProjectRole projectRole;
            using (var projectRoleRepository = new ProjectRoleRepository()) {
                var projectRoleService = new ProjectRoleService(projectRoleRepository);
                projectRole = projectRoleService.GetProjectMemberRole();
            }

            return projectRole;
        }
    }
}

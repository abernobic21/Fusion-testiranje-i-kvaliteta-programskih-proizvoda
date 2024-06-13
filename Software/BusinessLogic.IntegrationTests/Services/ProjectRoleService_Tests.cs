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
            using (var projectRoleRepository = new ProjectRoleRepository()) {
                var projectRoleService = new ProjectRoleService(projectRoleRepository);
                projectRole = projectRoleService.GetProjectLeaderRole();
            }

            //Assert
            Action[] actions = {
                ()=>Assert.Equal(1, projectRole.Id),
                ()=>Assert.Equal("Voditelj", projectRole.Name)

            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetTeamMemberRole_RoleIsRequested_ReturnsLeaderRole() {
            //Arrange
            ProjectRole projectRole;

            //Act
            using (var projectRoleRepository = new ProjectRoleRepository()) {
                var projectRoleService = new ProjectRoleService(projectRoleRepository);
                projectRole = projectRoleService.GetProjectLeaderRole();
            }

            //Assert
            Action[] actions = {
                ()=>Assert.Equal(2, projectRole.Id),
                ()=>Assert.Equal("Član", projectRole.Name)

            };

            Assert.Multiple(actions);
        }

    }
}

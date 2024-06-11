using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BusinessLogic.IntegrationTests.Services {
    public class ProjectService_Tests {

        public ProjectService_Tests() {
            DatabaseHelper.ResetDatabase();
        }

        [Fact]
        public void AddProject_GivenProjectWithValidData_ReturnsTwoAffectedRows() {
            //Arrange
            ProjectRole leaderRole = new ProjectRole { Id = 1 };
            User user = new User { Id = 1 };
            TeamMember teamMember = new TeamMember { User = user, ProjectRole = leaderRole };
            Project project = new Project { Id = 100, Name = "Projekt"};
            project.TeamMembers.Add(teamMember);
            int numberOfAffectedRows;

            //Act
            using (var projectRepository = new ProjectRepository()) {
                ProjectService projectService = new ProjectService(projectRepository);
                numberOfAffectedRows = projectService.AddProject(project);
            }

            //Assert
            Assert.Equal(2, numberOfAffectedRows);
        }

    }
}

using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using FakeItEasy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BusinessLogic.UnitTests.Services {
    public class ProjectService_Tests {

        [Fact]
        public void AddProject_GivenProjectWithValidData_ReturnsOneAffectedRows() {
            //Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            Project newProject = new Project();
            A.CallTo(() => projectRepository.Add(newProject)).Returns(1);

            var projectService = new ProjectService(projectRepository);

            //Act
            var numberOfAffectedRows = projectService.AddProject(newProject);

            //Assert
            Assert.Equal(1, numberOfAffectedRows);
        }

        [Fact]
        public void AddProject_GivenProjectWithInvalidData_ReturnsZeroAffectedRows() {
            //Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            Project newProject = new Project();
            A.CallTo(() => projectRepository.Add(newProject)).Returns(0);

            var projectService = new ProjectService(projectRepository);

            //Act
            var numberOfAffectedRows = projectService.AddProject(newProject);

            //Assert
            Assert.Equal(0, numberOfAffectedRows);
        }

        [Fact]
        public void GetProjectsByUserId_GivenUserIdWithProjects_ReturnsProjectsList() { 
            //Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var project1 = new Project { Id = 1 };
            var project2 = new Project { Id = 2 };
            var projects = new List<Project> { project1, project2 };
            A.CallTo(() => projectRepository.GetProjectsByUserId(1)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //Act
            var result = projectService.GetProjectsByUserId(1);


            //Assert
            Action[] actions = {
                () => Assert.Contains(project1, result),
                () => Assert.Contains(project2, result)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetProjectsByUserId_GivenIdOfUserWithoutProjects_ReturnsEmptyList() {
            // Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var projects = new List<Project>();
            A.CallTo(() => projectRepository.GetProjectsByUserId(1)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //	Act
            var result = projectService.GetProjectsByUserId(1);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetProjectsByUserId_GivenInvalidId_ReturnsEmptyList() {
            // Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var projects = new List<Project>();
            A.CallTo(() => projectRepository.GetProjectsByUserId(0)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //	Act
            var result = projectService.GetProjectsByUserId(0);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetProjectsByUserAndProjectRole_GivenValidIds_ReturnsProjectsList() {
            // Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var project1 = new Project { Id = 1 };
            var project2 = new Project { Id = 2 };
            var projects = new List<Project> { project1, project2 };
            A.CallTo(() => projectRepository.GetUserProjectsByUserProjectRole(1, 1)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //	Act
            var result = projectService.GetProjectsByUserAndProjectRole(1, 1);

            // Assert
            Action[] actions = {
                () => Assert.Contains(project1, result),
                () => Assert.Contains(project2, result)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetProjectsByUserAndProjectRole_GivenIdOfUserWithoutProjects_ReturnsEmptyList() {
            // Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var projects = new List<Project>();
            A.CallTo(() => projectRepository.GetUserProjectsByUserProjectRole(1,1)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //	Act
            var result = projectService.GetProjectsByUserAndProjectRole(1,1);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetProjectsByUserAndProjectRole_GivenInvalidUserId_ReturnsEmptyList() {
            // Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var projects = new List<Project>();
            A.CallTo(() => projectRepository.GetUserProjectsByUserProjectRole(0, 1)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //	Act
            var result = projectService.GetProjectsByUserAndProjectRole(0, 1);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetProjectsByUserAndProjectRole_GivenInvalidProjectRoleId_ReturnsEmptyList() {
            // Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var projects = new List<Project>();
            A.CallTo(() => projectRepository.GetUserProjectsByUserProjectRole(1, 0)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //	Act
            var result = projectService.GetProjectsByUserAndProjectRole(1, 0);

            // Assert
            Assert.Empty(result);
        }
    }
}

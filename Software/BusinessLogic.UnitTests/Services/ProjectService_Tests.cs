using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using EntitiesLayer.Views;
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
            Project newProject = new Project { Id = 1};
            int rowsAffected = 1;
            A.CallTo(() => projectRepository.Add(newProject)).Returns(rowsAffected);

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
            Project newProject = new Project { Id = 1};
            int rowsAffected = 0;
            A.CallTo(() => projectRepository.Add(newProject)).Returns(rowsAffected);

            var projectService = new ProjectService(projectRepository);

            //Act
            var numberOfAffectedRows = projectService.AddProject(newProject);

            //Assert
            Assert.Equal(0, numberOfAffectedRows);
        }

        [Fact]
        public void GetProjectsByUserId_GivenIdOfUserWithProjects_ReturnsProjectsList() { 
            //Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var project1 = new Project { Id = 1};
            var project2 = new Project { Id = 2 };
            var projects = new List<Project> { project1, project2 };
            int userId = 1;
            A.CallTo(() => projectRepository.GetProjectsByUserId(userId)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //Act
            var result = projectService.GetProjectsByUserId(userId);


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
            int userId = 1;
            A.CallTo(() => projectRepository.GetProjectsByUserId(userId)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //	Act
            var result = projectService.GetProjectsByUserId(userId);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetProjectsByUserId_GivenInvalidId_ReturnsEmptyList() {
            // Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var projects = new List<Project>();
            int userId = 0;
            A.CallTo(() => projectRepository.GetProjectsByUserId(userId)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //	Act
            var result = projectService.GetProjectsByUserId(userId);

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
            int userId = 1;
            int projectRoleId = 1;
            A.CallTo(() => projectRepository.GetUserProjectsByUserProjectRole(userId, projectRoleId)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //	Act
            var result = projectService.GetProjectsByUserAndProjectRole(userId, projectRoleId);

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
            int userId = 1;
            int projectRoleId = 1;
            A.CallTo(() => projectRepository.GetUserProjectsByUserProjectRole(userId, projectRoleId)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //	Act
            var result = projectService.GetProjectsByUserAndProjectRole(userId, projectRoleId);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetProjectsByUserAndProjectRole_GivenInvalidUserId_ReturnsEmptyList() {
            // Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var projects = new List<Project>();
            int userId = 0;
            int projectRoleId = 1;
            A.CallTo(() => projectRepository.GetUserProjectsByUserProjectRole(userId, projectRoleId)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //	Act
            var result = projectService.GetProjectsByUserAndProjectRole(userId, projectRoleId);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetProjectsByUserAndProjectRole_GivenInvalidProjectRoleId_ReturnsEmptyList() {
            // Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var projects = new List<Project>();
            int userId = 1;
            int projectRoleId = 0;
            A.CallTo(() => projectRepository.GetUserProjectsByUserProjectRole(userId, projectRoleId)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //	Act
            var result = projectService.GetProjectsByUserAndProjectRole(userId, projectRoleId);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetProjectById_GivenValidProjectId_ReturnsProject() {
            // Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var project = new Project { Id = 1 };
            var projects = new List<Project> { project }.AsQueryable();
            int projectId = 1;
            A.CallTo(() => projectRepository.GetProjectById(projectId)).Returns(projects);

            var projectService = new ProjectService(projectRepository);

            // Act
            var result = projectService.GetProjectById(projectId);

            // Assert
            Assert.Equal(project, result);
        }

        [Fact]
        public void GetProjectById_GivenInvalidProjectId_ReturnsNull() {
            // Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var projects = new List<Project>().AsQueryable();
            int projectId = 0;
            A.CallTo(() => projectRepository.GetProjectById(projectId)).Returns(projects);

            var projectService = new ProjectService(projectRepository);

            // Act
            var result = projectService.GetProjectById(projectId);

            // Assert
            Assert.Null(result);
        }
        
        [Fact]
        public void GetUnfinishedProjectsAsViewsByUserId_GivenIdOfUserWithProjects_ReturnsUnfinishedProjectsViewsList() {
            //Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var project1 = new UnfinishedProjectView();
            var project2 = new UnfinishedProjectView();
            var projects = new List<UnfinishedProjectView> { project1, project2 };
            int userId = 1;
            A.CallTo(() => projectRepository.GetUnfinishedProjectsAsViewsByUserId(userId)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //Act
            var result = projectService.GetUnfinishedProjectsAsViewsByUserId(userId);


            //Assert
            Action[] actions = {
                () => Assert.Contains(project1, result),
                () => Assert.Contains(project2, result)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetUnfinishedProjectsAsViewsByUserId_GivenIdOfUserWithoutProjects_ReturnsUnfinishedProjectsViewsEmptyList() {
            //Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var projects = new List<UnfinishedProjectView>();
            int userId = 1;
            A.CallTo(() => projectRepository.GetUnfinishedProjectsAsViewsByUserId(userId)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //Act
            var result = projectService.GetUnfinishedProjectsAsViewsByUserId(userId);


            //Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetUnfinishedProjectsAsViewsByUserId_GivenInvalidId_ReturnsUnfinishedProjectsViewsEmptyList() {
            //Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var projects = new List<UnfinishedProjectView>();
            int userId = 0;
            A.CallTo(() => projectRepository.GetUnfinishedProjectsAsViewsByUserId(userId)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //Act
            var result = projectService.GetUnfinishedProjectsAsViewsByUserId(userId);


            //Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetFinishedProjectsAsViewsByUserId_GivenIdOfUserWithFinishedProjects_ReturnsFinishedProjectsViewsList() {
            //Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var project1 = new FinishedProjectView();
            var project2 = new FinishedProjectView();
            var projects = new List<FinishedProjectView> { project1, project2 }; 
            int userId = 1;
            A.CallTo(() => projectRepository.GetFinishedProjectsAsViewsByUserId(userId)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //Act
            var result = projectService.GetFinishedProjectsAsViewsByUserId(userId);

            //Assert
            Action[] actions = {
                () => Assert.Contains(project1, result),
                () => Assert.Contains(project2, result)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetFinishedProjectsAsViewsByUserId_GivenIdOfUserWithoutFinishedProjects_ReturnsFinishedProjectsViewsEmptyList() {
            //Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var projects = new List<FinishedProjectView>();
            int userId = 1;
            A.CallTo(() => projectRepository.GetFinishedProjectsAsViewsByUserId(userId)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //Act
            var result = projectService.GetFinishedProjectsAsViewsByUserId(userId);

            //Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetFinishedProjectsAsViewsByUserId_GivenInvalidId_ReturnsFinishedProjectsViewsEmptyList() {
            //Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var projects = new List<FinishedProjectView>();
            int userId = 0;
            A.CallTo(() => projectRepository.GetFinishedProjectsAsViewsByUserId(userId)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //Act
            var result = projectService.GetFinishedProjectsAsViewsByUserId(userId);

            //Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetFinishedProjectsByUserIdAndProjectRoleId_GivenInvalidId_ReturnsFinishedProjectsViewsEmptyList() {
        }

        [Fact]
        public void GetFinishedProjectsByUserIdAndProjectRoleId_GivenValidIds_ReturnsProjectsList() {
            // Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var project1 = new Project { Id = 1 };
            var project2 = new Project { Id = 2 };
            var projects = new List<Project> { project1, project2 };
            int userId = 1;
            int projectRoleId = 1;
            A.CallTo(() => projectRepository.GetFinishedProjectsByUserIdAndProjectRoleId(userId, projectRoleId)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //	Act
            var result = projectService.GetFinishedProjectsByUserIdAndProjectRoleId(userId, projectRoleId);

            // Assert
            Action[] actions = {
                () => Assert.Contains(project1, result),
                () => Assert.Contains(project2, result)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetFinishedProjectsByUserIdAndProjectRoleId_GivenIdOfUserWithoutProjects_ReturnsEmptyList() {
            // Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var projects = new List<Project>();
            int userId = 1;
            int projectRoleId = 1;
            A.CallTo(() => projectRepository.GetFinishedProjectsByUserIdAndProjectRoleId(userId, projectRoleId)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //	Act
            var result = projectService.GetFinishedProjectsByUserIdAndProjectRoleId(userId, projectRoleId);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetFinishedProjectsByUserIdAndProjectRoleId_GivenInvalidUserId_ReturnsEmptyList() {
            // Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var projects = new List<Project>();
            int userId = 0;
            int projectRoleId = 1;
            A.CallTo(() => projectRepository.GetFinishedProjectsByUserIdAndProjectRoleId(userId, projectRoleId)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //	Act
            var result = projectService.GetFinishedProjectsByUserIdAndProjectRoleId(userId, projectRoleId);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetFinishedProjectsByUserIdAndProjectRoleId_GivenInvalidProjectRoleId_ReturnsEmptyList() {
            // Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var projects = new List<Project>();
            int userId = 1;
            int projectRoleId = 0;
            A.CallTo(() => projectRepository.GetFinishedProjectsByUserIdAndProjectRoleId(userId, projectRoleId)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //	Act
            var result = projectService.GetFinishedProjectsByUserIdAndProjectRoleId(userId, projectRoleId);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetAllInvitations_GivenUserWithInvitations_ReturnsListOfProjects() {
            //Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var project1 = new Project { Id = 1 };
            var project2 = new Project { Id = 2 };
            var projects = new List<Project> { project1, project2 };
            int userId = 1;
            A.CallTo(() => projectRepository.GetAllInvitations(userId)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //Act
            var result = projectService.GetAllInvitations(userId);


            //Assert
            Action[] actions = {
                () => Assert.Contains(project1, result),
                () => Assert.Contains(project2, result)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetAllInvitations_GivenUserWithoutInvitations_ReturnsEmptyList() {
            //Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var projects = new List<Project>();
            int userId = 1;
            A.CallTo(() => projectRepository.GetAllInvitations(userId)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //Act
            var result = projectService.GetAllInvitations(userId);


            //Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetAllInvitations_GivenInvalidId_ReturnsEmptyList() {
            //Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var projects = new List<Project>();
            int userId = 0;
            A.CallTo(() => projectRepository.GetAllInvitations(userId)).Returns(projects.AsQueryable());

            var projectService = new ProjectService(projectRepository);

            //Act
            var result = projectService.GetAllInvitations(userId);


            //Assert
            Assert.Empty(result);
        }

        [Fact]
        public void DeleteProject_ProjectWasDeleted_ReturnsOne() {
            // Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var project = new Project { Id = 1 };
            var rowsAffected = 1;

            A.CallTo(() => projectRepository.Remove(project)).Returns(rowsAffected);

            var projectService = new ProjectService(projectRepository);

            // Act
            var result = projectService.DeleteProject(project);

            //Arrange
            Assert.Equal(1, result);
        }

        [Fact]
        public void DeleteProject_ProjectWasNotDeleted_ReturnsZero() {
            // Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var project = new Project { Id = 1 };
            var rowsAffected = 0;

            A.CallTo(() => projectRepository.Remove(project)).Returns(rowsAffected);

            var projectService = new ProjectService(projectRepository);

            // Act
            var result = projectService.DeleteProject(project);

            //Arrange
            Assert.Equal(0, result);
        }

        [Fact]
        public void UpdateProject_ProjectWasUpdated_ReturnsOne() {
            // Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var project = new Project { Id = 1 };
            var rowsAffected = 1;

            A.CallTo(() => projectRepository.Update(project)).Returns(rowsAffected);

            var projectService = new ProjectService(projectRepository);

            // Act
            var result = projectService.UpdateProject(project);

            //Arrange
            Assert.Equal(1, result);
        }

        [Fact]
        public void UpdateProject_ProjectWasNotDeleted_ReturnsZero() {
            // Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var project = new Project { Id = 1 };
            var rowsAffected = 0;

            A.CallTo(() => projectRepository.Update(project)).Returns(rowsAffected);

            var projectService = new ProjectService(projectRepository);

            // Act
            var result = projectService.UpdateProject(project);

            //Arrange
            Assert.Equal(0, result);
        }

        [Fact]
        public void FinishProject_ProjectWasFinished_ReturnsOne() {
            // Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var project = new Project { Id = 1};
            var rowsAffected = 1;

            A.CallTo(() => projectRepository.FinishProject(project.Id)).Returns(rowsAffected);

            var projectService = new ProjectService(projectRepository);

            // Act
            var result = projectService.FinishProject(project.Id);

            //Arrange
            Assert.Equal(1, result);
        }

        [Fact]
        public void FinishProject_ProjectWasNotFinished_ReturnsZero() {
            // Arrange
            var projectRepository = A.Fake<IProjectRepository>();
            var project = new Project { Id = 1};
            var rowsAffected = 0;

            A.CallTo(() => projectRepository.FinishProject(project.Id)).Returns(rowsAffected);

            var projectService = new ProjectService(projectRepository);

            // Act
            var result = projectService.FinishProject(project.Id);

            //Arrange
            Assert.Equal(0, result);
        }
    }
}

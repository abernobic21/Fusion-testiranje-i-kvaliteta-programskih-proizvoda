using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using EntitiesLayer.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BusinessLogic.IntegrationTests.Services {

    [CollectionDefinition("Non-Parallel Collection", DisableParallelization = true)]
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
            Project project = new Project { Id = 100, Name = "Projekt" };
            project.TeamMembers.Add(teamMember);
            int numberOfAffectedRows;

            //Act
            numberOfAffectedRows = AddProject(project);

            //Assert
            Assert.Equal(2, numberOfAffectedRows);
        }

        private int AddProject(Project project) {
            int numberOfAffectedRows;
            using (var projectRepository = new ProjectRepository()) {
                ProjectService projectService = new ProjectService(projectRepository);
                numberOfAffectedRows = projectService.AddProject(project);
            }

            return numberOfAffectedRows;
        }

        [Fact]
        public void GetProjectsByUserId_GivenIdOfUserWithProjects_ReturnsProjectsList() {
            //Arrange
            List<Project> projects;
            User user = new User { Id = 1 };

            //Act
            projects = GetProjectsByUserId(user);

            //Arrange
            Assert.NotEmpty(projects);
        }

        [Fact]
        public void GetProjectsByUserId_GivenIdOfUserWithoutProjects_ReturnsEmptyList() {
            //Arrange
            List<Project> projects;
            User user = new User { Id = 0 };
            //Act
            projects = GetProjectsByUserId(user);


            //Arrange
            Assert.Empty(projects);
        }

        private List<Project> GetProjectsByUserId(User user) {
            List<Project> projects;
            using (var projectRepository = new ProjectRepository()) {
                ProjectService projectService = new ProjectService(projectRepository);
                projects = projectService.GetProjectsByUserId(user.Id);
            }

            return projects;
        }


        [Fact]
        public void GetProjectsByUserAndProjectRole_GivenValidIds_ReturnsProjectsList() {
            // Arrange
            User user = new User { Id = 1, };
            ProjectRole projectRole = new ProjectRole { Id = 1 };
            List<Project> projects;

            //	Act
            projects = GetProjectsByUserAndProjectRole(user, projectRole);

            // Assert
            Assert.NotEmpty(projects);
        }

        [Fact]
        public void GetProjectsByUserAndProjectRole_GivenInvalidUserId_ReturnsEmptyList() {
            // Arrange
            User user = new User { Id = 0, };
            ProjectRole projectRole = new ProjectRole { Id = 1 };
            List<Project> projects;

            //	Act
            projects = GetProjectsByUserAndProjectRole(user, projectRole);


            // Assert
            Assert.Empty(projects);
        }

        [Fact]
        public void GetProjectsByUserAndProjectRole_GivenInvalidProjectRoleId_ReturnsEmptyList() {
            // Arrange
            User user = new User { Id = 1, };
            ProjectRole projectRole = new ProjectRole { Id = 0 };
            List<Project> projects;

            //	Act
            projects = GetProjectsByUserAndProjectRole(user, projectRole);


            // Assert
            Assert.Empty(projects);
        }

        [Fact]
        public void GetProjectsByUserAndProjectRole_GivenInvalidIds_ReturnsEmptyList() {
            // Arrange
            User user = new User { Id = 0, };
            ProjectRole projectRole = new ProjectRole { Id = 0 };
            List<Project> projects;

            //	Act
            projects = GetProjectsByUserAndProjectRole(user, projectRole);


            // Assert
            Assert.Empty(projects);
        }

        private List<Project> GetProjectsByUserAndProjectRole(User user, ProjectRole projectRole) {
            List<Project> projects;
            using (var projectRepository = new ProjectRepository()) {
                ProjectService projectService = new ProjectService(projectRepository);
                projects = projectService.GetProjectsByUserAndProjectRole(user.Id, projectRole.Id);
            }

            return projects;
        }

        [Fact]
        public void GetProjectById_GivenValidProjectId_ReturnsProject() {
            //Arrange
            Project project;
            int expectedProjectId = 1;

            //Act
            project = GetProjectById(expectedProjectId);

            //Assert
            Assert.Equal(expectedProjectId, project.Id);
        }

        [Fact]
        public void GetProjectById_GivenInvalidProjectId_ReturnsNull() {
            //Arrange
            Project project;
            int projectId = 0;

            //Act
            project = GetProjectById(projectId);


            //Assert
            Assert.Null(project);
        }

        private Project GetProjectById(int expectedProjectId) {
            Project project;
            using (var projectRepository = new ProjectRepository()) {
                ProjectService projectService = new ProjectService(projectRepository);
                project = projectService.GetProjectById(expectedProjectId);
            }

            return project;
        }

        [Fact]
        public void GetUnfinishedProjectsAsViewsByUserId_GivenIdOfUserWithProjects_ReturnsUnfinishedProjectsViewsList() {
            //Arrange
            User user = new User { Id = 1 };
            List<UnfinishedProjectView> unfinishedProjects;

            //Act
            unfinishedProjects = GetUnfinishedProjectsAsViiewsByUserId(user);

            //Assert
            Assert.NotEmpty(unfinishedProjects);
        }

        [Fact]
        public void GetUnfinishedProjectsAsViewsByUserId_GivenIdOfUserWithoutProjects_ReturnEmptyList() {
            //Arrange
            User user = new User { Id = 0 };
            List<UnfinishedProjectView> unfinishedProjects;

            //Act
            unfinishedProjects = GetUnfinishedProjectsAsViiewsByUserId(user);

            //Assert
            Assert.Empty(unfinishedProjects);
        }

        private List<UnfinishedProjectView> GetUnfinishedProjectsAsViiewsByUserId(User user) {
            List<UnfinishedProjectView> unfinishedProjects;
            using (var projectRepository = new ProjectRepository()) {
                ProjectService projectService = new ProjectService(projectRepository);
                unfinishedProjects = projectService.GetUnfinishedProjectsAsViewsByUserId(user.Id);
            }

            return unfinishedProjects;
        }

        [Fact]
        public void GetFinishedProjectsAsViewsByUserId_GivenIdOfUserWithFinishedProjects_ReturnsFinishedProjectsViewsList() {
            //Arrange
            User user = new User { Id = 1 };
            List<FinishedProjectView> finishedProjects;

            //Act
            finishedProjects = GetFinishedProjectsAsViewsByUserId(user);


            //Assert
            Assert.NotEmpty(finishedProjects);
        }

        [Fact]
        public void GetFinishedProjectsAsViewsByUserId_GivenIdOfUserWithoutFinishedProjects_ReturnsEmptyList() {
            //Arrange
            User user = new User { Id = 0 };
            List<FinishedProjectView> finishedProjects;

            //Act
            finishedProjects = GetFinishedProjectsAsViewsByUserId(user);

            //Assert
            Assert.Empty(finishedProjects);
        }

        private List<FinishedProjectView> GetFinishedProjectsAsViewsByUserId(User user) {
            List<FinishedProjectView> finishedProjects;
            using (var projectRepository = new ProjectRepository()) {
                ProjectService projectService = new ProjectService(projectRepository);
                finishedProjects = projectService.GetFinishedProjectsAsViewsByUserId(user.Id);
            }

            return finishedProjects;
        }

        [Fact]
        public void GetFinishedProjectsByUserIdAndProjectRoleId_GivenValidIds_ReturnsProjectsList() {
            //Arrange
            User user = new User { Id = 1 };
            ProjectRole projectRole = new ProjectRole { Id = 1 };
            List<Project> projects;

            //Act
            projects = GetFinishedProjectsByUserIdAndProjectRoleId(user, projectRole);


            //Assert
            Assert.NotEmpty(projects);
        }

        [Fact]
        public void GetFinishedProjectsByUserIdAndProjectRoleId_GivenInvalidUserId_ReturnsEmptyList() {
            //Arrange
            User user = new User { Id = 0 };
            ProjectRole projectRole = new ProjectRole { Id = 1 };
            List<Project> projects;

            //Act
            projects = GetFinishedProjectsByUserIdAndProjectRoleId(user, projectRole);


            // Assert
            Assert.Empty(projects);
        }

        [Fact]
        public void GetFinishedProjectsByUserIdAndProjectRoleId_GivenInvalidRoleId_ReturnsEmptyList() {
            // Arrange
            User user = new User { Id = 1 };
            ProjectRole projectRole = new ProjectRole { Id = 0 };
            List<Project> projects;

            //	Act
            projects = GetFinishedProjectsByUserIdAndProjectRoleId(user, projectRole);


            // Assert
            Assert.Empty(projects);
        }

        [Fact]
        public void GetFinishedProjectsByUserIdAndProjectRoleId_GivenInvalidIds_ReturnsEmptyList() {
            //Arrange
            User user = new User { Id = 0 };
            ProjectRole projectRole = new ProjectRole { Id = 0 };
            List<Project> projects;

            //Act
            projects = GetFinishedProjectsByUserIdAndProjectRoleId(user, projectRole);

            //Assert
            Assert.Empty(projects);
        }

        private List<Project> GetFinishedProjectsByUserIdAndProjectRoleId(User user, ProjectRole projectRole) {
            List<Project> projects;
            using (var projectRepository = new ProjectRepository()) {
                ProjectService projectService = new ProjectService(projectRepository);
                projects = projectService.GetFinishedProjectsByUserIdAndProjectRoleId(user.Id, projectRole.Id);
            }

            return projects;
        }

        [Fact]
        public void GetAllInvitations_GivenUserWithInvitations_ReturnsListOfProjects() {
            //Arrange
            User user = new User { Id = 2 };
            List<Project> projectInvitations;

            //Act
            using (var projectRepository = new ProjectRepository()) {
                ProjectService projectService = new ProjectService(projectRepository);
                projectInvitations = projectService.GetAllInvitations(user.Id);
            }

            //Assert
            Assert.NotEmpty(projectInvitations);
        }

        [Fact]
        public void GetAllInvitations_GivenUserWithoutInvitations_ReturnsEmptyList() {
            //Arrange
            User user = new User { Id = 1 };
            List<Project> projectInvitations;

            //Act
            projectInvitations = GetAllInvitations(user);


            //Assert
            Assert.Empty(projectInvitations);
        }

        [Fact]
        public void GetAllInvitations_GivenInvalidId_ReturnsEmptyList() {
            //Arrange
            User user = new User { Id = 0 };
            List<Project> projectInvitations;

            //Act
            projectInvitations = GetAllInvitations(user);

            //Assert
            Assert.Empty(projectInvitations);
        }

        private List<Project> GetAllInvitations(User user) {
            List<Project> projectInvitations;
            using (var projectRepository = new ProjectRepository()) {
                ProjectService projectService = new ProjectService(projectRepository);
                projectInvitations = projectService.GetAllInvitations(user.Id);
            }

            return projectInvitations;
        }

        [Fact]
        public void DeleteProject_ProjectWasDeleted_ReturnsChanges() {
            //Arrange
            Project project = new Project { Id = 1};
            int affectedRows;

            //Act
            affectedRows = DeleteProject(project);


            //Arrange
            Assert.NotEqual(0, affectedRows);
        }

        [Fact]
        public void DeleteProject_ProjectWasNotDeleted_ReturnsChanges() {
            //Arrange
            Project project = new Project { Id = 0 };
            int affectedRows;

            //Act
            affectedRows = DeleteProject(project);

            //Arrange
            Assert.Equal(0, affectedRows);
        }

        private int DeleteProject(Project project) {
            int affectedRows;
            using (var projectRepository = new ProjectRepository()) {
                ProjectService projectService = new ProjectService(projectRepository);
                affectedRows = projectService.DeleteProject(project);
            }

            return affectedRows;
        }

        [Fact]
        public void UpdateProject_ProjectWasUpdated_ReturnsOne() {
            // Arrange
            Project updatedProject = new Project { Id = 1, Name = "Novi naziv" };
            int affectedRows;

            // Act
            affectedRows = UpdateProject(updatedProject);


            //Arrange
            Assert.Equal(1, affectedRows);
        }

        [Fact]
        public void UpdateProject_ProjectWasUpdated_ReturnsZero() {
            // Arrange
            Project updatedProject = new Project { Id = 0, Name = "Novi naziv" };
            int affectedRows;

            // Act
            affectedRows = UpdateProject(updatedProject);

            //Arrange
            Assert.Equal(0, affectedRows);
        }

        private int UpdateProject(Project updatedProject) {
            int affectedRows;
            using (var projectRepository = new ProjectRepository()) {
                ProjectService projectService = new ProjectService(projectRepository);
                affectedRows = projectService.UpdateProject(updatedProject);
            }

            return affectedRows;
        }

        [Fact]
        public void FinishProject_ProjectWasFinished_ReturnsOne() {
            // Arrange
            Project projectToFinish = new Project { Id = 2};
            int affectedRows;

            // Act
            affectedRows = FinishProject(projectToFinish);


            //Arrange
            Assert.Equal(1, affectedRows);
        }

        [Fact]
        public void FinishProject_GivenInvalidId_ReturnsZero() {
            // Arrange
            Project projectToFinish = new Project { Id = 0 };
            int affectedRows;

            // Act
            affectedRows = FinishProject(projectToFinish);

            //Arrange
            Assert.Equal(0, affectedRows);
        }

        private static int FinishProject(Project projectToFinish) {
            int affectedRows;
            using (var projectRepository = new ProjectRepository()) {
                ProjectService projectService = new ProjectService(projectRepository);
                affectedRows = projectService.FinishProject(projectToFinish.Id);
            }

            return affectedRows;
        }
    }
}

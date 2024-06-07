using BusinessLogicLayer.Services;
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
    public class TeamMemberService_Tests {

        [Fact]
        public void GetTeamMember_GivenValidIds_ReturnsTeamMember() {
            // Arrange
            var teamMemberRepository = A.Fake<ITeamMemberRepository>();
            var projectId = 1;
            var userId = 1;
            var teamMember = new TeamMember { ProjectId = projectId, UserId = userId };
            var teamMembers = new List<TeamMember> { teamMember }.AsQueryable();
            A.CallTo(() => teamMemberRepository.GetTeamMember(userId, projectId)).Returns(teamMembers);

            var teamMemberService = new TeamMemberService(teamMemberRepository);

            // Act
            var result = teamMemberService.GetTeamMember(userId, projectId);

            // Assert
            Action[] actions = {
                () => Assert.Equal(projectId, result.ProjectId),
                () => Assert.Equal(userId, result.UserId)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetTeamMember_GivenInvalidIds_ReturnsNull() {
            // Arrange
            var teamMemberRepository = A.Fake<ITeamMemberRepository>();
            var projectId = 0;
            var userId = 0;
            var teamMembers = new List<TeamMember>().AsQueryable();
            A.CallTo(() => teamMemberRepository.GetTeamMember(userId, projectId)).Returns(teamMembers);

            var teamMemberService = new TeamMemberService(teamMemberRepository);

            // Act
            var result = teamMemberService.GetTeamMember(userId, projectId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetTeamMember_GivenInvalidProjectId_ReturnsNull() {
            // Arrange
            var teamMemberRepository = A.Fake<ITeamMemberRepository>();
            var projectId = 0;
            var userId = 1;
            var teamMembers = new List<TeamMember>().AsQueryable();
            A.CallTo(() => teamMemberRepository.GetTeamMember(userId, projectId)).Returns(teamMembers);

            var teamMemberService = new TeamMemberService(teamMemberRepository);

            // Act
            var result = teamMemberService.GetTeamMember(userId, projectId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetTeamMember_GivenInvalidUserId_ReturnsNull() {
            // Arrange
            var teamMemberRepository = A.Fake<ITeamMemberRepository>();
            var projectId = 1;
            var userId = 0;
            var teamMembers = new List<TeamMember>().AsQueryable();
            A.CallTo(() => teamMemberRepository.GetTeamMember(userId, projectId)).Returns(teamMembers);

            var teamMemberService = new TeamMemberService(teamMemberRepository);

            // Act
            var result = teamMemberService.GetTeamMember(userId, projectId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetTeamMembersByProjectId_GivenProjectWithTeamMembers_ReturnsTeamMembersList() {
            // Arrange
            var teamMemberRepository = A.Fake<ITeamMemberRepository>();
            var projectId = 1;
            var teamMember1 = new TeamMember { ProjectId = projectId };
            var teamMember2 = new TeamMember { ProjectId = projectId };
            var teamMembers = new List<TeamMember> { teamMember1, teamMember2 }.AsQueryable();
            A.CallTo(() => teamMemberRepository.GetTeamMembersByProjectId(projectId)).Returns(teamMembers);

            var teamMemberService = new TeamMemberService(teamMemberRepository);

            //	Act
            var result = teamMemberService.GetTeamMembersByProjectId(projectId);

            // Assert
            Action[] actions = {
                () => Assert.Contains(teamMember1, result),
                () => Assert.Contains(teamMember2, result)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetTeamMembersByProjectId_GivenProjectWithNoTeamMembers_ReturnsEmptyList() {
            // Arrange
            var teamMemberRepository = A.Fake<ITeamMemberRepository>();
            var projectId = 1;
            var teamMembers = new List<TeamMember>().AsQueryable();
            A.CallTo(() => teamMemberRepository.GetTeamMembersByProjectId(projectId)).Returns(teamMembers);

            var teamMemberService = new TeamMemberService(teamMemberRepository);

            //	Act
            var result = teamMemberService.GetTeamMembersByProjectId(projectId);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetTeamMembersByProjectId_GivenInvalidId_ReturnsEmptyList() {
            // Arrange
            var teamMemberRepository = A.Fake<ITeamMemberRepository>();
            var projectId = 0;
            var teamMembers = new List<TeamMember>().AsQueryable();
            A.CallTo(() => teamMemberRepository.GetTeamMembersByProjectId(projectId)).Returns(teamMembers);

            var teamMemberService = new TeamMemberService(teamMemberRepository);

            //	Act
            var result = teamMemberService.GetTeamMembersByProjectId(projectId);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetProjectTeamMembers_GivenProjectWithTeamMembers_ReturnsTeamMembersList() {
            // Arrange
            var teamMemberRepository = A.Fake<ITeamMemberRepository>();
            var projectId = 1;
            var teamMember1 = new TeamMember { ProjectId = projectId };
            var teamMember2 = new TeamMember { ProjectId = projectId };
            var teamMembers = new List<TeamMember> { teamMember1, teamMember2 }.AsQueryable();
            A.CallTo(() => teamMemberRepository.GetProjectTeamMembers(projectId)).Returns(teamMembers);

            var teamMemberService = new TeamMemberService(teamMemberRepository);

            //	Act
            var result = teamMemberService.GetProjectTeamMembers(projectId);

            // Assert
            Action[] actions = {
                () => Assert.Contains(teamMember1, result),
                () => Assert.Contains(teamMember2, result)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetProjectTeamMembers_GivenProjectWithNoTeamMembers_ReturnsEmptyList() {
            // Arrange
            var teamMemberRepository = A.Fake<ITeamMemberRepository>();
            var projectId = 1;
            var teamMembers = new List<TeamMember>().AsQueryable();
            A.CallTo(() => teamMemberRepository.GetProjectTeamMembers(projectId)).Returns(teamMembers);

            var teamMemberService = new TeamMemberService(teamMemberRepository);

            //	Act
            var result = teamMemberService.GetProjectTeamMembers(projectId);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetProjectTeamMembers_GivenInvalidId_ReturnsEmptyList() {
            // Arrange
            var teamMemberRepository = A.Fake<ITeamMemberRepository>();
            var projectId = 0;
            var teamMembers = new List<TeamMember>().AsQueryable();
            A.CallTo(() => teamMemberRepository.GetProjectTeamMembers(projectId)).Returns(teamMembers);

            var teamMemberService = new TeamMemberService(teamMemberRepository);

            //	Act
            var result = teamMemberService.GetProjectTeamMembers(projectId);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void AddTeamMember_TeamMemberWasAdded_ReturnsOne() {
            // Arrange
            var teamMemberRepository = A.Fake<ITeamMemberRepository>();
            var userToAdd = new User { Id = 1};
            var project = new Project { Id = 1 };
            var rowsAffected = 1;

            A.CallTo(() => teamMemberRepository.AddTeamMember(userToAdd.Id, project.Id)).Returns(rowsAffected);

            var teamMemberService = new TeamMemberService(teamMemberRepository);

            // Act
            var result = teamMemberService.AddTeamMember(userToAdd, project);

            //Arrange
            Assert.Equal(1, result);
        }

        [Fact]
        public void AddTeamMember_TeamMemberWasNotAdded_ReturnsZero() {
            // Arrange
            var teamMemberRepository = A.Fake<ITeamMemberRepository>();
            var userToAdd = new User { Id = 0 };
            var project = new Project { Id = 0 };
            var rowsAffected = 0;

            A.CallTo(() => teamMemberRepository.AddTeamMember(userToAdd.Id, project.Id)).Returns(rowsAffected);

            var teamMemberService = new TeamMemberService(teamMemberRepository);

            // Act
            var result = teamMemberService.AddTeamMember(userToAdd, project);

            //Arrange
            Assert.Equal(0, result);
        }

        [Fact]
        public void AcceptInvitation_GivenValidIds_ReturnsOne() {
            // Arrange
            var teamMemberRepository = A.Fake<ITeamMemberRepository>();
            var userId = 1;
            var projectId = 1;
            var rowsAffected = 1;

            A.CallTo(() => teamMemberRepository.AcceptInvitation(userId, projectId)).Returns(rowsAffected);

            var teamMemberService = new TeamMemberService(teamMemberRepository);

            // Act
            var result = teamMemberService.AcceptInvitation(userId, projectId);

            //Arrange
            Assert.Equal(1, result);
        }

        [Fact]
        public void AcceptInvitation_GivenInvalidIdOfProject_ReturnsZero() {
            // Arrange
            var teamMemberRepository = A.Fake<ITeamMemberRepository>();
            var userId = 1;
            var projectId = 0;
            var rowsAffected = 0;

            A.CallTo(() => teamMemberRepository.AcceptInvitation(userId, projectId)).Returns(rowsAffected);

            var teamMemberService = new TeamMemberService(teamMemberRepository);

            // Act
            var result = teamMemberService.AcceptInvitation(userId, projectId);

            //Arrange
            Assert.Equal(0, result);
        }
       
        [Fact]
        public void AcceptInvitation_GivenInvalidIdOfUser_ReturnsZero() {
            // Arrange
            var teamMemberRepository = A.Fake<ITeamMemberRepository>();
            var userId = 0;
            var projectId = 1;
            var rowsAffected = 0;

            A.CallTo(() => teamMemberRepository.AcceptInvitation(userId, projectId)).Returns(rowsAffected);

            var teamMemberService = new TeamMemberService(teamMemberRepository);

            // Act
            var result = teamMemberService.AcceptInvitation(userId, projectId);

            //Arrange
            Assert.Equal(0, result);
        }

        [Fact]
        public void AcceptInvitation_GivenInvalidIds_ReturnsZero() {
            // Arrange
            var teamMemberRepository = A.Fake<ITeamMemberRepository>();
            var userId = 0;
            var projectId = 0;
            var rowsAffected = 0;

            A.CallTo(() => teamMemberRepository.AcceptInvitation(userId, projectId)).Returns(rowsAffected);

            var teamMemberService = new TeamMemberService(teamMemberRepository);

            // Act
            var result = teamMemberService.AcceptInvitation(userId, projectId);

            //Arrange
            Assert.Equal(0, result);
        }

        [Theory]
        [InlineData(1, 1)]
        [InlineData(1, 0)]
        [InlineData(0, 1)]
        [InlineData(0, 0)]
        public void RejectInvitation_GivenData_ReturnsZero(int userId, int projectId) {
            // Arrange
            var teamMemberRepository = A.Fake<ITeamMemberRepository>();
            var rowsAffected = 0;

            A.CallTo(() => teamMemberRepository.AcceptInvitation(userId, projectId)).Returns(rowsAffected);

            var teamMemberService = new TeamMemberService(teamMemberRepository);

            // Act
            var result = teamMemberService.AcceptInvitation(userId, projectId);

            // Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public void RemoveTeamMember_TeamMemberWasRemoved_ReturnsOne() {
            // Arrange
            var teamMemberRepository = A.Fake<ITeamMemberRepository>();
            var teamMemberToRemove = new TeamMember { UserId = 1, ProjectId = 1 };
            var rowsAffected = 1;

            A.CallTo(() => teamMemberRepository.Remove(teamMemberToRemove)).Returns(rowsAffected);

            var teamMemberService = new TeamMemberService(teamMemberRepository);

            // Act
            var result = teamMemberService.RemoveTeamMember(teamMemberToRemove);

            //Arrange
            Assert.Equal(1, result);
        }

        [Fact]
        public void RemoveTeamMember_TeamMemberWasNotRemoved_ReturnsZero() {
            // Arrange
            var teamMemberRepository = A.Fake<ITeamMemberRepository>();
            var teamMemberToRemove = new TeamMember { UserId = 1, ProjectId = 1 };
            var rowsAffected = 0;

            A.CallTo(() => teamMemberRepository.Remove(teamMemberToRemove)).Returns(rowsAffected);

            var teamMemberService = new TeamMemberService(teamMemberRepository);

            // Act
            var result = teamMemberService.RemoveTeamMember(teamMemberToRemove);

            //Arrange
            Assert.Equal(0, result);
        }
    }
}

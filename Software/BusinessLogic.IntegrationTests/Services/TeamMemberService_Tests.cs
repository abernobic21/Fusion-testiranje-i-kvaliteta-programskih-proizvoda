using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BusinessLogic.IntegrationTests.Services {
    public class TeamMemberService_Tests {

        public TeamMemberService_Tests() {
            DatabaseHelper.ResetDatabase();
        }

        [Fact]
        public void GetTeamMember_GivenValidIds_ReturnsTeamMember() {
            // Arrange
            int userId = 1;
            int projectId = 1;
            TeamMember teamMember;

            // Act
            teamMember = GetTeamMember(userId, projectId);

            // Assert
            Action[] actions = {
                () => Assert.Equal(projectId, teamMember.ProjectId),
                () => Assert.Equal(userId, teamMember.UserId)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetTeamMember_GivenInvalidUserId_ReturnsNull() {
            // Arrange
            int userId = 0;
            int projectId = 1;
            TeamMember teamMember;

            // Act
            teamMember = GetTeamMember(userId, projectId);

            // Assert
            Assert.Null(teamMember);
        }

        [Fact]
        public void GetTeamMember_GivenInvalidProjectId_ReturnsNull() {
            // Arrange
            int userId = 1;
            int projectId = 0;
            TeamMember teamMember;

            // Act
            teamMember = GetTeamMember(userId, projectId);
            
            // Assert
            Assert.Null(teamMember);
        }

        private TeamMember GetTeamMember(int userId, int projectId) {
            TeamMember teamMember;
            using (var teamMemberRepository = new TeamMemberRepository()) {
                TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);
                teamMember = teamMemberService.GetTeamMember(userId, projectId);
            }

            return teamMember;
        }

        [Fact]
        public void GetTeamMembersByProjectId_GivenValidProjectId_ReturnsTeamMembers() {
            // Arrange
            int projectId = 1;
            List<TeamMember> teamMembers;

            // Act
            teamMembers = GetTeamMembersByProjectId(projectId);

            // Assert
            Assert.NotEmpty(teamMembers);
        }

        [Fact]
        public void GetTeamMembersByProjectId_GivenInvalidProjectId_ReturnsEmptyList() {
            // Arrange
            int projectId = 0;
            List<TeamMember> teamMembers;

            // Act
            teamMembers = GetTeamMembersByProjectId(projectId);

            // Assert
            Assert.Empty(teamMembers);
        }

        private List<TeamMember> GetTeamMembersByProjectId(int projectId) {
            List<TeamMember> teamMembers;
            using (var teamMemberRepository = new TeamMemberRepository()) {
                TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);
                teamMembers = teamMemberService.GetTeamMembersByProjectId(projectId);
            }

            return teamMembers;
        }

        [Fact]
        public void AddTeamMember_GivenValidProjectAndUser_ReturnsTeamMembers() {
            // Arrange
            User user = new User { Id = 2 };
            Project project = new Project { Id = 2 };
            int numberOfAffectedRows;

            // Act
            numberOfAffectedRows = AddTeamMember(user, project);

            // Assert
            Assert.Equal(1, numberOfAffectedRows);
        }

        [Fact]
        public void AddTeamMember_GivenInvalidUserId_ReturnsZero() {
            // Arrange
            User user = new User { Id = 0 };
            Project project = new Project { Id = 2 };
            int numberOfAffectedRows;

            // Act
            numberOfAffectedRows = AddTeamMember(user, project);

            // Assert
            Assert.Equal(0, numberOfAffectedRows);
        }

        [Fact]
        public void AddTeamMember_GivenInvalidProjectid_ReturnsZero() {
            // Arrange
            User user = new User { Id = 2 };
            Project project = new Project { Id = 0 };
            int numberOfAffectedRows;

            // Act
            numberOfAffectedRows = AddTeamMember(user, project);

            // Assert
            Assert.Equal(0, numberOfAffectedRows);
        }

        [Fact]
        public void AddTeamMember_GivenInvalidIds_ReturnsZero() {
            // Arrange
            User user = new User { Id = 0 };
            Project project = new Project { Id = 0 };
            int numberOfAffectedRows;

            // Act
            numberOfAffectedRows = AddTeamMember(user, project);

            // Assert
            Assert.Equal(0, numberOfAffectedRows);
        }

        private int AddTeamMember(User user, Project project) {
            int numberOfAffectedRows;
            using (var teamMemberRepository = new TeamMemberRepository()) {
                TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);
                numberOfAffectedRows = teamMemberService.AddTeamMember(user, project);
            }

            return numberOfAffectedRows;
        }

        [Fact]
        public void GetProjectTeamMembers_GivenValidProjectId_ReturnsTeamMembers() {
            // Arrange
            int projectId = 1;
            List<TeamMember> teamMembers;

            // Act
            teamMembers = GetProjectTeamMembers(projectId);

            // Assert
            Assert.NotEmpty(teamMembers);
        }

        [Fact]
        public void GetProjectTeamMembers_GivenInvalidProjectId_ReturnsEmptyList() {
            // Arrange
            int projectId = 0;
            List<TeamMember> teamMembers;

            // Act
            teamMembers = GetProjectTeamMembers(projectId);

            // Assert
            Assert.Empty(teamMembers);
        }

        private List<TeamMember> GetProjectTeamMembers(int projectId) {
            List<TeamMember> teamMembers;
            using (var teamMemberRepository = new TeamMemberRepository()) {
                TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);
                teamMembers = teamMemberService.GetProjectTeamMembers(projectId);
            }

            return teamMembers;
        }

        [Fact]
        public void AcceptInvitation_ValidIds_ReturnsOne() {
            // Arrange
            int numberOfAffectedRows;
            int userId = 1;
            int projectId = 3;

            // Act
            numberOfAffectedRows = AcceptInvitation(userId, projectId);

            // Assert
            Assert.Equal(1, numberOfAffectedRows);
        }

        [Fact]
        public void AcceptInvitation_GivenThereIsNoTeamMate_ReturnsZero() {
            // Arrange
            int numberOfAffectedRows;
            int userId = 0;
            int projectId = 3;

            // Act
            numberOfAffectedRows = AcceptInvitation(userId, projectId);

            // Assert
            Assert.Equal(0, numberOfAffectedRows);
        }

        private int AcceptInvitation(int userId, int projectId) {
            int numberOfAffectedRows;
            using (var teamMemberRepository = new TeamMemberRepository()) {
                TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);
                numberOfAffectedRows = teamMemberService.AcceptInvitation(userId, projectId);
            }

            return numberOfAffectedRows;
        }

        [Fact]
        public void RejectInvitation_GivenTeamMember_ReturnsOne() {
            // Arrange
            int numberOfAffectedRows;
            int userId = 1;
            int projectId = 3;

            // Act
            numberOfAffectedRows = RejectInvitation(userId, projectId);

            // Assert
            Assert.Equal(1, numberOfAffectedRows);
        }

        private int RejectInvitation(int userId, int projectId) {
            int numberOfAffectedRows;
            using (var teamMemberRepository = new TeamMemberRepository()) {
                TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);
                numberOfAffectedRows = teamMemberService.RejectInvitation(userId, projectId);
            }

            return numberOfAffectedRows;
        }

        [Fact]
        public void RemoveTeamMember_GivenValidTeamMember_ReturnsChanges() {
            // Arrange
            int numberOfAffectedRows;
            TeamMember teamMember = new TeamMember { UserId = 1, ProjectId = 1 };

            // Act
            numberOfAffectedRows = RemoveTeamMember(teamMember);

            // Assert
            Assert.NotEqual(0, numberOfAffectedRows);
        }

        [Fact]
        public void RemoveTeamMember_GivenTeamMemberWhoDidntAcceptInvitation_ReturnsChanges() {
            // Arrange
            int numberOfAffectedRows;
            TeamMember teamMember = new TeamMember { UserId = 1, ProjectId = 3 };

            // Act
            numberOfAffectedRows = RemoveTeamMember(teamMember);

            // Assert
            Assert.NotEqual(0, numberOfAffectedRows);
        }

        [Fact]
        public void RemoveTeamMember_GivenInvalidTeamMember_ReturnsZero() {
            // Arrange
            int numberOfAffectedRows;
            TeamMember teamMember = new TeamMember { UserId = 0, ProjectId = 0 };

            // Act
            numberOfAffectedRows = RemoveTeamMember(teamMember);

            // Assert
            Assert.Equal(0, numberOfAffectedRows);
        }

        private int RemoveTeamMember(TeamMember teamMember) {
            int numberOfAffectedRows;
            using (var teamMemberRepository = new TeamMemberRepository()) {
                TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);
                numberOfAffectedRows = teamMemberService.RemoveTeamMember(teamMember);
            }

            return numberOfAffectedRows;
        }
    }
}

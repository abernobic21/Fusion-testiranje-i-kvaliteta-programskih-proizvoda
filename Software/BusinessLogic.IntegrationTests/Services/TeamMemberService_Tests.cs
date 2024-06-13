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
            using (var teamMemberRepository = new TeamMemberRepository()) {
                TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);
                teamMember = teamMemberService.GetTeamMember(userId, projectId);
            }
            // Assert
            Action[] actions = {
                () => Assert.Equal(projectId, teamMember.ProjectId),
                () => Assert.Equal(userId, teamMember.UserId)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetTeamMember_GivenInvalidUserId_ReturnsTeamMember() {
            // Arrange
            int userId = 0;
            int projectId = 1;
            TeamMember teamMember;

            // Act
            using (var teamMemberRepository = new TeamMemberRepository()) {
                TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);
                teamMember = teamMemberService.GetTeamMember(userId, projectId);
            }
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
            using (var teamMemberRepository = new TeamMemberRepository()) {
                TeamMemberService teamMemberService = new TeamMemberService(teamMemberRepository);
                teamMember = teamMemberService.GetTeamMember(userId, projectId);
            }
            // Assert
            Assert.Null(teamMember);
        }
    }
}

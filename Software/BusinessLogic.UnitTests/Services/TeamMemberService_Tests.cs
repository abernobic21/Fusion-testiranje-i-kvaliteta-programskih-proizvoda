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
    }
}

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
    public class AssigneeService_Tests {

        [Fact]
        public void GetAssignee_GivenTaskIdAndUserId_ReturnsAssignee() {
            // Arrange

            int taskId = 1;
            int userId = 1;

            var assignee = new Assignee {
                TaskId = taskId,
                TeamMemberUserId = userId
            };

            var assignees = new List<Assignee> { assignee }.AsQueryable();
            
            var assigneeRepository = A.Fake<IAssigneeRepository>();
            A.CallTo(() => assigneeRepository.GetAssignee(taskId, userId)).Returns(assignees);

            var assigneeService = new AssigneeService(assigneeRepository);

            //	Act
            var result = assigneeService.GetAssignee(taskId, userId);

            // Assert
            Action[] actions = {
                () => Assert.Equal(taskId, result.TaskId),
                () => Assert.Equal(userId, result.TeamMemberUserId)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetAssignee_GivenInvalidIds_ReturnsNull() {
            // Arrange

            int taskId = 0;
            int userId = 0;

            var assignees = new List<Assignee> { }.AsQueryable();

            var assigneeRepository = A.Fake<IAssigneeRepository>();
            A.CallTo(() => assigneeRepository.GetAssignee(taskId, userId)).Returns(assignees);

            var assigneeService = new AssigneeService(assigneeRepository);

            //	Act
            var result = assigneeService.GetAssignee(taskId, userId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetAssignee_GivenInvalidTaskId_ReturnsNull() {
            // Arrange

            int taskId = 0;
            int userId = 1;

            var assignees = new List<Assignee> { }.AsQueryable();

            var assigneeRepository = A.Fake<IAssigneeRepository>();
            A.CallTo(() => assigneeRepository.GetAssignee(taskId, userId)).Returns(assignees);

            var assigneeService = new AssigneeService(assigneeRepository);

            //	Act
            var result = assigneeService.GetAssignee(taskId, userId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetAssignee_GivenInvalidUserId_ReturnsNull() {
            // Arrange

            int taskId = 1;
            int userId = 0;

            var assignees = new List<Assignee> { }.AsQueryable();

            var assigneeRepository = A.Fake<IAssigneeRepository>();
            A.CallTo(() => assigneeRepository.GetAssignee(taskId, userId)).Returns(assignees);

            var assigneeService = new AssigneeService(assigneeRepository);

            //	Act
            var result = assigneeService.GetAssignee(taskId, userId);

            // Assert
            Assert.Null(result);
        }

    }
}

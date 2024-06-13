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
    public class AssigneeService_Tests {

        public AssigneeService_Tests()
        {
            DatabaseHelper.ResetDatabase();
        }

        [Fact]
        public void GetAssignee_GivenTaskIdAndUserId_ReturnsAssignee() {

            // Arrange
            Assignee assignee;
            int taskId = 1;
            int userId = 1;

            //	Act
            assignee = GetAssignee(taskId, userId);

            // Assert
            Action[] actions = {
                () => Assert.Equal(taskId, assignee.TaskId),
                () => Assert.Equal(userId, assignee.TeamMemberUserId)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetAssignee_GivenInvalidIds_ReturnsNull() {

            // Arrange
            Assignee assignee;
            int taskId = 0;
            int userId = 0;

            //	Act
            assignee = GetAssignee(taskId, userId);

            // Assert
            Assert.Null(assignee);
        }

        [Fact]
        public void GetAssignee_GivenInvalidTaskId_ReturnsNull() {
            // Arrange
            Assignee assignee;
            int taskId = 0;
            int userId = 1;

            //	Act
            assignee = GetAssignee(taskId, userId);

            // Assert
            Assert.Null(assignee);
        }

        [Fact]
        public void GetAssignee_GivenInvalidUserId_ReturnsNull() {
            // Arrange
            Assignee assignee;
            int taskId = 1;
            int userId = 0;

            //	Act
            assignee = GetAssignee(taskId, userId);

            // Assert
            Assert.Null(assignee);
        }

        private Assignee GetAssignee(int taskId, int userId) {
            Assignee assignee;

            using (var assigneeRepository = new AssigneeRepository()) {
                AssigneeService assigneeService = new AssigneeService(assigneeRepository);

                assignee = assigneeService.GetAssignee(taskId, userId);
            }
            return assignee;
        }
    }
}

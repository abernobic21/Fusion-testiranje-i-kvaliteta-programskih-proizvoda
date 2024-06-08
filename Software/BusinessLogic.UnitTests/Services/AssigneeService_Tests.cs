using BusinessLogicLayer.Services;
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

        [Fact]
        public void GetAssigneesAsViewsByTaskId_GivenTaskId_ReturnsAssigneesViews() {
            // Arrange

            int taskId = 1;

            var assigneeView1 = new AssigneeView {
                Username = "Username1",
                ProjectRole = "ProjectRole1"
            };

            var assigneeView2 = new AssigneeView {
                Username = "Username2",
                ProjectRole = "ProjectRole2"
            };

            var assigneesViews = new List<AssigneeView> { assigneeView1, assigneeView2 }.AsQueryable();

            var assigneeRepository = A.Fake<IAssigneeRepository>();
            A.CallTo(() => assigneeRepository.GetTaskAssigneesAsViews(taskId)).Returns(assigneesViews);

            var assigneeService = new AssigneeService(assigneeRepository);

            //	Act
            var result = assigneeService.GetAssigneesAsViewsByTaskId(taskId);

            // Assert
            Action[] actions = {
                () => Assert.Contains(assigneeView1, result),
                () => Assert.Contains(assigneeView2, result)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetAssigneesAsViewsByTaskId_GivenInvalidTaskId_ReturnsEmptyList() {
            // Arrange

            int taskId = 0;

            var assigneesViews = new List<AssigneeView> { }.AsQueryable();

            var assigneeRepository = A.Fake<IAssigneeRepository>();
            A.CallTo(() => assigneeRepository.GetTaskAssigneesAsViews(taskId)).Returns(assigneesViews);

            var assigneeService = new AssigneeService(assigneeRepository);

            //	Act
            var result = assigneeService.GetAssigneesAsViewsByTaskId(taskId);

            // Assert
            Assert.Empty(result);
        }


        [Fact]
        public void AddAssignees_AssigneesWereAdded_ReturnsOne() {
            // Arrange

            int rowsAffected = 2;

            Assignee assignee1 = new Assignee();
            Assignee assignee2 = new Assignee();

            var assignees = new List<Assignee> { assignee1, assignee2 };

            var assigneeRepository = A.Fake<IAssigneeRepository>();

            A.CallTo(() => assigneeRepository.AddAssignees(assignees)).Returns(rowsAffected);

            var assigneeService = new AssigneeService(assigneeRepository);

            //	Act
            var result = assigneeService.AddAssignees(assignees);

            // Assert
            Assert.Equal(result, rowsAffected);
        }

        [Fact]
        public void AddAssignees_AssigneesWereNotAdded_ReturnsZero() {
            // Arrange

            int rowsAffected = 0;

            Assignee assignee1 = new Assignee();
            Assignee assignee2 = new Assignee();

            var assignees = new List<Assignee> { assignee1, assignee2 };

            var assigneeRepository = A.Fake<IAssigneeRepository>();

            A.CallTo(() => assigneeRepository.AddAssignees(assignees)).Returns(rowsAffected);

            var assigneeService = new AssigneeService(assigneeRepository);

            //	Act
            var result = assigneeService.AddAssignees(assignees);

            // Assert
            Assert.Equal(result, rowsAffected);
        }

        [Fact]
        public void AddAssignees_AssigneesAreNull_ReturnsZero() {
            // Arrange
            int rowsAffected = 0;

            var assignees = new List<Assignee> { };

            var assigneeRepository = A.Fake<IAssigneeRepository>();

            A.CallTo(() => assigneeRepository.AddAssignees(assignees)).Returns(rowsAffected);

            var assigneeService = new AssigneeService(assigneeRepository);

            //	Act
            var result = assigneeService.AddAssignees(assignees);

            // Assert
            Assert.Equal(result, rowsAffected);
        }
    }
}

using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using EntitiesLayer.Views;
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

        [Fact]
        public void GetAssigneesAsViewsByTaskId_GivenTaskId_ReturnsAssigneesViews() {
            
            // Arrange
            List<AssigneeView> assigneesViews;
            int taskId = 1;

            var assigneeView1 = new AssigneeView {
                Username = "Ivan",
                ProjectRole = "Voditelj"
            };

            var assigneeView2 = new AssigneeView {
                Username = "Livaja",
                ProjectRole = "Član"
            };
            //	Act
            assigneesViews = GetAssigneesAsViewsByTaskId(taskId);

            // Assert
            Action[] actions = {
                () => Assert.Equal(assigneeView1.Username, assigneesViews[0].Username),
                () => Assert.Equal(assigneeView1.ProjectRole, assigneesViews[0].ProjectRole),
                () => Assert.Equal(assigneeView2.Username, assigneesViews[1].Username),
                () => Assert.Equal(assigneeView2.ProjectRole, assigneesViews[1].ProjectRole)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetAssigneesAsViewsByTaskId_GivenInvalidTaskId_ReturnsEmptyList() {

            // Arrange
            List<AssigneeView> assigneesViews;
            int taskId = 0;

            //	Act
            assigneesViews = GetAssigneesAsViewsByTaskId(taskId);

            // Assert
            Assert.Empty(assigneesViews);
        }

        private List<AssigneeView> GetAssigneesAsViewsByTaskId(int taskId) {
            List<AssigneeView> assigneesViews;

            using (var assigneeRepository = new AssigneeRepository()) {
                AssigneeService assigneeService = new AssigneeService(assigneeRepository);

                assigneesViews = assigneeService.GetAssigneesAsViewsByTaskId(taskId).ToList();
            }
            return assigneesViews;
        }


        [Fact]
        public void AddAssignees_AssigneesWereAdded_ReturnsTwo() {
            
            // Arrange
            int expectedAffectedRows = 2;

            Assignee assignee1 = new Assignee { TaskId = 2, TeamMemberUserId = 1, TeamMemberProjectId = 2 };
            Assignee assignee2 = new Assignee { TaskId = 2, TeamMemberUserId = 2, TeamMemberProjectId = 2};

            var assignees = new List<Assignee> { assignee1, assignee2 };

            //	Act
            int affectedRows = AddAssignees(assignees);

            // Assert
            Assert.Equal(affectedRows, expectedAffectedRows);
        }

        [Fact]
        public void AddAssignees_AssigneesAreNull_ReturnsZero() {
            // Arrange
            int expectedAffectedRows = 0;

            var assignees = new List<Assignee> { };

            //	Act
            var affectedRows = AddAssignees(assignees);

            // Assert
            Assert.Equal(affectedRows, expectedAffectedRows);
        }

        private int AddAssignees(List<Assignee> assignees) {
            using (var assigneeRepository = new AssigneeRepository()) {
                AssigneeService assigneeService = new AssigneeService(assigneeRepository);

                return assigneeService.AddAssignees(assignees);
            }
        }
    }
}

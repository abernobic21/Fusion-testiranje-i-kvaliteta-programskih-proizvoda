using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using Xunit;

namespace BusinessLogic.IntegrationTests.Services {
    public class TaskStatusService_Tests {
        [Fact]
        public void GetAll_GivenTaskStatusesExists_ReturnsTaskStatuses() {
            // Arrange
            var taskStatus1 = new TaskStatus { Name = "Nije započet" };
            var taskStatus2 = new TaskStatus { Name = "U tijeku" };
            var taskStatus3 = new TaskStatus { Name = "Čeka pregled" };
            var taskStatus4 = new TaskStatus { Name = "Završen" };

            List<TaskStatus> taskStatuses;

            //	Act
            using (var taskStatusRepository = new TaskStatusRepository()) {
                var taskStatusService = new TaskStatusService(taskStatusRepository);

                taskStatuses = taskStatusService.GetAll();
            }
            // Assert
            Action[] actions = {
                () => Assert.Equal(taskStatus1.Name, taskStatuses[0].Name),
                () => Assert.Equal(taskStatus2.Name, taskStatuses[1].Name),
                () => Assert.Equal(taskStatus3.Name, taskStatuses[2].Name),
                () => Assert.Equal(taskStatus4.Name, taskStatuses[3].Name),
            };

            Assert.Multiple(actions);
        }
        
        [Fact]
        public void GetNotStartedStatus_GivenNotStartedStatusExists_ReturnsNotStartedStatus() {
            // Arrange
            TaskStatus taskStatus;
            var expectedTaskStatusName = "Nije započet";

            //	Act
            using (var taskStatusRepository = new TaskStatusRepository()) {
                var taskStatusService = new TaskStatusService(taskStatusRepository);

                taskStatus = taskStatusService.GetNotStartedStatus();
            }

            // Assert
            Assert.Equal(taskStatus.Name, expectedTaskStatusName);
        }

        [Fact]
        public void GetInProgressStatus_GivenInProgressStatusExists_ReturnsInProgressStatus() {
            // Arrange
            TaskStatus taskStatus;
            var expectedTaskStatusName = "U tijeku";

            //	Act
            using (var taskStatusRepository = new TaskStatusRepository()) {
                var taskStatusService = new TaskStatusService(taskStatusRepository);

                taskStatus = taskStatusService.GetInProgressStatus();
            }
            // Assert
            Assert.Equal(taskStatus.Name, expectedTaskStatusName);
        }

        [Fact]
        public void GetWaitingForReviewStatus_GivenWaitingForReviewStatusExists_ReturnsWaitingForReviewStatus() {
            // Arrange
            TaskStatus taskStatus;
            var expectedTaskStatusName = "Čeka pregled";

            //	Act
            using (var taskStatusRepository = new TaskStatusRepository()) {
                var taskStatusService = new TaskStatusService(taskStatusRepository);

                taskStatus = taskStatusService.GetWaitingForReviewStatus();
            }
            // Assert
            Assert.Equal(taskStatus.Name, expectedTaskStatusName);
        }

        [Fact]
        public void GetFinishedStatus_GivenFinishedStatusExists_ReturnsFinishedStatus() {
            // Arrange
            TaskStatus taskStatus;
            var expectedTaskStatusName = "Završen";

            //	Act
            using (var taskStatusRepository = new TaskStatusRepository()) {
                var taskStatusService = new TaskStatusService(taskStatusRepository);

                taskStatus = taskStatusService.GetFinishedStatus();
            }
            // Assert
            Assert.Equal(taskStatus.Name, expectedTaskStatusName);
        }
    }
}

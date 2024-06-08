using BusinessLogicLayer.Services;
using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using FakeItEasy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xunit;

namespace BusinessLogic.UnitTests.Services {
    public class TaskStatusService_Tests {

        [Fact]
        public void GetAll_GivenTaskStatusesExists_ReturnsTaskStatuses() {
            // Arrange
            var taskStatus1 = new TaskStatus();
            var taskStatus2 = new TaskStatus();

            var taskStatuses = new List<TaskStatus> { taskStatus1, taskStatus2 }.AsQueryable();

            var taskStatusRepository = A.Fake<ITaskStatusRepository>();
            A.CallTo(() => taskStatusRepository.GetAll()).Returns(taskStatuses);

            var taskStatusService = new TaskStatusService(taskStatusRepository);

            //	Act
            var result = taskStatusService.GetAll();

            // Assert
            Action[] actions = {
                () => Assert.Contains(taskStatus1, result),
                () => Assert.Contains(taskStatus2, result)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetAll_GivenTaskStatusesDontExists_ReturnsEmptyList() {
            // Arrange
            var taskStatuses = new List<TaskStatus> { }.AsQueryable();

            var taskStatusRepository = A.Fake<ITaskStatusRepository>();
            A.CallTo(() => taskStatusRepository.GetAll()).Returns(taskStatuses);

            var taskStatusService = new TaskStatusService(taskStatusRepository);

            //	Act
            var result = taskStatusService.GetAll();

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetNotStartedStatus_GivenNotStartedStatusExists_ReturnsNotStartedStatus() {
            // Arrange
            var expectedTaskStatusName = "Nije započet";

            var notStartedTaskStatusList = new List<TaskStatus>{
                new TaskStatus {
                    Name = expectedTaskStatusName
                }
            }.AsQueryable();


            var taskStatusRepository = A.Fake<ITaskStatusRepository>();
            A.CallTo(() => taskStatusRepository.GetNotStartedStatus()).Returns(notStartedTaskStatusList);

            var taskStatusService = new TaskStatusService(taskStatusRepository);

            //	Act
            var result = taskStatusService.GetNotStartedStatus();

            // Assert
            Assert.Equal(result.Name, expectedTaskStatusName);
        }

        [Fact]
        public void GetNotStartedStatus_GivenNotStartedStatusDoesntExists_ReturnsNull() {
            // Arrange
            var notStartedTaskStatusList = new List<TaskStatus>{ }.AsQueryable();

            var taskStatusRepository = A.Fake<ITaskStatusRepository>();
            A.CallTo(() => taskStatusRepository.GetNotStartedStatus()).Returns(notStartedTaskStatusList);

            var taskStatusService = new TaskStatusService(taskStatusRepository);

            //	Act
            var result = taskStatusService.GetNotStartedStatus();

            // Assert
            Assert.Null(result);
        }


        [Fact]
        public void GetInProgressStatus_GivenInProgressStatusExists_ReturnsInProgressStatus() {
            // Arrange
            var expectedTaskStatusName = "U tijeku";

            var inProgressTaskStatusList = new List<TaskStatus>{
                new TaskStatus {
                    Name = expectedTaskStatusName
                }
            }.AsQueryable();


            var taskStatusRepository = A.Fake<ITaskStatusRepository>();
            A.CallTo(() => taskStatusRepository.GetInProgressStatus()).Returns(inProgressTaskStatusList);

            var taskStatusService = new TaskStatusService(taskStatusRepository);

            //	Act
            var result = taskStatusService.GetInProgressStatus();

            // Assert
            Assert.Equal(result.Name, expectedTaskStatusName);
        }

        [Fact]
        public void GetInProgressStatus_GivenInProgressStatusDoesntExists_ReturnsNull() {
            // Arrange
            var InProgressTaskStatusList = new List<TaskStatus> { }.AsQueryable();


            var taskStatusRepository = A.Fake<ITaskStatusRepository>();
            A.CallTo(() => taskStatusRepository.GetInProgressStatus()).Returns(InProgressTaskStatusList);

            var taskStatusService = new TaskStatusService(taskStatusRepository);

            //	Act
            var result = taskStatusService.GetInProgressStatus();

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetWaitingForReviewStatus_GivenWaitingForReviewStatusExists_ReturnsWaitingForReviewStatus() {
            // Arrange
            var expectedTaskStatusName = "Čeka pregled";

            var waitingForReviewTaskStatusList = new List<TaskStatus>{
                new TaskStatus {
                    Name = expectedTaskStatusName
                }
            }.AsQueryable();


            var taskStatusRepository = A.Fake<ITaskStatusRepository>();
            A.CallTo(() => taskStatusRepository.GetWaitingForReviewStatus()).Returns(waitingForReviewTaskStatusList);

            var taskStatusService = new TaskStatusService(taskStatusRepository);

            //	Act
            var result = taskStatusService.GetWaitingForReviewStatus();

            // Assert
            Assert.Equal(result.Name, expectedTaskStatusName);
        }

        [Fact]
        public void GetWaitingForReviewStatus_GivenWaitingForReviewStatusDoesntExists_ReturnsNull() {
            // Arrange
            var waitingForReviewTaskStatusList = new List<TaskStatus> { }.AsQueryable();


            var taskStatusRepository = A.Fake<ITaskStatusRepository>();
            A.CallTo(() => taskStatusRepository.GetWaitingForReviewStatus()).Returns(waitingForReviewTaskStatusList);

            var taskStatusService = new TaskStatusService(taskStatusRepository);

            //	Act
            var result = taskStatusService.GetWaitingForReviewStatus();

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetFinishedStatus_GivenFinishedStatusExists_ReturnsFinishedStatus() {
            // Arrange
            var expectedTaskStatusName = "Završen";

            var finishedTaskStatusList = new List<TaskStatus>{
                new TaskStatus {
                    Name = expectedTaskStatusName
                }
            }.AsQueryable();


            var taskStatusRepository = A.Fake<ITaskStatusRepository>();
            A.CallTo(() => taskStatusRepository.GetFinishedStatus()).Returns(finishedTaskStatusList);

            var taskStatusService = new TaskStatusService(taskStatusRepository);

            //	Act
            var result = taskStatusService.GetFinishedStatus();

            // Assert
            Assert.Equal(result.Name, expectedTaskStatusName);
        }

        [Fact]
        public void GetFinishedStatus_GivenFinishedStatusDoesntExists_ReturnsNull() {
            // Arrange
            var finishedTaskStatusList = new List<TaskStatus> { }.AsQueryable();


            var taskStatusRepository = A.Fake<ITaskStatusRepository>();
            A.CallTo(() => taskStatusRepository.GetFinishedStatus()).Returns(finishedTaskStatusList);

            var taskStatusService = new TaskStatusService(taskStatusRepository);

            //	Act
            var result = taskStatusService.GetFinishedStatus();

            // Assert
            Assert.Null(result);
        }
    }
}

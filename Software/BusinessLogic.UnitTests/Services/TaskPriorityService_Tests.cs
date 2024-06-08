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
    public class TaskPriorityService_Tests {
        [Fact]
        public void GetTaskPriorities_GivenTaskPrioritiesExists_ReturnsTaskPriotiries() {
            // Arrange
            var taskPriority1 = new TaskPriority();
            var taskPriority2 = new TaskPriority();

            var taskPriorities = new List<TaskPriority> { taskPriority1, taskPriority2 }.AsQueryable();

            var taskPriorityRepository = A.Fake<ITaskPriorityRepository>();
            A.CallTo(() => taskPriorityRepository.GetTaskPriorities()).Returns(taskPriorities);

            var taskPriorityService = new TaskPriorityService(taskPriorityRepository);

            //	Act
            var result = taskPriorityService.GetTaskPriorities();

            // Assert
            Action[] actions = {
                () => Assert.Contains(taskPriority1, result),
                () => Assert.Contains(taskPriority2, result)
            };

            Assert.Multiple(actions);
        }

        [Fact]
        public void GetTaskPriorities_GivenTaskPrioritiesDontExists_ReturnsEmptyList() {
            // Arrange
            var taskPriorities = new List<TaskPriority> { }.AsQueryable();

            var taskPriorityRepository = A.Fake<ITaskPriorityRepository>();
            A.CallTo(() => taskPriorityRepository.GetTaskPriorities()).Returns(taskPriorities);

            var taskPriorityService = new TaskPriorityService(taskPriorityRepository);

            //	Act
            var result = taskPriorityService.GetTaskPriorities();

            // Assert
            Assert.Empty(result);
        }
    }
}

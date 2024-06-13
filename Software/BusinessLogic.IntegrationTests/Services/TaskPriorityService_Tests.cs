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
    public class TaskPriorityService_Tests {
        [Fact]
        public void GetTaskPriorities_GivenTaskPrioritiesExists_ReturnsTaskPriotiries() {

            // Arrange
            List<TaskPriority> taskPriorities;
            var taskPriority1 = new TaskPriority { Name = "Nizak"};
            var taskPriority2 = new TaskPriority { Name = "Srednji" };
            var taskPriority3 = new TaskPriority { Name = "Visok" };

            //	Act
            using(var taskPriorityRepository = new TaskPriorityRepository()) {
                var taskPriorityService = new TaskPriorityService(taskPriorityRepository);

                taskPriorities = taskPriorityService.GetTaskPriorities();
            }

            // Assert
            Action[] actions = {
                () => Assert.Contains(taskPriority1.Name, taskPriorities[0].Name),
                () => Assert.Contains(taskPriority2.Name, taskPriorities[1].Name),
                () => Assert.Contains(taskPriority3.Name, taskPriorities[2].Name)
            };

            Assert.Multiple(actions);
        }
    }
}

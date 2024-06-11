using BusinessLogicLayer.ServiceInterfaces;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using Xunit;

namespace BusinessLogic.IntegrationTests.Services
{
	public class TaskService_Tests
	{
		public TaskService_Tests()
		{
			DatabaseHelper.ResetDatabase();
		}


		[Fact]
		public void GetTasksByProjectId_GivenValidProjectId_ReturnsTaskWithGivenProjectId()
		{
			//Arrange
			List<Task> returnedTasks;
			int projectId = 1;

			//Act
			returnedTasks = GetTaskByProjectId(projectId);

			//Assert
			Action[] actions = {
				() => Assert.Single(returnedTasks),
				()=>Assert.Equal(projectId, returnedTasks[0].ProjectId)

			};

			Assert.Multiple(actions);
		}

		[Fact]
		public void GetTasksByProjectId_GivenInvalidProjectId_ReturnsEmptyList()
		{
			//Arrange
			List<Task> returnedTasks;
			int projectId = 0;

			//Act
			returnedTasks = GetTaskByProjectId(projectId);

			//Assert
			Assert.Empty(returnedTasks);
		}

		private List<Task> GetTaskByProjectId(int projectId)
		{
			List<Task> tasks;
			using (var repository = new TaskRepository())
			{
				TaskService taskService = new TaskService(repository);
				 tasks = taskService.GetTasksByProjectId(projectId);
			}
			return tasks;
		}




	}
}

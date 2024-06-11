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

		[Fact]
		public void GetTasksByProjectIdAndTaskStatusId_GivenValidProjectIdAndTaskStatusId_ReturnsTaskWithGivenProjectIdAndTaskStatusId()
		{
			//Arrange
			List<Task> returnedTasks;
			int projectId = 1;
			int taskStatusId = 1;

			//Act
			returnedTasks = GetTasksByProjectIdAndTaskStatusId(projectId, taskStatusId);

			//Assert
			Action[] actions = {
				() => Assert.Single(returnedTasks),
				()=>Assert.Equal(projectId, returnedTasks[0].ProjectId)

			};

			Assert.Multiple(actions);
		}

		[Fact]
		public void GetTasksByProjectIdAndTaskStatusId_GivenInvalidProjectId_ReturnsEmptyList()
		{
			//Arrange
			List<Task> returnedTasks;
			int projectId = 0;
			int taskStatusId = 1;

			//Act
			returnedTasks = GetTasksByProjectIdAndTaskStatusId(projectId, taskStatusId);

			//Assert
			Assert.Empty(returnedTasks);
		}

		[Fact]
		public void GetTasksByProjectIdAndTaskStatusId_GivenInvalidTaskStatusId_ReturnsEmptyList()
		{
			//Arrange
			List<Task> returnedTasks;
			int projectId = 1;
			int taskStatusId = 0;

			//Act
			returnedTasks = GetTasksByProjectIdAndTaskStatusId(projectId, taskStatusId);

			//Assert
			Assert.Empty(returnedTasks);
		}

		private List<Task> GetTasksByProjectIdAndTaskStatusId(int projectId, int taskStatusId)
		{
			List<Task> tasks;
			using (var repository = new TaskRepository())
			{
				TaskService taskService = new TaskService(repository);
				tasks = taskService.GetTasksByProjectIdAndTaskStatusId(projectId, taskStatusId);
			}
			return tasks;
		}



		[Theory]
		[InlineData(1,1,1)]
		[InlineData(1, 2, 2)]
		public void GetTasksCountByProjectIdAndStatus_GivenValidProjectIdAndTaskStatusId_ReturnsExpectedCount(int projectId, int taskStatusId, int expectedCount)
		{
			//Arrange
			int count;

			//Act
			count = GetTasksCountByProjectIdAndStatus(projectId, taskStatusId);

			//Assert
			Assert.Equal(expectedCount, count);
		}

		[Fact]
		public void GetTasksCountByProjectIdAndStatus_GivenInvalidProjectId_ReturnsZero()
		{
			//Arrange
			int projectId = 0;
			int taskStatusId = 1;
			int count;
			int expectedCount = 0;

			//Act
			count = GetTasksCountByProjectIdAndStatus(projectId, taskStatusId);

			//Assert
			Assert.Equal(expectedCount, count);
		}

		[Fact]
		public void GetTasksCountByProjectIdAndStatus_GivenInvalidTaskStatusId_ReturnsZero()
		{
			//Arrange
			int projectId = 1;
			int taskStatusId = 0;
			int count;
			int expectedCount = 0;

			//Act
			count = GetTasksCountByProjectIdAndStatus(projectId, taskStatusId);

			//Assert
			Assert.Equal(expectedCount, count);
		}

		private int GetTasksCountByProjectIdAndStatus(int projectId, int taskStatusId)
		{
			int count;
			using (var repository = new TaskRepository())
			{
				TaskService taskService = new TaskService(repository);
				count = taskService.GetTasksCountByProjectIdAndStatus(projectId, taskStatusId);
			}
			return count;
		}


	}
}

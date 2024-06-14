using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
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
			int projectId = 2;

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
		[InlineData(1, 1, 1)]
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

		[Fact]
		public void GetTasksWithExpensesByProjectId_GivenValidProjectId_ReturnsTaskWithExpenses()
		{
			//Arrange
			List<Task> returnedTasks;
			int projectId = 1;

			//Act
			returnedTasks = GetTasksWithExpensesByProjectId(projectId);

			//Assert
			Action[] actions = {
				() => Assert.Single(returnedTasks),
				()=>Assert.True(returnedTasks[0].Expenses>0)
			};

			Assert.Multiple(actions);
		}

		[Fact]
		public void GetTasksWithExpensesByProjectId_GivenInvalidProjectId_ReturnsTaskWithExpenses()
		{
			//Arrange
			List<Task> returnedTasks;
			int projectId = 0;

			//Act
			returnedTasks = GetTasksWithExpensesByProjectId(projectId);

			//Assert
			Assert.Empty(returnedTasks);
		}

		private List<Task> GetTasksWithExpensesByProjectId(int projectId)
		{
			List<Task> tasks;
			using (var repository = new TaskRepository())
			{
				TaskService taskService = new TaskService(repository);
				tasks = taskService.GetTasksWithExpensesByProjectId(projectId);
			}
			return tasks;
		}

		[Fact]

		public void GetTaskExpensesSumByProjectId_GivenValidProjectId_ReturnsExpectedSum()
		{
			//Arrange
			int projectId = 1;
			decimal expectedSum = 10;
			decimal sum;

			//Act
			sum = GetTaskExpensesSumByProjectId(projectId);

			//Assert
			Assert.Equal(expectedSum, sum);
		}

		[Fact]
		public void GetTaskExpensesSumByProjectId_GivenInvalidProjectId_ReturnsZero()
		{
			//Arrange
			int projectId = 0;
			decimal expectedSum = 0;
			decimal sum;

			//Act
			sum = GetTaskExpensesSumByProjectId(projectId);

			//Assert
			Assert.Equal(expectedSum, sum);
		}

		private decimal GetTaskExpensesSumByProjectId(int projectId)
		{
			decimal count;
			using (var repository = new TaskRepository())
			{
				TaskService taskService = new TaskService(repository);
				count = taskService.GetTaskExpensesSumByProjectId(projectId);
			}
			return count;
		}

		[Fact]

		public void Update_GivenTaskWithExistingId_ReturnsTrue()
		{
			//Arrange
			Task taskForUpdating = new Task { Id = 1, Name = "Novo ime", ProjectId = 1, TaskPriorityId = 1, TaskStatusId = 1 };
			bool updateSuccessful;
			//Act
			updateSuccessful = Update(taskForUpdating);

			//Assert
			Assert.True(updateSuccessful);
		}

		[Fact]
		public void Update_GivenTaskWithNonExistingId_ReturnsFalse()
		{
			//Arrange
			Task taskForUpdating = new Task { Id = 0, Name = "Novo ime" };
			bool updateSuccessful;
			//Act
			updateSuccessful = Update(taskForUpdating);

			//Assert
			Assert.False(updateSuccessful);
		}

		private bool Update(Task task)
		{
			bool updateSuccessful;
			using (var repository = new TaskRepository())
			{
				TaskService taskService = new TaskService(repository);
				updateSuccessful = taskService.Update(task);
			}
			return updateSuccessful;
		}

		[Fact]
		public void GetTaskByProjectIdAndName_GivenValidProjectIdAndName_ReturnsTaskWithGivenProjectIdAndName()
		{
			//Arrange
			Task returnedTask;
			int projectId = 1;
			string taskName = "Zadatak 1";

			//Act
			returnedTask = GetTaskByProjectIdAndName(projectId, taskName);

			//Assert
			Action[] actions = {
				()=>Assert.Equal(taskName, returnedTask.Name),
				()=>Assert.Equal(projectId, returnedTask.ProjectId)

			};

			Assert.Multiple(actions);
		}

		[Fact]
		public void GetTaskByProjectIdAndName_GivenInvalidProjectId_ReturnsNull()
		{
			//Arrange
			Task returnedTask;
			int projectId = 0;
			string taskName = "Zadatak";

			//Act
			returnedTask = GetTaskByProjectIdAndName(projectId, taskName);

			//Assert
			Assert.Null(returnedTask);
		}

		[Fact]
		public void GetTaskByProjectIdAndName_GivenInvalidName_ReturnsNull()
		{
			//Arrange
			Task returnedTask;
			int projectId =1;
			string taskName = "";

			//Act
			returnedTask = GetTaskByProjectIdAndName(projectId, taskName);

			//Assert
			Assert.Null(returnedTask);
		}


		private Task GetTaskByProjectIdAndName(int projectId, string name)
		{
			Task task;
			using (var repository = new TaskRepository())
			{
				TaskService taskService = new TaskService(repository);
				task = taskService.GetTaskByProjectIdAndName(projectId, name);
			}
			return task;
		}

		[Fact]

		public void AddTask_GivenValidTask_ReturnsOneAffectedRow()
		{
			//Arrange
			Task taskForAdding = new Task {Name = "Novo ime", ProjectId = 1, TaskPriorityId = 1, TaskStatusId = 1 };
			int numberOfAffectedRows;
			int expectedNumberOfAffectedRows = 1;
			//Act
			numberOfAffectedRows = AddTask(taskForAdding);

			//Assert
			Assert.Equal(expectedNumberOfAffectedRows,numberOfAffectedRows);
		}

		private int AddTask(Task task)
		{
			int affectedRows;
			using (var repository = new TaskRepository())
			{
				TaskService taskService = new TaskService(repository);
				affectedRows = taskService.AddTask(task);
			}
			return affectedRows;
		}

		[Fact]
		public void RemoveTask_GivenValidTask_ReturnsOneAffectedRow()
		{
			//Arrange
			Task taskForRemoving = new Task { Id=2 };
			int numberOfAffectedRows;
			int expectedNumberOfAffectedRows = 1;
			//Act
			numberOfAffectedRows = RemoveTask(taskForRemoving);

			//Assert
			Assert.Equal(expectedNumberOfAffectedRows, numberOfAffectedRows);
		}

		[Fact]
		public void RemoveTask_GivenTaskWithInvalidId_ReturnsOneAffectedRow()
		{
			//Arrange
			Task taskForRemoving = new Task { Id = 0 };
			int numberOfAffectedRows;
			int expectedNumberOfAffectedRows = 0;
			//Act
			numberOfAffectedRows = RemoveTask(taskForRemoving);

			//Assert
			Assert.Equal(expectedNumberOfAffectedRows, numberOfAffectedRows);
		}

		private int RemoveTask(Task task)
		{
			int affectedRows;
			using (var repository = new TaskRepository())
			{
				TaskService taskService = new TaskService(repository);
				affectedRows = taskService.RemoveTask(task);
			}
			return affectedRows;
		}


		[Fact]
		public void GetAllUserTasks_GivenValidIds_ReturnsTaskWithGivenProjectId()
		{
			//Arrange
			List<Task> returnedTasks;
			int projectId = 1;
			int userId = 1;

			//Act
			returnedTasks = GetAllUserTasks(projectId,userId);

			//Assert
			Action[] actions = {
				() => Assert.Single(returnedTasks),
				()=>Assert.Equal(projectId, returnedTasks[0].ProjectId),

			};

			Assert.Multiple(actions);
		}

		[Fact]
		public void GetAllUserTasks_GivenInvalidProjectId_ReturnsEmptyList()
		{
			//Arrange
			List<Task> returnedTasks;
			int projectId = 0;
			int userId = 1;

			//Act
			returnedTasks = GetAllUserTasks(projectId, userId);

			//Assert
			Assert.Empty(returnedTasks);
		}


		[Fact]
		public void GetAllUserTasks_GivenInvalidUserId_ReturnsEmptyList()
		{
			//Arrange
			List<Task> returnedTasks;
			int projectId = 1;
			int userId = 0;

			//Act
			returnedTasks = GetAllUserTasks(projectId, userId);

			//Assert
			Assert.Empty(returnedTasks);
		}


		private List<Task> GetAllUserTasks(int projectId, int userId)
		{
			List<Task> tasks;
			using (var repository = new TaskRepository())
			{
				TaskService taskService = new TaskService(repository);
				tasks = taskService.GetAllUserTasks(projectId, userId);
			}
			return tasks;
		}


		[Fact]
		public void GetTasksByProjectIdAndUserIdAndTaskStatusIds_GivenValidIds_ReturnsTaskWithGivenProjectIdAndGivenTaskStatusId()
		{
			//Arrange
			List<Task> returnedTasks;
			int projectId = 1;
			int userId = 1;
			int taskStatusId=1;

			//Act
			returnedTasks = GetTasksByProjectIdAndUserIdAndTaskStatusId(projectId, userId, taskStatusId);

			//Assert
			Action[] actions = {
				() => Assert.Single(returnedTasks),
				()=>Assert.Equal(projectId, returnedTasks[0].ProjectId),
				()=>Assert.Equal(taskStatusId, returnedTasks[0].TaskStatusId),
			};

			Assert.Multiple(actions);
		}

		[Fact]
		public void GetTasksByProjectIdAndUserIdAndTaskStatusIds_GivenInvalidProjectId_ReturnsEmptyList()
		{
			//Arrange
			List<Task> returnedTasks;
			int projectId = 0;
			int userId = 1;
			int taskStatusId = 1;

			//Act
			returnedTasks = GetTasksByProjectIdAndUserIdAndTaskStatusId(projectId, userId, taskStatusId);

			//Assert
			Assert.Empty(returnedTasks);
		}


		[Fact]
		public void GetTasksByProjectIdAndUserIdAndTaskStatusIds_GivenInvalidUserId_ReturnsEmptyList()
		{
			//Arrange
			List<Task> returnedTasks;
			int projectId = 1;
			int userId = 0;
			int taskStatusId = 1;

			//Act
			returnedTasks = GetTasksByProjectIdAndUserIdAndTaskStatusId(projectId, userId, taskStatusId);

			//Assert
			Assert.Empty(returnedTasks);
		}


		[Fact]
		public void GetTasksByProjectIdAndUserIdAndTaskStatusIds_GivenInvalidTaskStatusId_ReturnsEmptyList()
		{
			//Arrange
			List<Task> returnedTasks;
			int projectId = 1;
			int userId = 1;
			int taskStatusId = 0;

			//Act
			returnedTasks = GetTasksByProjectIdAndUserIdAndTaskStatusId(projectId, userId, taskStatusId);

			//Assert
			Assert.Empty(returnedTasks);
		}


		private List<Task> GetTasksByProjectIdAndUserIdAndTaskStatusId(int projectId, int userId, int taskStatusId)
		{
			List<Task> tasks;
			using (var repository = new TaskRepository())
			{
				TaskService taskService = new TaskService(repository);
				tasks = taskService.GetTasksByProjectIdAndUserIdAndTaskStatusId(projectId, userId, taskStatusId);
			}
			return tasks;
		}

	}
}

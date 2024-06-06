using BusinessLogicLayer.Services;
using DataAccessLayer.EntityRepositoryInterfaces;
using EntitiesLayer;
using FakeItEasy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Xunit;

namespace BusinessLogic.UnitTests.Services
{
	public class TaskService_Tests
	{
		[Fact]
		public void GetTasksByProjectId_GivenIdOfProjectWithTasks_ReturnsProjectTasks()
		{
			// Arrange
			int projectId = 1;
			var task1 = new Task { Id = 1, ProjectId=projectId };
			var task2 = new Task { Id = 2, ProjectId=projectId	 };
			var tasks = new List<Task> { task1, task2 };

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksByProjectId(projectId)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTasksByProjectId(projectId);

			// Assert
			Action[] actions = { 
				() => Assert.Contains(task1, result), 
				() => Assert.Contains(task2, result) 
			};

			Assert.Multiple(actions);
		}

		[Fact]
		public void GetTasksByProjectId_GivenIdOfProjectWithoutTasks_ReturnsEmptyList()
		{
			// Arrange
			var tasks = new List<Task>();
			int projectId = 1;

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksByProjectId(projectId)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTasksByProjectId(projectId);

			// Assert
			Assert.Empty(result);
		}

		[Fact]
		public void GetTasksByProjectId_GivenInvalidId_ReturnsEmptyList()
		{
			// Arrange
			var tasks = new List<Task>();
			int projectId = 99;

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksByProjectId(projectId)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTasksByProjectId(projectId);

			// Assert
			Assert.Empty(result);
		}

		[Fact]
		public void GetTasksByProjectIdAndTaskStatusId_GivenValidIds_ReturnsTaskList()
		{
			// Arrange
			int projectId = 1;
			int statusId = 1;
			var task1 = new Task { Id = 1, TaskStatus = new TaskStatus {Id= statusId }, ProjectId = projectId };
			var task2 = new Task { Id = 2, TaskStatus = new TaskStatus { Id = statusId }, ProjectId = projectId };
			var tasks = new List<Task> { task1, task2 };
			
			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksByProjectIdAndTaskStatusId(projectId, statusId)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTasksByProjectIdAndTaskStatusId(projectId, statusId);

			// Assert
			Action[] actions = {
				() => Assert.Contains(task1, result),
				() => Assert.Contains(task2, result)
			};

			Assert.Multiple(actions);
		}

		[Fact]
		public void GetTasksByProjectIdAndTaskStatusId_GivenIdOfProjectWithoutTasks_ReturnsEmptyList()
		{
			// Arrange
			var tasks = new List<Task>();
			int projectId = 1;
			int statusId = 1;

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksByProjectIdAndTaskStatusId(projectId, statusId)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTasksByProjectIdAndTaskStatusId(projectId, statusId);

			// Assert
			Assert.Empty(result);
		}

		[Fact]
		public void GetTasksByProjectIdAndTaskStatusId_GivenInvalidProjectId_ReturnsEmptyList()
		{
			// Arrange
			var tasks = new List<Task>();
			int projectId = 99;
			int statusId = 1;

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksByProjectIdAndTaskStatusId(projectId,	 statusId)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTasksByProjectIdAndTaskStatusId(projectId, statusId);

			// Assert
			Assert.Empty(result);
		}

		[Fact]
		public void GetTasksByProjectIdAndTaskStatusId_GivenInvalidTaskStatusId_ReturnsEmptyList()
		{
			// Arrange
			var tasks = new List<Task>();
			int projectId = 1;
			int statusId = 99;
			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksByProjectIdAndTaskStatusId(projectId, statusId)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTasksByProjectIdAndTaskStatusId(projectId, statusId);

			// Assert
			Assert.Empty(result);
		}
		[Fact]
		public void GetTasksCountByProjectIdAndStatus_GivenValidIds_ReturnsTaskCount()
		{
			// Arrange
			int projectId = 1;
			int statusId = 1;

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksCountByProjectIdAndStatus(projectId, statusId)).Returns(2);

			var taskService = new TaskService(taskRepository);

			//	Act
			var numberOfTasks = taskService.GetTasksCountByProjectIdAndStatus(projectId, statusId);

			// Assert
			Assert.Equal(2, numberOfTasks);
		}

		[Fact]
		public void GetTasksCountByProjectIdAndStatus_GivenIdOfProjectWithoutTasksWithGivenStatus_ReturnsZero()
		{
			// Arrange
			int projectId = 1;
			int statusId = 1;

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksCountByProjectIdAndStatus(projectId, statusId)).Returns(0);

			var taskService = new TaskService(taskRepository);

			//	Act
			var numberOfTasks = taskService.GetTasksCountByProjectIdAndStatus(projectId, statusId);

			// Assert
			Assert.Equal(0, numberOfTasks);
		}

		[Fact]
		public void GetTasksCountByProjectIdAndStatus_GivenInvalidProjectId_ReturnsZero()
		{
			// Arrange
			int projectId = 99;
			int statusId = 1;

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksCountByProjectIdAndStatus(projectId, statusId)).Returns(0);

			var taskService = new TaskService(taskRepository);

			//	Act
			var numberOfTasks = taskService.GetTasksCountByProjectIdAndStatus(projectId, statusId);

			// Assert
			Assert.Equal(0, numberOfTasks);
		}

		[Fact]
		public void GetTasksCountByProjectIdAndStatus_GivenInvalidStatusId_ReturnsZero()
		{
			// Arrange
			int projectId = 1;
			int statusId = 99;

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksCountByProjectIdAndStatus(projectId,statusId)).Returns(0);

			var taskService = new TaskService(taskRepository);

			//	Act
			var numberOfTasks = taskService.GetTasksCountByProjectIdAndStatus(projectId,statusId);

			// Assert
			Assert.Equal(0, numberOfTasks);
		}

		[Fact]
		public void GetTasksWithExpensesByProjectId_GivenValidProjectId_ReturnsTaskList()
		{
			// Arrange
			int projectId = 1;
			var task1 = new Task { Id = 1, Expenses=200, ProjectId = projectId };
			var task2 = new Task { Id = 2, Expenses = 100, ProjectId = projectId };
			var tasks = new List<Task> { task1, task2 };

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksWithExpensesByProjectId(projectId)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTasksWithExpensesByProjectId(projectId);

			// Assert
			Action[] actions = {
				() => Assert.Contains(task1, result),
				() => Assert.Contains(task2, result)
			};

			Assert.Multiple(actions);
		}

		[Fact]
		public void GetTasksWithExpensesByProjectId_GivenIdOfProjectWithNoSuchTasks_ReturnsEmptyList()
		{
			// Arrange
			var tasks = new List<Task> { };
			int projectId = 1;

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksWithExpensesByProjectId(projectId)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTasksWithExpensesByProjectId(projectId);

			// Assert
			Assert.Empty(result);
		}


		[Fact]
		public void GetTasksWithExpensesByProjectId_GivenInvalidProjectId_ReturnsEmptyList()
		{
			// Arrange
			var tasks = new List<Task> { };
			int projectId = 99;

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksWithExpensesByProjectId(projectId)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTasksWithExpensesByProjectId(projectId);

			// Assert
			Assert.Empty(result);
		}


		[Fact]
		public void GetTaskExpensesSumByProjectId_GivenValidProjectId_ReturnsExpensesSum()
		{
			// Arrange
			int projectId = 1;
			decimal expensesSum = 100;

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTaskExpensesSumByProjectId(projectId)).Returns(expensesSum);

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTaskExpensesSumByProjectId(projectId);

			// Assert
			Assert.Equal(expensesSum, result);
		}

		[Fact]
		public void GetTaskExpensesSumByProjectId_GivenIdOfProjectWithNoTasks_ReturnsZero()
		{
			// Arrange
			int projectId = 1;
			decimal expensesSum = 0;

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTaskExpensesSumByProjectId(projectId)).Returns(expensesSum);

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTaskExpensesSumByProjectId(projectId);

			// Assert
			Assert.Equal(expensesSum, result);
		}

		[Fact]
		public void GetTaskExpensesSumByProjectId_GivenInvalidId_ReturnsZero()
		{
			// Arrange
			int projectId = 99;
			decimal expensesSum = 0;

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTaskExpensesSumByProjectId(projectId)).Returns(expensesSum);

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTaskExpensesSumByProjectId(projectId);

			// Assert
			Assert.Equal(expensesSum, result);
		}

		[Fact]
		public void Update_TaskWasUpdated_ReturnsTrue()
		{
			// Arrange
			var taskForUpdating = new Task { Id = 1, Name = "Novi naziv" };
			var rowsAffected = 1;

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.Update(taskForUpdating)).Returns(rowsAffected);

			var taskService = new TaskService(taskRepository);

			// Act

			var result = taskService.Update(taskForUpdating);

			//Arrange
			Assert.True(result);
		}

		[Fact]
		public void Update_NothingWasUpdated_ReturnsFalse()
		{
			// Arrange
			var taskForUpdating = new Task { Id = 1, Name = "Novi naziv" };
			var rowsAffected = 0;

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.Update(taskForUpdating)).Returns(rowsAffected);

			var taskService = new TaskService(taskRepository);

			// Act

			var result = taskService.Update(taskForUpdating);

			//Arrange
			Assert.False(result);
		}

		[Fact]
		public void GetTaskByProjectIdAndName_GivenValidParameters_ReturnsTaskWithGivenName()
		{
			// Arrange
			string expectedName = "Naziv";
			int projectId = 1;

			var taskRepository = A.Fake<ITaskRepository>();
			var task = new Task { Id = 1,ProjectId = projectId, Name = expectedName };


			A.CallTo(() => taskRepository.GetTaskByProjectIdAndName(projectId,expectedName)).Returns(task);

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTaskByProjectIdAndName(projectId, expectedName);

			// Assert
			Assert.Equal(expectedName, result.Name);
		}

		[Fact]
		public void GetTaskByProjectIdAndName_GivenInvalidTaskName_ReturnsNull()
		{
			// Arrange
			string expectedName = "Nepostojeci naziv";
			int projectId = 1;

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTaskByProjectIdAndName(projectId, expectedName)).Returns(null);

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTaskByProjectIdAndName(projectId, expectedName);

			// Assert
			Assert.Null(result);
		}

		[Fact]
		public void GetTaskByProjectIdAndName_GivenInvalidProjectId_ReturnsNull()
		{
			// Arrange
			string expectedName = "Naziv";
			int projectId = 99;

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTaskByProjectIdAndName(projectId, expectedName)).Returns(null);

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTaskByProjectIdAndName(projectId, expectedName);

			// Assert
			Assert.Null(result);
		}


		[Fact]
		public void AddTask_TaskWasAdded_ReturnsOne()
		{
			// Arrange
			var taskForAdding = new Task { Id = 1 };
			var rowsAffected = 1;

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.Add(taskForAdding)).Returns(rowsAffected);

			var taskService = new TaskService(taskRepository);

			// Act

			var result = taskService.AddTask(taskForAdding);

			//Arrange
			Assert.Equal(1, result);
		}

		[Fact]
		public void AddTask_TaskWasNotAdded_ReturnsZero()
		{
			// Arrange
			var taskForAdding = new Task { Id = 1 };
			var rowsAffected = 0;

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.Add(taskForAdding)).Returns(rowsAffected);

			var taskService = new TaskService(taskRepository);

			// Act

			var result = taskService.AddTask(taskForAdding);

			//Arrange
			Assert.Equal(0, result);
		}

		[Fact]
		public void RemoveTask_TaskWasRemoved_ReturnsOne()
		{
			// Arrange
			var taskForAdding = new Task { Id = 1 };
			var rowsAffected = 1;

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.Remove(taskForAdding)).Returns(rowsAffected);

			var taskService = new TaskService(taskRepository);

			// Act
			var result = taskService.RemoveTask(taskForAdding);

			//Arrange
			Assert.Equal(1, result);
		}

		[Fact]
		public void RemoveTask_TaskWasNotRemoved_ReturnsZero()
		{
			// Arrange
			var taskForAdding = new Task { Id = 1 };
			var rowsAffected = 0;

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.Remove(taskForAdding)).Returns(rowsAffected);

			var taskService = new TaskService(taskRepository);

			// Act
			var result = taskService.RemoveTask(taskForAdding);

			//Arrange
			Assert.Equal(0, result);
		}

		[Fact]
		public void GetAllUserTasks_GivenValidIds_ReturnsTaskList()
		{
			// Arrange
			int projectId = 1;
			int userId = 1;
			var user = new Assignee { TeamMemberUserId = userId, TeamMemberProjectId=projectId };
			var task1 = new Task { Id = 1, ProjectId = projectId, Assignees = {user }};
			var task2 = new Task { Id = 2, ProjectId = projectId, Assignees = { user } };
			var tasks = new List<Task> { task1, task2 };

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetAllUserTasks(projectId, userId)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetAllUserTasks(projectId,userId);

			// Assert
			Action[] actions = {
				() => Assert.Contains(task1, result),
				() => Assert.Contains(task2, result)
			};

			Assert.Multiple(actions);
		}

		[Fact]
		public void GetAllUserTasks_GivenProjectIdWithNoUsersTasks_ReturnsEmptyList()
		{
			// Arrange
			int projectId = 1;
			int userId = 1;
			var tasks = new List<Task>();

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetAllUserTasks(projectId, userId)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetAllUserTasks(projectId, userId);

			// Assert
			Assert.Empty(result);
		}

		[Fact]
		public void GetAllUserTasks_GivenInvalidProjectId_ReturnsEmptyList()
		{
			// Arrange
			int projectId = 99;
			int userId = 1;
			var tasks = new List<Task>();

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetAllUserTasks(projectId, userId)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetAllUserTasks(projectId, userId);

			// Assert
			Assert.Empty(result);
		}

		[Fact]
		public void GetAllUserTasks_GivenInvalidUserId_ReturnsEmptyList()
		{
			// Arrange
			int projectId = 1;
			int userId =99;
			var tasks = new List<Task>();

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetAllUserTasks(projectId, userId)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetAllUserTasks(projectId, userId);

			// Assert
			Assert.Empty(result);
		}

		[Fact]
		public void GetTasksByProjectIdAndUserIdAndTaskStatusIds_GivenValidIds_ReturnsTaskList()
		{
			// Arrange
			int projectId = 1;
			int userId = 1;
			int statusId = 1;
			var user = new Assignee { TeamMemberUserId = userId, TeamMemberProjectId = projectId };
			var task1 = new Task { Id = 1, ProjectId = projectId, Assignees = { user }, TaskStatusId=statusId };
			var task2 = new Task { Id = 2, ProjectId = projectId, Assignees = { user }, TaskStatusId = statusId };
			var tasks = new List<Task> { task1, task2 };
			
			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksByProjectIdAndUserIdAndTaskStatusId(projectId, userId, statusId)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTasksByProjectIdAndUserIdAndTaskStatusId(projectId, userId, statusId);

			// Assert
			Action[] actions = {
				() => Assert.Contains(task1, result),
				() => Assert.Contains(task2, result)
			};

			Assert.Multiple(actions);
		}

		[Fact]
		public void GetTasksByProjectIdAndUserIdAndTaskStatusIds_GivenIdOfProjectWithNoSuchTasks_ReturnsEmptyList()
		{
			// Arrange
			int projectId = 1;
			int userId = 1;
			int statusId = 1;
			var tasks = new List<Task>();

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksByProjectIdAndUserIdAndTaskStatusId(projectId, userId, statusId)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTasksByProjectIdAndUserIdAndTaskStatusId(projectId, userId, statusId);

			// Assert
			Assert.Empty(result);
		}

		[Fact]
		public void GetTasksByProjectIdAndUserIdAndTaskStatusIds_GivenInvalidProjectId_ReturnsEmptyList()
		{
			// Arrange
			int projectId = 99;
			int userId = 1;
			int statusId = 1;
			var tasks = new List<Task>();

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksByProjectIdAndUserIdAndTaskStatusId(projectId, userId, statusId)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTasksByProjectIdAndUserIdAndTaskStatusId(projectId, userId, statusId);

			// Assert
			Assert.Empty(result);
		}

		[Fact]
		public void GetTasksByProjectIdAndUserIdAndTaskStatusIds_GivenInvalidTaskStatusId_ReturnsEmptyList()
		{
			// Arrange
			int projectId = 1;
			int userId = 1;
			int statusId = 99;
			var tasks = new List<Task>();

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksByProjectIdAndUserIdAndTaskStatusId(projectId, userId, statusId)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTasksByProjectIdAndUserIdAndTaskStatusId(projectId, userId, statusId);

			// Assert
			Assert.Empty(result);
		}

		[Fact]
		public void GetTasksByProjectIdAndUserIdAndTaskStatusIds_GivenInvalidUserId_ReturnsEmptyList()
		{
			// Arrange
			int projectId = 1;
			int userId = 99;
			int statusId = 1;
			var tasks = new List<Task>();

			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksByProjectIdAndUserIdAndTaskStatusId(projectId, userId, statusId)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTasksByProjectIdAndUserIdAndTaskStatusId(projectId, userId, statusId);

			// Assert
			Assert.Empty(result);
		}

	}
}

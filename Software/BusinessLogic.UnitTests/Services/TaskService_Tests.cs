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
			var taskRepository = A.Fake<ITaskRepository>();
			var task1 = new Task { Id = 1 };
			var task2 = new Task { Id = 2 };
			var tasks = new List<Task> { task1, task2 };
			A.CallTo(() => taskRepository.GetTasksByProjectId(1)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTasksByProjectId(1);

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
			var taskRepository = A.Fake<ITaskRepository>();
			var tasks = new List<Task>();
			A.CallTo(() => taskRepository.GetTasksByProjectId(1)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTasksByProjectId(1);

			// Assert
			Assert.Empty(result);
		}

		[Fact]
		public void GetTasksByProjectId_GivenInvalidId_ReturnsEmptyList()
		{
			// Arrange
			var taskRepository = A.Fake<ITaskRepository>();
			var tasks = new List<Task>();
			A.CallTo(() => taskRepository.GetTasksByProjectId(99)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTasksByProjectId(99);

			// Assert
			Assert.Empty(result);
		}

		[Fact]
		public void GetTasksByProjectIdAndTaskStatusId_GivenValidIds_ReturnsTaskList()
		{
			// Arrange
			var taskRepository = A.Fake<ITaskRepository>();
			var task1 = new Task { Id = 1, TaskStatus = new TaskStatus {Id=1} };
			var task2 = new Task { Id = 2, TaskStatus = new TaskStatus { Id = 1 } };
			var tasks = new List<Task> { task1, task2 };
			A.CallTo(() => taskRepository.GetTasksByProjectIdAndTaskStatusId(1,1)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTasksByProjectIdAndTaskStatusId(1, 1);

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
			var taskRepository = A.Fake<ITaskRepository>();
			var tasks = new List<Task>();
			A.CallTo(() => taskRepository.GetTasksByProjectIdAndTaskStatusId(1, 1)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTasksByProjectIdAndTaskStatusId(1, 1);

			// Assert
			Assert.Empty(result);
		}

		[Fact]
		public void GetTasksByProjectIdAndTaskStatusId_GivenInvalidProjectId_ReturnsEmptyList()
		{
			// Arrange
			var taskRepository = A.Fake<ITaskRepository>();
			var tasks = new List<Task>();
			A.CallTo(() => taskRepository.GetTasksByProjectIdAndTaskStatusId(99, 1)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTasksByProjectIdAndTaskStatusId(99, 1);

			// Assert
			Assert.Empty(result);
		}

		[Fact]
		public void GetTasksByProjectIdAndTaskStatusId_GivenInvalidTaskStatusId_ReturnsEmptyList()
		{
			// Arrange
			var taskRepository = A.Fake<ITaskRepository>();
			var tasks = new List<Task>();
			A.CallTo(() => taskRepository.GetTasksByProjectIdAndTaskStatusId(1, 99)).Returns(tasks.AsQueryable());

			var taskService = new TaskService(taskRepository);

			//	Act
			var result = taskService.GetTasksByProjectIdAndTaskStatusId(1, 99);

			// Assert
			Assert.Empty(result);
		}
		[Fact]
		public void GetTasksCountByProjectIdAndStatus_GivenValidIds_ReturnsTaskCount()
		{
			// Arrange
			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksCountByProjectIdAndStatus(1,1)).Returns(2);

			var taskService = new TaskService(taskRepository);

			//	Act
			var numberOfTasks = taskService.GetTasksCountByProjectIdAndStatus(1, 1);

			// Assert
			Assert.Equal(2, numberOfTasks);
		}

		[Fact]
		public void GetTasksCountByProjectIdAndStatus_GivenIdOfProjectWithoutTasksWithGivenStatus_ReturnsZero()
		{
			// Arrange
			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksCountByProjectIdAndStatus(1, 1)).Returns(0);

			var taskService = new TaskService(taskRepository);

			//	Act
			var numberOfTasks = taskService.GetTasksCountByProjectIdAndStatus(1, 1);

			// Assert
			Assert.Equal(0, numberOfTasks);
		}

		[Fact]
		public void GetTasksCountByProjectIdAndStatus_GivenInvalidProjectId_ReturnsZero()
		{
			// Arrange
			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksCountByProjectIdAndStatus(99, 1)).Returns(0);

			var taskService = new TaskService(taskRepository);

			//	Act
			var numberOfTasks = taskService.GetTasksCountByProjectIdAndStatus(99, 1);

			// Assert
			Assert.Equal(0, numberOfTasks);
		}

		[Fact]
		public void GetTasksCountByProjectIdAndStatus_GivenInvalidStatusId_ReturnsZero()
		{
			// Arrange
			var taskRepository = A.Fake<ITaskRepository>();
			A.CallTo(() => taskRepository.GetTasksCountByProjectIdAndStatus(1, 99)).Returns(0);

			var taskService = new TaskService(taskRepository);

			//	Act
			var numberOfTasks = taskService.GetTasksCountByProjectIdAndStatus(1, 99);

			// Assert
			Assert.Equal(0, numberOfTasks);
		}

	}
}

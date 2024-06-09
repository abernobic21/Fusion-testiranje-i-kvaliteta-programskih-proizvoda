using BusinessLogicLayer;
using BusinessLogicLayer.Authorization;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Services;
using EntitiesLayer;
using FakeItEasy;
using System;
using Xunit;

namespace BusinessLogic.UnitTests.Authorization
{
	public class TaskAuthorizer_Tests
	{

		[Fact]
		public void CheckIfUserIsAssignee_UserIsAssignee_ReturnsTrue()
		{
			//Arrange
			int userId = 1;
			int taskId = 1;

			var assignee = new Assignee { TaskId = taskId, TeamMemberUserId=userId };
			var assigneeService = A.Fake<IAssigneeService>();
			A.CallTo(() => assigneeService.GetAssignee(taskId,userId)).Returns(assignee);

			var taskAuthorizer = new TaskAuthorizer(assigneeService);

			//Act
			bool result = taskAuthorizer.CheckIfUserIsAssignee(userId, taskId);

			//Assert
			Assert.True(result);
		}

		[Fact]
		public void CheckIfUserIsAssignee_UserIsNotAssignee_ReturnsFalse()
		{
			//Arrange
			int userId = 1;
			int taskId = 1;

			var assigneeService = A.Fake<IAssigneeService>();
			A.CallTo(() => assigneeService.GetAssignee(taskId, userId)).Returns(null);

			var taskAuthorizer = new TaskAuthorizer(assigneeService);

			//Act
			bool result = taskAuthorizer.CheckIfUserIsAssignee(userId, taskId);

			//Assert
			Assert.False(result);
		}

		[Fact]
		public void CheckIfUserIsAssignee_GivenInvalidTaskId_ReturnsFalse()
		{
			//Arrange
			int userId = 1;
			int taskId = 0;
            
            var assigneeService = A.Fake<IAssigneeService>();
			A.CallTo(() => assigneeService.GetAssignee(taskId, userId)).Returns(null);

            var taskAuthorizer = new TaskAuthorizer(assigneeService);

			//Act
			bool result = taskAuthorizer.CheckIfUserIsAssignee(userId, taskId);

			//Assert
			Assert.False(result);
		}

		[Fact]
		public void CheckIfUserIsAssignee_GivenInvalidUserId_ReturnsFalse()
		{
			//Arrange
			int userId = 0;
			int taskId = 1;

			var assigneeService = A.Fake<IAssigneeService>();
			A.CallTo(() => assigneeService.GetAssignee(taskId, userId)).Returns(null);

			var taskAuthorizer = new TaskAuthorizer(assigneeService);

			//Act
			bool result = taskAuthorizer.CheckIfUserIsAssignee(userId, taskId);

			//Assert
			Assert.False(result);
		}

	}
}

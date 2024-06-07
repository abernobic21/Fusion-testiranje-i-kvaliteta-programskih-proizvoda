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
	public class TaskAuthorizer_Tests : IDisposable
	{

		[Fact]
		public void CheckIfUserIsAssignee_LoggedInUserIsAssignee_ReturnsTrue()
		{
			//Arrange
			int userId = 1;
			int taskId = 1;

			LogIn();
			var assignee = new Assignee { TaskId = taskId, TeamMemberUserId=userId };
			var assigneeService = A.Fake<IAssigneeService>();
			A.CallTo(() => assigneeService.GetAssignee(taskId,userId)).Returns(assignee);

			var taskAuthorizer = new TaskAuthorizer(assigneeService);

			//Act
			bool result = taskAuthorizer.CheckIfUserIsAssignee(taskId);

			//Assert
			Assert.True(result);
		}

		[Fact]
		public void CheckIfUserIsAssignee_LoggedInUserIsNotAssignee_ReturnsFalse()
		{
			//Arrange
			int userId = 1;
			int taskId = 1;

			LogIn();
			var assigneeService = A.Fake<IAssigneeService>();
			A.CallTo(() => assigneeService.GetAssignee(taskId, userId)).Returns(null);

			var taskAuthorizer = new TaskAuthorizer(assigneeService);

			//Act
			bool result = taskAuthorizer.CheckIfUserIsAssignee(taskId);

			//Assert
			Assert.False(result);
		}

		[Fact]
		public void CheckIfUserIsAssignee_GivenInvalidTaskId_ReturnsFalse()
		{
			//Arrange
			int userId = 1;
			int taskId = 99;
            
            var assigneeService = A.Fake<IAssigneeService>();
			A.CallTo(() => assigneeService.GetAssignee(taskId, userId)).Returns(null);
            LogIn();

            var taskAuthorizer = new TaskAuthorizer(assigneeService);

			//Act
			bool result = taskAuthorizer.CheckIfUserIsAssignee(taskId);

			//Assert
			Assert.False(result);
		}

		[Fact]
		public void CheckIfUserIsAssignee_UserIsNotLoggedIn_ThrowsException()
		{
			//Arrange
			int taskId = 1;

			var assigneeService = A.Fake<IAssigneeService>();
			var taskAuthorizer = new TaskAuthorizer(assigneeService);

			//Act
			Action act = () => { taskAuthorizer.CheckIfUserIsAssignee(taskId); };

			//Assert
			Assert.Throws<UserNotLoggedInException>(act);
		}

		private void LogIn()
		{
			var loggedInUser = new User { Id = 1 };
			Authenticator.LoggedInUser = loggedInUser;
		}

		public void Dispose()
		{
			Authenticator.LogOut();
		}
	}
}

using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using EntitiesLayer.Views;
using System.Collections.Generic;
using Xunit;

namespace BusinessLogic.IntegrationTests.Services
{
	public class ProgressCommentService_Tests
	{
		public ProgressCommentService_Tests()
		{
			DatabaseHelper.ResetDatabase();
		}

		[Fact]
		public void GetAllCommentsByTaskId_GivneValidTaskId_ReturnsProgressCommentViewList()
		{
			//	Arrange
			List<ProgressCommentView> progressComments;
			int taskId = 1;
			int expectedCount = 1;

			// Act
			progressComments = GetAllCommentsByTaskId(taskId);


			// Assert
			Assert.Equal(expectedCount, progressComments.Count);
		}

		[Fact]
		public void GetAllCommentsByTaskId_GivneInalidTaskId_ReturnsEmptyList()
		{
			//	Arrange
			List<ProgressCommentView> progressComments;
			int taskId = 0;

			// Act
			progressComments = GetAllCommentsByTaskId(taskId);


			// Assert
			Assert.Empty(progressComments);
		}


		private List<ProgressCommentView> GetAllCommentsByTaskId (int taskId)
		{
			List<ProgressCommentView> progressComments;
			using (var repository = new ProgressCommentRepository())
			{
				var progressCommentService = new ProgressCommentService(repository);
				progressComments = progressCommentService.GetAllCommentsByTaskId(taskId);
			}
			return progressComments;
		}

		[Fact]
		public void AddProgressComment_GivenValidProgressComment_ReturnsOneRowAffected()
		{
			//	Arrange
			var progressCommentToBeAdded = new ProgressComment { AssigneeTaskId = 1, AssigneeTeamMemberProjectId=1, AssigneeTeamMemberUserId=1, Comment="Komentar" , Date = System.DateTime.Now};
			int rowsAffected;
			int expectedRowsAffected = 1;

			// Act
			rowsAffected = AddProgressComment(progressCommentToBeAdded);


			// Assert
			Assert.Equal(expectedRowsAffected,rowsAffected);

		}

		private int AddProgressComment(ProgressComment progressComment)
		{
			int rowsAffected;
			using (var repository = new ProgressCommentRepository())
			{
				var progressCommentService = new ProgressCommentService(repository);
				rowsAffected = progressCommentService.AddProgressComment(progressComment);
			}
			return rowsAffected;
		}
	}
}

using BusinessLogicLayer.Services;
using DataAccessLayer.EntityRepositoryInterfaces;
using FakeItEasy;
using System.Collections.Generic;
using Xunit;
using EntitiesLayer;
using System.Linq;
using EntitiesLayer.Views;
using System;


namespace BusinessLogic.UnitTests.Services
{
	public class ProgressCommentService_Tests
	{
		[Fact]
		public void GetAllCommentsByTaskId_GivenValidTaskId_ReturnsProgressCommentList()
		{
			// Arrange
			int taskId = 1;
			var progressComment1 = new ProgressCommentView { Comment="Komentar" };
			var progressComment2 = new ProgressCommentView { Comment = "Komentar2" };

			var progressComments = new List<ProgressCommentView> { progressComment1, progressComment2 };
			var progressCommentRepository = A.Fake<IProgressCommentRepository>();

			A.CallTo(() => progressCommentRepository.GetAllCommentsByTaskId(taskId)).Returns(progressComments.AsQueryable());

			var progressCommentService = new ProgressCommentService(progressCommentRepository);
			
			// Act
			var result = progressCommentService.GetAllCommentsByTaskId(taskId);

			// Assert
			Action[] actions = {
				() => Assert.Contains(progressComment1, result),
				() => Assert.Contains(progressComment2, result)
			};

			Assert.Multiple(actions);
		}

		[Fact]
		public void GetAllCommentsByTaskId_GivenIdOfTaskWithNoComments_ReturnsEmptyList()
		{
			// Arrange
			int taskId = 1;

			var progressComments = new List<ProgressCommentView>();
			var progressCommentRepository = A.Fake<IProgressCommentRepository>();

			A.CallTo(() => progressCommentRepository.GetAllCommentsByTaskId(taskId)).Returns(progressComments.AsQueryable());

			var progressCommentService = new ProgressCommentService(progressCommentRepository);
			
			// Act

			var result = progressCommentService.GetAllCommentsByTaskId(taskId);

			// Assert
			Assert.Empty(result);
		}

		[Fact]
		public void GetAllCommentsByTaskId_GivenInvalidTaskId_ReturnsEmptyList()
		{
			// Arrange
			int taskId = 99;

			var progressComments = new List<ProgressCommentView>();
			var progressCommentRepository = A.Fake<IProgressCommentRepository>();

			A.CallTo(() => progressCommentRepository.GetAllCommentsByTaskId(taskId)).Returns(progressComments.AsQueryable());

			var progressCommentService = new ProgressCommentService(progressCommentRepository);

			// Act
			var result = progressCommentService.GetAllCommentsByTaskId(taskId);

			// Assert
			Assert.Empty(result);
		}

		[Fact]
		public void AddProgressComment_ProgressCommentWasAdded_ReturnsOne()
		{
			// Arrange
			var commentForAdding = new ProgressComment { Id = 1, Comment="Komentar" };
			var rowsAffected = 1;

			var progressCommentRepository = A.Fake<IProgressCommentRepository>();
			A.CallTo(() => progressCommentRepository.Add(commentForAdding)).Returns(rowsAffected);

			var progressCommentService = new ProgressCommentService(progressCommentRepository);

			// Act
			var result = progressCommentService.AddProgressComment(commentForAdding);

			//Arrange
			Assert.Equal(1, result);
		}

		[Fact]
		public void AddProgressComment_ProgressCommentWasNotAdded_ReturnsZero()
		{
			// Arrange
			var commentForAdding = new ProgressComment { Id = 1, Comment = "Komentar" };
			var rowsAffected = 0;

			var progressCommentRepository = A.Fake<IProgressCommentRepository>();
			A.CallTo(() => progressCommentRepository.Add(commentForAdding)).Returns(rowsAffected);

			var progressCommentService = new ProgressCommentService(progressCommentRepository);

			// Act
			var result = progressCommentService.AddProgressComment(commentForAdding);

			//Arrange
			Assert.Equal(0, result);
		}
	}
}

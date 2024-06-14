using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.PDF_generation;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using System;
using Xunit;

namespace BusinessLogic.IntegrationTests.PDF_generation
{
	public class PdfGenerator_Tests
	{

		public PdfGenerator_Tests()
		{
			DatabaseHelper.ResetDatabase();
		}

		[Fact]

		public void GeneratePdf_GivenEmptySavePath_ThrowsPdfGenerationException()
		{
			//Arrange
			using (var repository = new AttendeeRepository())
			{
				var service = new AttendeeService(repository);
				var contentGenerator = new MeetingReportPdfContentGenerator(GetMeeting(), service);
				PdfGenerator pdfGenerator = new PdfGenerator(contentGenerator);
				string savePath = "";

				//Act
				Action act = () => { pdfGenerator.GeneratePdf(savePath); };

				//Assert
				Assert.Throws<PdfGenerationException>(act);
			}
		}

		[Fact]

		public void GeneratePdf_GivenWrongSavePath_ThrowsPdfGenerationException()
		{
			//Arrange
			using (var repository = new AttendeeRepository())
			{
				var service = new AttendeeService(repository);
				var contentGenerator = new MeetingReportPdfContentGenerator(GetMeeting(), service);
				PdfGenerator pdfGenerator = new PdfGenerator(contentGenerator);

				string savePath = "Z:\\wrong\\path";

				//Act
				Action act = () => { pdfGenerator.GeneratePdf(savePath); };

				//Assert
				Assert.Throws<PdfGenerationException>(act);
			}
		}

		[Fact]
		public void GeneratePdf_GivenContentGeneratorThrowsException_ThrowsPdfGenerationException()
		{
			//Arrange
			MeetingReportPdfContentGenerator meetingReportPdfContent = new MeetingReportPdfContentGenerator(null,null);
			PdfGenerator pdfGenerator = new PdfGenerator(meetingReportPdfContent);
			string savePath = "test.pdf";

			//Act
			Action act = () => { pdfGenerator.GeneratePdf(savePath); };

			//Assert
			Assert.Throws<PdfGenerationException>(act);
		}

		[Fact]
		public void GeneratePdf_GivenValidSavePath_DoesNotThrowException()
		{
			//Arrange
			using (var repository = new AttendeeRepository())
			{
				var service = new AttendeeService(repository);
				var contentGenerator = new MeetingReportPdfContentGenerator(GetMeeting(), service);
				PdfGenerator pdfGenerator = new PdfGenerator(contentGenerator);
				string savePath = "test.pdf";

				//Act
				Action act = () => { pdfGenerator.GeneratePdf(savePath); };
				var exception = Record.Exception(act);

				//Assert

				Assert.Null(exception);
			}
		}

		private Meeting GetMeeting()
		{
			Meeting meeting = new Meeting
			{
				Id = 1,
				Description = "Opis",
				HoldingTime = DateTime.Now,
				ProjectId = 1,
				Subject = "Sastanak",
				Record = "Izvjestaj",
				FinishTime = DateTime.Now,
			};

			return meeting;
		}
	}
}

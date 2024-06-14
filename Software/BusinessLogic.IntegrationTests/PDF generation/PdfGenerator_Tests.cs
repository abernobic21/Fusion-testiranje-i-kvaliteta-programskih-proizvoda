using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.PDF_generation;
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
			PdfGenerator pdfGenerator = new PdfGenerator(GetContentGenerator());
			string savePath = "";

			//Act
			Action act = () => { pdfGenerator.GeneratePdf(savePath); };

			//Assert
			Assert.Throws<PdfGenerationException>(act);

		}

		[Fact]

		public void GeneratePdf_GivenWrongSavePath_ThrowsPdfGenerationException()
		{
			//Arrange
			PdfGenerator pdfGenerator = new PdfGenerator(GetContentGenerator());
			string savePath = "Z:\\wrong\\path";

			//Act
			Action act = () => { pdfGenerator.GeneratePdf(savePath); };

			//Assert
			Assert.Throws<PdfGenerationException>(act);

		}

		[Fact]
		public void GeneratePdf_GivenContentGeneratorThrowsException_ThrowsPdfGenerationException()
		{
			//Arrange
			MeetingReportPdfContentGenerator meetingReportPdfContent = new MeetingReportPdfContentGenerator(null);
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
			PdfGenerator pdfGenerator = new PdfGenerator(GetContentGenerator());
			string savePath = "test.pdf";

			//Act
			Action act = () => { pdfGenerator.GeneratePdf(savePath); };
			var exception = Record.Exception(act);

			//Assert

			Assert.Null(exception);

		}

		private MeetingReportPdfContentGenerator GetContentGenerator()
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

			return new MeetingReportPdfContentGenerator(meeting);
		}
	}
}

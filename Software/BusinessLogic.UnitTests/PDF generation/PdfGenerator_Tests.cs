using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.PDF_generation;
using FakeItEasy;
using System;
using Xunit;

namespace BusinessLogic.UnitTests.PDF_generation
{
	public class PdfGenerator_Tests
	{
		[Fact]

		public void GeneratePdf_GivenEmptySavePath_ThrowsPdfGenerationException()
		{
			//Arrange
			var contentGenerator = A.Fake<IPdfContentGenerator>();
			PdfGenerator pdfGenerator = new PdfGenerator(contentGenerator);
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
			var contentGenerator = A.Fake<IPdfContentGenerator>();
			PdfGenerator pdfGenerator = new PdfGenerator(contentGenerator);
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
			var contentGenerator = A.Fake<IPdfContentGenerator>();
			PdfGenerator pdfGenerator = new PdfGenerator(contentGenerator);
			A.CallTo(() => contentGenerator.GenerateContent()).Throws<Exception>();
			string savePath = "test.pdf";

			//Act
			Action act = () => { pdfGenerator.GeneratePdf(savePath); };
			var exception = Record.Exception(act);
			//Assert
			Assert.Throws<PdfGenerationException>(act);
		}

		[Fact]
		public void GeneratePdf_GivenValidSavePath_DoesNotThrowException()
		{
			//Arrange
			var contentGenerator = A.Fake<IPdfContentGenerator>();
			PdfGenerator pdfGenerator = new PdfGenerator(contentGenerator);
			A.CallTo(() => contentGenerator.GenerateContent()).Returns("<body>Test</body>");
			string savePath = "test.pdf";

			//Act
			Action act = () => { pdfGenerator.GeneratePdf(savePath); };
			var exception = Record.Exception(act);

			//Assert

			Assert.Null(exception);

		}


	}
}

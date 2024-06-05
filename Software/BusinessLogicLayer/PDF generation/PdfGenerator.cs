using BusinessLogicLayer.Exceptions;
using iText.Html2pdf;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Font;
using System;

namespace BusinessLogicLayer.PDF_generation
{
	/// <summary>
	/// <Author>Nino Lončar</Author>
	/// </summary>
	public class PdfGenerator
    {
        private IPdfContentGenerator PdfContentGenerator { get; set; }

        public PdfGenerator(IPdfContentGenerator pdfContentGenerator)
        {
            PdfContentGenerator = pdfContentGenerator;
        }


        public void GeneratePdf(string path)
        {
            try
            {
				using (PdfWriter writer = GetPdfWriter(path))
				using (PdfDocument pdf = new PdfDocument(writer))
                    {
                        string htmlContent = PdfContentGenerator.GenerateContent();
					    ConverterProperties converterProperties = GetConverterProperties();

					    Document document = new Document(pdf);
                        HtmlConverter.ConvertToPdf(htmlContent, pdf, converterProperties);
                        document.Close();
                    }
                
            }
            catch (Exception)
			{
                throw new PdfGenerationException("Dogodila se greška tijekom generiranja PDF dokumenta.");
            }
        }

        private PdfWriter GetPdfWriter(string path)
        {
			WriterProperties writerProperties = new WriterProperties();
			writerProperties.SetFullCompressionMode(true);
			return new PdfWriter(path, writerProperties);

		}
        private ConverterProperties GetConverterProperties()
        {
			ConverterProperties converterProperties = new ConverterProperties();
			converterProperties.SetCharset("UTF-8");

			FontProvider fontProvider = new FontProvider();
			fontProvider.AddStandardPdfFonts();
			fontProvider.AddSystemFonts();

			converterProperties.SetFontProvider(fontProvider);

            return converterProperties;
		}
    }
}

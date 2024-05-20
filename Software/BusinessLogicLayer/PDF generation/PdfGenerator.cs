using BusinessLogicLayer.Exceptions;
using iText.Html2pdf;
using iText.IO.Font;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Font;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.PDF_generation
{
    /// <summary>
    /// <Author>Nino Lončar</Author>
    /// </summary>
    public class PdfGenerator
    {
        public IPdfContentGenerator PdfContentGenerator { get; set; }

        public PdfGenerator(IPdfContentGenerator pdfContentGenerator)
        {
            PdfContentGenerator = pdfContentGenerator;
        }


        public void GeneratePdf(string path)
        {
            try
            {
                WriterProperties writerProperties = new WriterProperties();
                writerProperties.SetFullCompressionMode(true);

                using (PdfWriter writer = new PdfWriter(path, writerProperties))
                {


                    using (PdfDocument pdf = new PdfDocument(writer))
                    {
                        PdfFont globalFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

                        string htmlContent = PdfContentGenerator.GenerateContent();

                        Document document = new Document(pdf);

                        ConverterProperties converterProperties = new ConverterProperties();
                        converterProperties.SetCharset("UTF-8");

                        FontProvider fontProvider = new FontProvider();
                        fontProvider.AddStandardPdfFonts();
                        fontProvider.AddSystemFonts();
                        converterProperties.SetFontProvider(fontProvider);

                        HtmlConverter.ConvertToPdf(htmlContent, pdf, converterProperties);

                        document.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new PdfGenerationException("Dogodila se greška. Pokušajte opet ili nas kontaktirajte na fusion.project.management.app@gmail.com");
            }
        }
    }
}

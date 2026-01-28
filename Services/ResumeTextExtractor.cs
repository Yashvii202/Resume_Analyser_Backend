using UglyToad.PdfPig;

namespace ResumeJobProject.Services
{
    public class ResumeTextExtractor : IResumeTextExtractor
    {
        public string ExtractTextFromPdf(Stream pdfStream)
        {
            using var document = PdfDocument.Open(pdfStream);
            var text = "";

            foreach (var page in document.GetPages())
            {
                text += page.Text + " ";
            }

            return text.Trim();
        }
    }
}

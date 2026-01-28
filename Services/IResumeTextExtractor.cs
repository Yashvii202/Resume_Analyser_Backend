namespace ResumeJobProject.Services
{
    public interface IResumeTextExtractor
    {
        string ExtractTextFromPdf(Stream pdfStream);
    }
}

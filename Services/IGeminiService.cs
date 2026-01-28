using ResumeJobProject.Models.Gemini;

namespace ResumeJobProject.Services
{
    public interface IGeminiService
    {
        Task<GeminiAnalysisResult> AnalyzeResumeAsync(
            string resumeText,
            string jobDescription);
    }
}

namespace ResumeJobProject.Models.Gemini
{
    public class GeminiAnalysisResult
    {
        public int Score { get; set; }
        public string Summary { get; set; } = null!;
        public string MissingKeywords { get; set; } = null!;
        public string Strengths { get; set; } = null!;
        public string Weaknesses { get; set; } = null!;
    }
}

namespace ResumeJobProject.DTOs
{
    public class AnalysisRequestDto
    {
        public int ResumeId { get; set; }
        public int JobId { get; set; }
    }

    public class AnalysisResultDto
    {
        public int ResumeId { get; set; }

        public int JobId { get; set; }

        public int Score { get; set; }
        public string Summary { get; set; } = null!;
        public string MissingKeywords { get; set; } = null!;
        public string Strengths { get; set; } = null!;
        public string Weaknesses { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ResumeAnalysis")]
public class ResumeAnalysis
{
    [Key]
    public int AnalysisId { get; set; }

    [Required]
    [ForeignKey("Resume")]
    public int ResumeId { get; set; }

    [Required]
    [ForeignKey("Job")]
    public int JobId { get; set; }

    [Required]
    [Range(0, 100)]
    public int Score { get; set; }

    public string? Summary { get; set; }
    public string? MissingKeywords { get; set; }
    public string? Strengths { get; set; }
    public string? Weaknesses { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public Resume Resume { get; set; } = null!;
    public Job Job { get; set; } = null!;
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("JobApplication")]
public class JobApplication
{
    [Key]
    public int ApplicationId { get; set; }

    [Required]
    [ForeignKey("Job")]
    public int JobId { get; set; }

    [Required]
    [ForeignKey("StudentProfile")]
    public int StudentId { get; set; }

    [Required]
    [ForeignKey("Resume")]
    public int ResumeId { get; set; }

    [ForeignKey("ResumeAnalysis")]
    public int? AnalysisId { get; set; }

    [Required, StringLength(50)]
    public string Status { get; set; } = "Applied";

    [Required]
    public DateTime AppliedAt { get; set; } = DateTime.Now;

    public Job Job { get; set; } = null!;
    public StudentProfile StudentProfile { get; set; } = null!;
    public Resume Resume { get; set; } = null!;
    public ResumeAnalysis? ResumeAnalysis { get; set; }
}

//DTOs
public class JobApplicationReadDto
{
    public int ApplicationId { get; set; }
    public int JobId { get; set; }
    public int StudentId { get; set; }
    public int ResumeId { get; set; }
    public int AnalysisId { get; set; }
    public string Status { get; set; } = null!;
    public DateTime AppliedAt { get; set; }
}

public class JobApplicationCreatDto
{
    [Required]
    public int JobId { get; set; }
    [Required]
    public int StudentId { get; set; }
    [Required]
    public int ResumeId { get; set; }

    [Required]
    public int AnalysisId { get; set; }
}

public class UpdateJobApplicationStatusDto
{
    [Required]
    public string Status { get; set; } = null!;
}


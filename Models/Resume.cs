using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Resume")]
public class Resume
{
    [Key]
    public int ResumeId { get; set; }

    [Required]
    [ForeignKey("StudentProfile")]
    public int StudentId { get; set; }

    [Required, StringLength(100)]
    public string ResumeName { get; set; } = null!;

    public string? ResumeText { get; set; }

    [Required, StringLength(500)]
    public string FilePath { get; set; } = null!;

    [Required]
    public DateTime UploadedAt { get; set; } = DateTime.Now;

    public StudentProfile StudentProfile { get; set; } = null!;
    public ICollection<ResumeAnalysis> Analyses { get; set; } = new List<ResumeAnalysis>();
}


using Microsoft.AspNetCore.Builder;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Job")]
public class Job
{
    [Key]
    public int JobId { get; set; }

    [Required]
    [ForeignKey("HRProfile")]
    public int HRId { get; set; }

    [Required, StringLength(200)]
    public string JobTitle { get; set; } = null!;

    [Required, StringLength(200)]
    public string CompanyName { get; set; } = null!;

    [Required, StringLength(500)]
    public string JobDescription { get; set; } = null!;

    [Required, StringLength(500)]
    public string Responsibilities { get; set; } = null!;

    [Required]
    public int ExperienceRequired { get; set; }

    [Required, StringLength(100)]
    public string SalaryRange { get; set; } = null!;

    [StringLength(100)]
    public string? EducationRequired { get; set; }

    [Required, StringLength(50)]
    public string JobType { get; set; } = null!;

    [Required, StringLength(50)]
    public string WorkMode { get; set; } = null!;

    [Required]
    [Range(0, 100)]
    public int MinimumATSScore { get; set; } = 0;
    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public HRProfile HRProfile { get; set; } = null!;
    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
}

//DTOs
//public class JobReadDto
//{
//    public int JobId { get; set; }
//    public int HRId { get; set; }
//    public string JobTitle { get; set; } = null!;
//    public string CompanyName { get; set; } = null!;
//    public string JobDescription { get; set; } = null!;
//    public string Responsibilities { get; set; } = null!;
//    public int ExperienceRequired { get; set; }
//    public string SalaryRange { get; set; } = null!;
//    public string? EducationRequired { get; set; }
//    public string JobType { get; set; } = null!;
//    public string WorkMode { get; set; } = null!;
//    public int MinimumATSScore { get; set; }
//    public DateTime CreatedAt { get; set; }
//}

//public class JobDto
//{
//    [Required]
//    public int HRId { get; set; }
//    [Required, StringLength(200)]
//    public string JobTitle { get; set; } = null!;
//    [Required, StringLength(200)]
//    public string CompanyName { get; set; } = null!;
//    [Required, StringLength(500)]
//    public string JobDescription { get; set; } = null!;
//    [Required, StringLength(500)]
//    public string Responsibilities { get; set; } = null!;
//    [Required]
//    public int ExperienceRequired { get; set; }
//    [Required, StringLength(100)]
//    public string SalaryRange { get; set; } = null!;
//    [StringLength(100)]
//    public string? EducationRequired { get; set; }
//    [Required, StringLength(50)]
//    public string JobType { get; set; } = null!;
//    [Required, StringLength(50)]
//    public string WorkMode { get; set; } = null!;
//    [Required]
//    [Range(0, 100)]
//    public int MinimumATSScore { get; set; } = 0;
//}

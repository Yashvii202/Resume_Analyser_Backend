using System.ComponentModel.DataAnnotations;

namespace ResumeJobProject.DTOs
{
    public class ApplyJobDto
    {
        [Required]
        public int JobId { get; set; }

        [Required]
        public int ResumeId { get; set; }
    }

    public class MyJobApplicationDto
    {
        public int ApplicationId { get; set; }
        public int JobId { get; set; }
        public string JobTitle { get; set; } = null!;
        public string CompanyName { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateTime AppliedAt { get; set; }
    }

    public class JobApplicantDto
    {
        public int ApplicationId { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = null!;
        public int ResumeId { get; set; }
        public int Score { get; set; }
        public string Status { get; set; } = null!;
    }

    public class UpdateApplicationStatusDto
    {
        [Required]
        public string Status { get; set; }
    }



}

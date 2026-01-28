using System;

namespace ResumeJobProject.DTOs
{
    public class JobPostDto
    {
        public int HRId { get; set; } // Added HRId
        public string JobTitle { get; set; } = null!;
        public string CompanyName { get; set; } = null!;
        public string JobDescription { get; set; } = null!;
        public string Responsibilities { get; set; } = null!;
        public int ExperienceRequired { get; set; }
        public string SalaryRange { get; set; } = null!;
        public string? EducationRequired { get; set; }
        public string JobType { get; set; } = null!;
        public string WorkMode { get; set; } = null!;
        public int MinimumATSScore { get; set; }
    }

    public class JobViewDto
    {
        public int JobId { get; set; }
        public int HRId { get; set; }
        public string JobTitle { get; set; } = null!;
        public string CompanyName { get; set; } = null!;
        public string JobDescription { get; set; } = null!;
        public string Responsibilities { get; set; } = null!;
        public int ExperienceRequired { get; set; }
        public string SalaryRange { get; set; } = null!;
        public string? EducationRequired { get; set; }
        public string JobType { get; set; } = null!;
        public string WorkMode { get; set; } = null!;
        public int MinimumATSScore { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

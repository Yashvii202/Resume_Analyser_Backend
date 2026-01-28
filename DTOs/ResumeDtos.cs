using Microsoft.AspNetCore.Http;

namespace ResumeJobProject.DTOs
{
    public class ResumeUploadDto
    {
        public int StudentId { get; set; }
        public IFormFile File { get; set; }
    }

    public class ResumeReadDto
    {
        public int ResumeId { get; set; }
        public int StudentId { get; set; }
        public string ResumeName { get; set; } = null!;
        public string? ResumeText { get; set; }
        public string FilePath { get; set; } = null!;
        public DateTime UploadedAt { get; set; }
    }
}

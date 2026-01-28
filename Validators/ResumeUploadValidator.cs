using FluentValidation;
using Microsoft.AspNetCore.Http;
using ResumeJobProject.DTOs;

namespace ResumeJobProject.Validators
{
    public class ResumeUploadValidator : AbstractValidator<ResumeUploadDto>
    {
        public ResumeUploadValidator()
        {
            RuleFor(x => x.StudentId)
                .NotEmpty().WithMessage("StudentId is required.");

            RuleFor(x => x.File)
                .NotNull().WithMessage("Resume file is required.")
                .Must(BeValidFileType).WithMessage("Only PDF or DOCX files are allowed.")
                .Must(BeValidFileSize).WithMessage("File size must not exceed 2 MB.");
        }

        private bool BeValidFileType(IFormFile file)
        {
            if (file == null) return false;

            var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };
            var extension = Path.GetExtension(file.FileName).ToLower();

            return allowedExtensions.Contains(extension);
        }

        private bool BeValidFileSize(IFormFile file)
        {
            if (file == null) return false;

            // 2 MB = 2 * 1024 * 1024 bytes
            return file.Length <= 2 * 1024 * 1024;
        }
    }
}

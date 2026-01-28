using FluentValidation;
using ResumeJobProject.DTOs;

namespace ResumeJobProject.Validators
{
    public class JobPostValidator : AbstractValidator<JobPostDto>
    {
        public JobPostValidator()
        {
            RuleFor(x => x.HRId)
                .NotEmpty().WithMessage("HRId is required.");

            RuleFor(x => x.JobTitle)
                .NotEmpty().WithMessage("Job title is required.")
                .MaximumLength(100);

            RuleFor(x => x.CompanyName)
                .NotEmpty().WithMessage("Company name is required.")
                .MaximumLength(100);

            RuleFor(x => x.JobDescription)
                .NotEmpty().WithMessage("Job description is required.")
                .MinimumLength(50)
                .WithMessage("Job description must be at least 50 characters long.");

            RuleFor(x => x.Responsibilities)
                .NotEmpty().WithMessage("Responsibilities are required.")
                .MinimumLength(30)
                .WithMessage("Responsibilities must be at least 30 characters long.");

            RuleFor(x => x.ExperienceRequired)
                .InclusiveBetween(0, 30)
                .WithMessage("Experience must be between 0 and 30 years.");

            RuleFor(x => x.SalaryRange)
                .NotEmpty().WithMessage("Salary range is required.")
                .MaximumLength(50);

            RuleFor(x => x.EducationRequired)
                .MaximumLength(100);

            RuleFor(x => x.JobType)
                .NotEmpty().WithMessage("Job type is required.")
                .Must(type => type == "Full-Time" || type == "Part-Time" || type == "Internship" || type == "Contract")
                .WithMessage("Job type must be Full-Time, Part-Time, Internship, or Contract.");

            RuleFor(x => x.WorkMode)
                .NotEmpty().WithMessage("Work mode is required.")
                .Must(mode => mode == "Onsite" || mode == "Remote" || mode == "Hybrid")
                .WithMessage("Work mode must be Onsite, Remote, or Hybrid.");

            RuleFor(x => x.MinimumATSScore)
                .InclusiveBetween(0, 100)
                .WithMessage("Minimum ATS score must be between 0 and 100.");
        }
    }
}

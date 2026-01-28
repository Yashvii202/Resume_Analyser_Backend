using FluentValidation;
using ResumeJobProject.DTOs;

namespace ResumeJobProject.Validators
{
    public class UpdateJobApplicationStatusValidator
        : AbstractValidator<UpdateJobApplicationStatusDto>
    {
        public UpdateJobApplicationStatusValidator()
        {
            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status is required.")
                .Must(BeValidStatus)
                .WithMessage("Status must be one of: Applied, Shortlisted, Rejected, Selected, Withdrawn.");
        }

        private bool BeValidStatus(string status)
        {
            var allowedStatuses = new[]
            {
                "Applied",
                "Shortlisted",
                "Rejected",
                "Selected",
                "Withdrawn"
            };

            return allowedStatuses.Contains(status);
        }
    }
}

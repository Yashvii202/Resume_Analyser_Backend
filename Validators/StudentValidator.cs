using FluentValidation;
using ResumeJobProject.DTOs;

namespace ResumeJobProject.Validators
{
    public class StudentValidator : AbstractValidator<StudentProfileDto>
    {
        public StudentValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required.");

            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required.")
                .MaximumLength(100);

            RuleFor(x => x.DateOfBirth)
                .NotEmpty().WithMessage("Date of birth is required.")
                .LessThan(DateTime.Now).WithMessage("Date of birth must be in the past.");

            RuleFor(x => x.Gender)
                .NotEmpty().WithMessage("Gender is required.")
                .Must(g => g == "Male" || g == "Female" || g == "Other")
                .WithMessage("Gender must be Male, Female, or Other.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches(@"^[6-9]\d{9}$")
                .WithMessage("Enter a valid 10-digit Indian phone number.");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Address is required.")
                .MaximumLength(500);

            RuleFor(x => x.City)
                .NotEmpty().WithMessage("City is required.")
                .MaximumLength(50);

            RuleFor(x => x.State)
                .NotEmpty().WithMessage("State is required.")
                .MaximumLength(50);

            RuleFor(x => x.Country)
                .NotEmpty().WithMessage("Country is required.")
                .MaximumLength(50);

            RuleFor(x => x.Pincode)
                .NotEmpty().WithMessage("Pincode is required.")
                .Matches(@"^\d{6}$")
                .WithMessage("Pincode must be exactly 6 digits.");

            RuleFor(x => x.HighestQualification)
                .NotEmpty().WithMessage("Highest qualification is required.")
                .MaximumLength(100);

            RuleFor(x => x.Course)
                .NotEmpty().WithMessage("Course is required.")
                .MaximumLength(100);

            RuleFor(x => x.Branch)
                .NotEmpty().WithMessage("Branch is required.")
                .MaximumLength(100);

            RuleFor(x => x.CollegeName)
                .NotEmpty().WithMessage("College name is required.")
                .MaximumLength(100);

            RuleFor(x => x.PassingYear)
                .InclusiveBetween(2000, DateTime.Now.Year + 1)
                .WithMessage("Passing year must be valid.");

            RuleFor(x => x.LinkedInProfile)
                .Must(BeAValidUrl)
                .When(x => !string.IsNullOrEmpty(x.LinkedInProfile))
                .WithMessage("LinkedIn profile must be a valid URL.");
        }

        private bool BeAValidUrl(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out _);
        }
    }
}

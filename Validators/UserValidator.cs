using FluentValidation;

namespace ResumeJobProject.Validators
{
    public class UserValidator : AbstractValidator<CreateUserDto>
    {
        public UserValidator()
        {
            RuleFor(User => User.EmailAddress).
                Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Email Address is required.")
                .EmailAddress().WithMessage("Invalid Email Address format.")
                .MaximumLength(100);

            RuleFor(User => User.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters long.")
                .MaximumLength(255);

            RuleFor(User => User.Role)
                .NotEmpty().WithMessage("Role is required.")
                .Must(role => role == "Student" || role == "HR")
                .WithMessage("Role must be either 'Student' or 'HR'.");

             
        }
    }
}

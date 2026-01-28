namespace ResumeJobProject.DTOs
{
    public class RegisterDto
    {
        public string EmailAddress { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Role { get; set; } = null!; // "Student" or "HR"
    }

    public class LoginDto
    {
        public string EmailAddress { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResumeJobProject.Models;

[Route("api/students")]
[ApiController]
public class StudentsController : ControllerBase
{
    private readonly ResumeJobContext _context;

    public StudentsController(ResumeJobContext context)
    {
        _context = context;
    }

    // Create a profile after registration
    [HttpPost]
    public async Task<IActionResult> CreateStudent(StudentProfileDto dto)
    {
        var user = await _context.User.FindAsync(dto.UserId);
        if (user == null)
            return BadRequest("Invalid User ID");

        var exists = await _context.StudentProfile
            .AnyAsync(s => s.UserId == dto.UserId);

        if (exists)
            return BadRequest("Profile already exists");

        var student = new StudentProfile
        {
            UserId = dto.UserId,
            FullName = dto.FullName,
            DateOfBirth = dto.DateOfBirth,
            Gender = dto.Gender,
            PhoneNumber = dto.PhoneNumber,
            Address = dto.Address,
            City = dto.City,
            State = dto.State,
            Country = dto.Country,
            Pincode = dto.Pincode,
            HighestQualification = dto.HighestQualification,
            Course = dto.Course,
            Branch = dto.Branch,
            CollegeName = dto.CollegeName,
            PassingYear = dto.PassingYear,
            LinkedInProfile = dto.LinkedInProfile
        };

        _context.StudentProfile.Add(student);

        //Mark profile completed
        user.ProfileCompleted = true;

        await _context.SaveChangesAsync();

        return Ok("Student profile created successfully");
    }

    //Get profile details by User ID (for Profile Page).
    [HttpGet("{userId}")]
    public async Task<IActionResult> GetStudentByUserId(int userId)
    {
        var student = await _context.StudentProfile
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (student == null)
            return NotFound();

        return Ok(new StudentProfileReadDto
        {
            StudentId = student.StudentId,
            UserId = student.UserId,
            FullName = student.FullName,
            DateOfBirth = student.DateOfBirth,
            Gender = student.Gender,
            PhoneNumber = student.PhoneNumber,
            Address = student.Address,
            City = student.City,
            State = student.State,
            Country = student.Country,
            Pincode = student.Pincode,
            HighestQualification = student.HighestQualification,
            Course = student.Course,
            Branch = student.Branch,
            CollegeName = student.CollegeName,
            PassingYear = student.PassingYear,
            LinkedInProfile = student.LinkedInProfile
        });
    }


    // Update student details
    [HttpPut("{studentId}")]
    public async Task<IActionResult> UpdateStudent(
        int studentId,
        StudentProfileDto dto)
    {
        var student = await _context.StudentProfile.FindAsync(studentId);
        if (student == null)
            return NotFound();

        student.FullName = dto.FullName;
        student.DateOfBirth = dto.DateOfBirth;
        student.Gender = dto.Gender;
        student.PhoneNumber = dto.PhoneNumber;
        student.Address = dto.Address;
        student.City = dto.City;
        student.State = dto.State;
        student.Country = dto.Country;
        student.Pincode = dto.Pincode;
        student.HighestQualification = dto.HighestQualification;
        student.Course = dto.Course;
        student.Branch = dto.Branch;
        student.CollegeName = dto.CollegeName;
        student.PassingYear = dto.PassingYear;
        student.LinkedInProfile = dto.LinkedInProfile;

        await _context.SaveChangesAsync();
        return Ok("Student profile updated successfully");
    }

    // 5️⃣ DELETE STUDENT PROFILE
    [HttpDelete("{studentId}")]
    public async Task<IActionResult> DeleteStudent(int studentId)
    {
        var student = await _context.StudentProfile.FindAsync(studentId);
        if (student == null)
            return NotFound();

        _context.StudentProfile.Remove(student);
        await _context.SaveChangesAsync();

        return Ok("Student profile deleted successfully");
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResumeJobProject.Models;

[Route("api/hr")]
[ApiController]
public class HrController : ControllerBase
{
    private readonly ResumeJobContext _context;

    public HrController(ResumeJobContext context)
    {
        _context = context;
    }

    //Create an HR profile after registration.
    [HttpPost]
    public async Task<IActionResult> CreateHrProfile(HRProfileDto dto)
    {
        var user = await _context.User.FindAsync(dto.UserId);
        if (user == null)
            return BadRequest("Invalid User ID");

        var exists = await _context.HRProfile
            .AnyAsync(h => h.UserId == dto.UserId);

        if (exists)
            return BadRequest("HR profile already exists");

        var hr = new HRProfile
        {
            UserId = dto.UserId,
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber,
            LinkedInProfile = dto.LinkedInProfile,
            CompanyName = dto.CompanyName,
            City = dto.City,
            State = dto.State,
            Country = dto.Country,
            Pincode = dto.Pincode
        };

        _context.HRProfile.Add(hr);

        //Mark profile completed
        user.ProfileCompleted = true;

        await _context.SaveChangesAsync();

        return Ok("HR profile created successfully");
    }

    //GET HR PROFILE BY USER ID
    [HttpGet("{userId}")]
    public async Task<IActionResult> GetHrByUserId(int userId)
    {
        var hr = await _context.HRProfile
            .FirstOrDefaultAsync(h => h.UserId == userId);

        if (hr == null)
            return NotFound();

        return Ok(new HRProfileReadDto
        {
            HrId = hr.HrId,
            UserId = hr.UserId,
            FullName = hr.FullName,
            PhoneNumber = hr.PhoneNumber,
            LinkedInProfile = hr.LinkedInProfile,
            CompanyName = hr.CompanyName,
            City = hr.City,
            State = hr.State,
            Country = hr.Country,
            Pincode = hr.Pincode
        });
    }

    //UPDATE HR PROFILE
    [HttpPut("{hrId}")]
    public async Task<IActionResult> UpdateHrProfile(
        int hrId,
        HRProfileDto dto)
    {
        var hr = await _context.HRProfile.FindAsync(hrId);
        if (hr == null)
            return NotFound();

        hr.FullName = dto.FullName;
        hr.PhoneNumber = dto.PhoneNumber;
        hr.LinkedInProfile = dto.LinkedInProfile;
        hr.CompanyName = dto.CompanyName;
        hr.City = dto.City;
        hr.State = dto.State;
        hr.Country = dto.Country;
        hr.Pincode = dto.Pincode;

        await _context.SaveChangesAsync();
        return Ok("HR profile updated successfully");
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResumeJobProject.Models;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly ResumeJobContext _context;

    public UserController(ResumeJobContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _context.User
            .Select(u => new UserReadDto
            {
                UserId = u.UserId,
                EmailAddress = u.EmailAddress,
                Role = u.Role,
                Password = u.Password,
                ProfileCompleted = u.ProfileCompleted
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetUserById(int id)
    {
        var user = await _context.User.FindAsync(id);
        if (user == null) return NotFound();

        return Ok(new UserReadDto
        {
            UserId = user.UserId,
            EmailAddress = user.EmailAddress,
            Role = user.Role,
            Password = user.Password,
            ProfileCompleted = user.ProfileCompleted

        });
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser(CreateUserDto dto)
    {
        var user = new User
        {
            EmailAddress = dto.EmailAddress,
            Password = dto.Password,
            Role = dto.Role,
            ProfileCompleted = false
        };

        _context.User.Add(user);
        await _context.SaveChangesAsync();

        return Ok(new UserReadDto
        {
            UserId = user.UserId,
            EmailAddress = user.EmailAddress,
            Role = user.Role,
            Password = user.Password,
            ProfileCompleted = user.ProfileCompleted
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, UpdateUserDto dto)
    {
        var user = await _context.User.FindAsync(id);
        if (user == null) return NotFound();
        
        user.Password = dto.Password;
        await _context.SaveChangesAsync();
        return Ok("User updated successfully");
    }

    [HttpDelete("{id}")]

    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _context.User.FindAsync(id);
        if (user == null) return NotFound();
        _context.User.Remove(user);
        await _context.SaveChangesAsync();
        return Ok("User deleted successfully");
    }
}

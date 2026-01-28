using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Users")]
public class User
{
    [Key]
    public int UserId { get; set; }

    [Required, EmailAddress]
    [StringLength(100)]
    public string EmailAddress { get; set; } = null!;

    [Required]
    [StringLength(255)]
    public string Password { get; set; } = null!;

    [Required]
    [StringLength(50)]
    public string Role { get; set; } = null!; // Student / HR

    [Required]
    public bool ProfileCompleted { get; set; } = false;

    public StudentProfile? StudentProfile { get; set; }
    public HRProfile? HRProfile { get; set; }
}

//DTOs
public class CreateUserDto
{
    [Required]
    public string EmailAddress { get; set; } = null!;
    [Required]
    public string Password { get; set; } = null!;
    [Required]
    public string Role { get; set; } = null!;
}

public class UserReadDto
{
    
    public int UserId { get; set; }
    
    public string EmailAddress { get; set; } = null!;
    
    public string Role { get; set; } = null!;
    public string Password { get; set; } = null!;
    public bool ProfileCompleted { get; set; }

}

public class UpdateUserDto
{
    [Required]
    [StringLength(255)]
    public string Password { get; set; } = null!;
}



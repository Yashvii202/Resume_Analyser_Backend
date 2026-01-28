using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("HRProfile")]
public class HRProfile
{
    [Key]
    public int HrId { get; set; }

    [Required]
    [ForeignKey("User")]
    public int UserId { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; } = null!;

    [Required, StringLength(10)]
    public string PhoneNumber { get; set; } = null!;

    [StringLength(100)]
    public string? LinkedInProfile { get; set; }

    [Required, StringLength(100)]
    public string CompanyName { get; set; } = null!;

    [Required, StringLength(100)]
    public string City { get; set; } = null!;

    [Required, StringLength(100)]
    public string State { get; set; } = null!;

    [Required, StringLength(100)]
    public string Country { get; set; } = null!;

    [Required, StringLength(6)]
    public string Pincode { get; set; } = null!;

    public User User { get; set; } = null!;
    public ICollection<Job> Jobs { get; set; } = new List<Job>();
}

//DTOs
public class HRProfileReadDto
{
    public int HrId { get; set; }
    public int UserId { get; set; }
    public string FullName { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string? LinkedInProfile { get; set; }
    public string CompanyName { get; set; } = null!;
    public string City { get; set; } = null!;
    public string State { get; set; } = null!;
    public string Country { get; set; } = null!;
    public string Pincode { get; set; } = null!;
}

public class HRProfileDto
{
    [Required]
    public int UserId { get; set; }
    [Required, StringLength(100)]
    public string FullName { get; set; } = null!;
    [Required, StringLength(10)]
    public string PhoneNumber { get; set; } = null!;
    [StringLength(100)]
    public string? LinkedInProfile { get; set; }
    [Required, StringLength(100)]
    public string CompanyName { get; set; } = null!;
    [Required, StringLength(100)]
    public string City { get; set; } = null!;
    [Required, StringLength(100)]
    public string State { get; set; } = null!;
    [Required, StringLength(100)]
    public string Country { get; set; } = null!;
    [Required, StringLength(6)]
    public string Pincode { get; set; } = null!;
}

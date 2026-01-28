using Microsoft.AspNetCore.Builder;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("StudentProfile")]
public class StudentProfile
{
    [Key]
    public int StudentId { get; set; }

    [Required]
    [ForeignKey("User")]
    public int UserId { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; } = null!;

    [Required]
    public DateTime DateOfBirth { get; set; }

    [Required, StringLength(50)]
    public string Gender { get; set; } = null!;

    [Required, StringLength(15)]
    public string PhoneNumber { get; set; } = null!;

    [Required, StringLength(500)]
    public string Address { get; set; } = null!;

    [Required, StringLength(100)]
    public string City { get; set; } = null!;

    [Required, StringLength(100)]
    public string State { get; set; } = null!;

    [Required, StringLength(100)]
    public string Country { get; set; } = null!;

    [Required, StringLength(6)]
    public string Pincode { get; set; } = null!;

    [Required, StringLength(100)]
    public string HighestQualification { get; set; } = null!;

    [Required, StringLength(100)]
    public string Course { get; set; } = null!;

    [Required, StringLength(100)]
    public string Branch { get; set; } = null!;

    [Required, StringLength(100)]
    public string CollegeName { get; set; } = null!;

    [Required]
    public int PassingYear { get; set; }

    [StringLength(100)]
    public string? LinkedInProfile { get; set; }

    public User User { get; set; } = null!;

    public ICollection<Resume> Resumes { get; set; } = new List<Resume>();
    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
}

//DTOs
public class StudentProfileDto
{
    [Required]
    public int UserId { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; } = null!;

    [Required]
    public DateTime DateOfBirth { get; set; }

    [Required, StringLength(50)]
    public string Gender { get; set; } = null!;

    [Required, StringLength(15)]
    public string PhoneNumber { get; set; } = null!;

    [Required, StringLength(500)]
    public string Address { get; set; } = null!;

    [Required, StringLength(50)]
    public string City { get; set; } = null!;

    [Required, StringLength(50)]
    public string State { get; set; } = null!;

    [Required, StringLength(50)]
    public string Country { get; set; } = null!;

    [Required, StringLength(6)]
    public string Pincode { get; set; } = null!;

    [Required, StringLength(100)]
    public string HighestQualification { get; set; } = null!;

    [Required, StringLength(100)]
    public string Course { get; set; } = null!;

    [Required, StringLength(100)]
    public string Branch { get; set; } = null!;

    [Required, StringLength(100)]
    public string CollegeName { get; set; } = null!;

    [Required]
    public int PassingYear { get; set; }

    [StringLength(100)]
    public string? LinkedInProfile { get; set; }
}

public class StudentProfileReadDto
{
    [Required]
    public int StudentId { get; set; }
    [Required]
    public int UserId { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; } = null!;

    [Required]
    public DateTime DateOfBirth { get; set; }

    [Required, StringLength(50)]
    public string Gender { get; set; } = null!;

    [Required, StringLength(15)]
    public string PhoneNumber { get; set; } = null!;

    [Required, StringLength(500)]
    public string Address { get; set; } = null!;

    [Required, StringLength(100)]
    public string City { get; set; } = null!;

    [Required, StringLength(100)]
    public string State { get; set; } = null!;

    [Required, StringLength(100)]
    public string Country { get; set; } = null!;

    [Required, StringLength(6)]
    public string Pincode { get; set; } = null!;

    [Required, StringLength(100)]
    public string HighestQualification { get; set; } = null!;

    [Required, StringLength(100)]
    public string Course { get; set; } = null!;

    [Required, StringLength(100)]
    public string Branch { get; set; } = null!;

    [Required, StringLength(100)]
    public string CollegeName { get; set; } = null!;

    [Required]
    public int PassingYear { get; set; }

    [StringLength(100)]
    public string? LinkedInProfile { get; set; }

}

//public class UpdateStudentProfileDto
//{
//    [Required]
//    public int UserId { get; set; }
//    [Required, StringLength(100)]
//    public string FullName { get; set; } = null!;
//    [Required]
//    public DateTime DateOfBirth { get; set; }
//    [Required, StringLength(50)]
//    public string Gender { get; set; } = null!;

//    [Required, StringLength(15)]
//    public string PhoneNumber { get; set; } = null!;

//    [Required, StringLength(500)]
//    public string Address { get; set; } = null!;

//    [Required, StringLength(100)]
//    public string City { get; set; } = null!;

//    [Required, StringLength(100)]
//    public string State { get; set; } = null!;

//    [Required, StringLength(100)]
//    public string Country { get; set; } = null!;

//    [Required, StringLength(6)]
//    public string Pincode { get; set; } = null!;

//    [Required, StringLength(100)]
//    public string HighestQualification { get; set; } = null!;

//    [Required, StringLength(100)]
//    public string Course { get; set; } = null!;

//    [Required, StringLength(100)]
//    public string Branch { get; set; } = null!;

//    [Required, StringLength(100)]
//    public string CollegeName { get; set; } = null!;

//    [Required]
//    public int PassingYear { get; set; }

//    [StringLength(100)]
//    public string? LinkedInProfile { get; set; }

//}
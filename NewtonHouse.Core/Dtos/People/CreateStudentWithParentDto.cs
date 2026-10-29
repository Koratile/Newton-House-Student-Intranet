#nullable disable
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.People;

public class CreateStudentWithParentDto
{
    // --- Student Info ---
    [Required, StringLength(100, MinimumLength = 2)]
    public string Firstname { get; set; }

    [Required, StringLength(100, MinimumLength = 2)]
    public string Lastname { get; set; }

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; }

    [Required, StringLength(100, MinimumLength = 3)]
    public string Username { get; set; }

    [Required, StringLength(100, MinimumLength = 8)]
    public string Password { get; set; }

    [Required]
    public DateOnly DOB { get; set; }

    [Required]
    public DateOnly EnrolmentDate { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a grade.")]
    public int GradeID { get; set; }

    public List<int> SubjectIDs { get; set; } = [];

    // --- Sibling & Parent Info ---
    public string ExistingSiblingId { get; set; } 

    // Required only if ExistingSiblingId is NULL
    public string ParentFirstname { get; set; }
    public string ParentLastname { get; set; }
    public string ParentEmail { get; set; }
    public string ParentUsername { get; set; }
    public string ParentPassword { get; set; }
    public string ParentPhone { get; set; }
    public string ParentAddress { get; set; }
}
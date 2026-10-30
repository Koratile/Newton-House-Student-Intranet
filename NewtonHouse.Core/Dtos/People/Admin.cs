#nullable disable
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.People;

// Used by AdminController to create a student with a User account and subjects
public class CreateStudentDto
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Firstname { get; set; }

    [Required, StringLength(100, MinimumLength = 2)]
    public string Lastname { get; set; }

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; }

    [Required, StringLength(100, MinimumLength = 3)]
    public string Username { get; set; }

    [Required, StringLength(100, MinimumLength = 8)]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Required]
    public DateOnly DOB { get; set; }

    [Required]
    public DateOnly EnrolmentDate { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a grade.")]
    public int GradeID { get; set; }

    // Demographics (new Student columns) — all optional
    [StringLength(13, MinimumLength = 13)]
    [RegularExpression(@"^\d{13}$", ErrorMessage = "SA ID must be exactly 13 digits.")]
    public string IDNumber { get; set; }

    [StringLength(30)]
    public string Gender { get; set; }

    [StringLength(60)]
    public string Ethnicity { get; set; }

    [StringLength(60)]
    public string HomeLanguage { get; set; }

    // Admin specific: allocate subjects immediately upon creation
    public List<int> SubjectIDs { get; set; } = [];
}
public class CreateStudentWithParentDto : CreateStudentDto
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

    [Required]public DateOnly DOB { get; set; }
    [Required]public DateOnly EnrolmentDate { get; set; }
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
public class UpdateStudentDto
{
    [Required]
    public int StudentID { get; set; }

    // UserID removed — client shouldn't set it; API resolves it from StudentID

    [Required, StringLength(100, MinimumLength = 2)]
    public string Firstname { get; set; }

    [Required, StringLength(100, MinimumLength = 2)]
    public string Lastname { get; set; }

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; }

    [Required, DataType(DataType.Date)]
    public DateOnly DOB { get; set; }

    [Required, DataType(DataType.Date)]
    public DateOnly EnrolmentDate { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a grade.")]
    public int GradeID { get; set; }

    // Demographics — match CreateStudentDto
    [StringLength(13, MinimumLength = 13)]
    [RegularExpression(@"^\d{13}$", ErrorMessage = "SA ID must be exactly 13 digits.")]
    public string IDNumber { get; set; }

    [StringLength(30)]
    public string Gender { get; set; }

    [StringLength(60)]
    public string Ethnicity { get; set; }

    [StringLength(60)]
    public string HomeLanguage { get; set; }
}

public class ClassTeacherAssignmentDto
{
    [Required]
    public int StaffID { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a grade.")]
    public int GradeID { get; set; }
}

// Used by AdminController to assign a teacher to a subject/grade
public class TeacherAllocationDto
{
    [Required]
    public int StaffID { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a subject.")]
    public int SubjectID { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a grade.")]
    public int GradeID { get; set; }

    public bool IsHOD { get; set; }
}

// Used by AdminController to assign subjects to an existing student
public class StudentSubjectSelectionDto
{
    [Required]
    public int StudentID { get; set; }

    [MinLength(1, ErrorMessage = "Please select at least one subject.")]
    public List<int> SubjectIDs { get; set; } = [];
}
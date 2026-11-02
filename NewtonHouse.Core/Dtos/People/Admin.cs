#nullable disable
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.People;

// ==========================================
// STUDENT DTOS
// ==========================================

public class CreateStudentDto
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Firstname { get; set; }

    [Required, StringLength(100, MinimumLength = 2)]
    public string Lastname { get; set; }

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; }

    [Required, StringLength(100, MinimumLength = 8)]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Required]
    public DateOnly DOB { get; set; }

    [Required]
    public DateOnly EnrolmentDate { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a class.")]
    public int ClassID { get; set; }

    [StringLength(13, MinimumLength = 13)]
    [RegularExpression(@"^\d{13}$", ErrorMessage = "SA ID must be exactly 13 digits.")]
    public string IDNumber { get; set; }

    [StringLength(30)]
    public string Gender { get; set; }

    [StringLength(60)]
    public string Ethnicity { get; set; }

    [StringLength(60)]
    public string HomeLanguage { get; set; }

    public List<int> SubjectIDs { get; set; } = [];
}

public class CreateStudentWithParentDto
{
    // ==========================================
    // --- Student Info ---
    // ==========================================
    [Required, StringLength(100, MinimumLength = 2)]
    public string Firstname { get; set; }

    [Required, StringLength(100, MinimumLength = 2)]
    public string Lastname { get; set; }

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; }

    [Required, StringLength(100, MinimumLength = 8)]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Required]
    public DateOnly DOB { get; set; }

    [Required]
    public DateOnly EnrolmentDate { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a class.")]
    public int ClassID { get; set; }

    public List<int> SubjectIDs { get; set; } = [];

    [StringLength(13, MinimumLength = 13)]
    [RegularExpression(@"^\d{13}$", ErrorMessage = "SA ID must be exactly 13 digits.")]
    public string IDNumber { get; set; }

    [StringLength(30)]
    public string Gender { get; set; }

    [StringLength(60)]
    public string Ethnicity { get; set; }

    [StringLength(60)]
    public string HomeLanguage { get; set; }

    // ==========================================
    // --- Sibling & Parent Info ---
    // ==========================================

    public string ExistingSiblingId { get; set; }

    public int? ExistingParentID { get; set; }

    [StringLength(100, MinimumLength = 2)]
    public string ParentFirstname { get; set; }

    [StringLength(100, MinimumLength = 2)]
    public string ParentLastname { get; set; }

    [Required(ErrorMessage = "Parent email is required.")]
    [EmailAddress, StringLength(150)]
    public string ParentEmail { get; set; }

    [StringLength(100, MinimumLength = 3)]
    public string ParentUsername { get; set; }

    [StringLength(100, MinimumLength = 8)]
    [DataType(DataType.Password)]
    public string ParentPassword { get; set; }

    [StringLength(20)]
    public string ParentPhone { get; set; }

    [StringLength(13, MinimumLength = 13)]
    [RegularExpression(@"^\d{13}$", ErrorMessage = "Parent SA ID must be exactly 13 digits.")]
    public string ParentIDNumber { get; set; }

    [Required(ErrorMessage = "Relationship is required.")]
    [StringLength(20)]
    public string ParentRelationship { get; set; } = "Guardian";

    // ==========================================
    // --- Parent Address Info ---
    // ==========================================
    [Required(ErrorMessage = "Address Line 1 is required.")]
    [StringLength(200)]
    public string ParentAddressLine1 { get; set; }

    [StringLength(200)]
    public string ParentAddressLine2 { get; set; }

    [Required(ErrorMessage = "Suburb is required.")]
    [StringLength(100)]
    public string ParentAddressSuburb { get; set; }

    [Required(ErrorMessage = "City is required.")]
    [StringLength(100)]
    public string ParentAddressCity { get; set; }

    [Required(ErrorMessage = "Province is required.")]
    [StringLength(50)]
    public string ParentAddressProvince { get; set; }

    [Required(ErrorMessage = "Postal Code is required.")]
    [StringLength(10)]
    public string ParentAddressPostalCode { get; set; }
}

public class UpdateStudentDto
{
    [Required]
    public int StudentID { get; set; }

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

    [Range(1, int.MaxValue, ErrorMessage = "Please select a class.")]
    public int ClassID { get; set; }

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

// ==========================================
// STAFF & ALLOCATION DTOS
// ==========================================

public class ClassTeacherAssignmentDto
{
    [Required]
    public int StaffID { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a class.")]
    public int ClassID { get; set; }
}

public class TeacherAllocationDto
{
    [Required]
    public int StaffID { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a subject.")]
    public int SubjectID { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a grade.")]
    public int GradeID { get; set; }

    public bool IsHOD { get; set; }

    [StringLength(50)]
    public string GroupName { get; set; }
}

public class StudentSubjectSelectionDto
{
    [Required]
    public int StudentID { get; set; }

    [MinLength(1, ErrorMessage = "Please select at least one subject.")]
    public List<int> SubjectIDs { get; set; } = [];

    public Dictionary<int, string> GroupNames { get; set; } = [];
}
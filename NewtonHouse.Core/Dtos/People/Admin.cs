#nullable disable
using NewtonHouse;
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
    [Required] public DateOnly DOB { get; set; }
    [Required] public DateOnly EnrolmentDate { get; set; }
    [Required] public int GradeID { get; set; }
    // Admin specific: allocate subjects immediately upon creation
    public List<int> SubjectIDs { get; set; } = [];
}
public class UpdateStudentDto
{
    [Required] public int StudentID { get; set; }
    [Required] public int UserID { get; set; }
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
    [Required] public int GradeID { get; set; }
}
public class ClassTeacherAssignmentDto
{
    [Required] public int StaffID { get; set; }
    [Required] public int GradeID { get; set; }
}
// Used by AdminController to assign a teacher to a subject/grade
public class TeacherAllocationDto
{
    [Required] public int StaffID { get; set; }
    [Required] public int SubjectID { get; set; }
    [Required] public int GradeID { get; set; }
    public bool IsHOD { get; set; } = false;
}
// Used by AdminController to assign subjects to an existing student
public class StudentSubjectSelectionDto
{
    [Required] public int StudentID { get; set; }
    [Required, MinLength(1)]
    public List<int> SubjectIDs { get; set; } = new();
}
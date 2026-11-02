#nullable disable
namespace NewtonHouse.Core.Dtos.People;

// Maps to Staff entity (+ joined User fields)
public class StaffDto
{
    public int StaffID { get; set; }
    public int UserID { get; set; }
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public string Fullname { get; set; }
    public string Email { get; set; }
    public string UserRole { get; set; }
    public string ContactNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public bool IsActive { get; set; }
}

public class CreateTeacherDto
{
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public string Email { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public string UserRole { get; set; } = "Teacher";
    public string ContactNumber { get; set; }
    public List<TeacherSubjectAssignmentDto> Subjects { get; set; } = new();
}

public class TeacherSubjectAssignmentDto
{
    public int SubjectID { get; set; }
    public int? GradeID { get; set; }
    public string GroupName { get; set; }
    public bool IsHOD { get; set; } = false;
}

public class UpdateStaffDto
{
    public int StaffID { get; set; }
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public string Email { get; set; }
    public string UserRole { get; set; }
    public string ContactNumber { get; set; }
    public bool IsActive { get; set; }
}

public class TeacherContactDto
{
    public int StaffID { get; set; }
    public string Fullname { get; set; }
    public string UserRole { get; set; }
    public string Email { get; set; }
    public string ContactNumber { get; set; }
    public List<string> ClassTeacherOf { get; set; } = new();
    public List<string> SubjectsTaught { get; set; } = new();
}

// Maps to TeacherComment entity (CommentDate is DateTime in DB!)
public class TeacherCommentDto
{
    public int CommentID { get; set; }
    public int StudentID { get; set; }
    public string StudentName { get; set; }
    public int? StaffID { get; set; }         // nullable in DB
    public string StaffName { get; set; }
    public string Comment { get; set; }        // DB column is "Comment", not "CommentText"
    public DateTime CommentDate { get; set; }  // DB column is DateTime
}

public class CreateTeacherCommentDto
{
    public int StudentID { get; set; }
    public int? StaffID { get; set; }
    public string Comment { get; set; }
}

public class UpdateTeacherCommentDto
{
    public int CommentID { get; set; }
    public string Comment { get; set; }
}
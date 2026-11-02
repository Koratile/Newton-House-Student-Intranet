#nullable disable
namespace NewtonHouse.Core.Dtos.People;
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
    public int? GradeID { get; set; }      // optional — which grade they teach this subject to
    public string? GroupName { get; set; } // optional — e.g. "A", "B", "Set 1"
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

    public class TeacherCommentDto
    {
        public int CommentID { get; set; }
        public int StudentID { get; set; }
        public string StudentName { get; set; }
        public int StaffID { get; set; }
        public string StaffName { get; set; }
        public string CommentText { get; set; }
        public DateOnly CommentDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateTeacherCommentDto
    {
        public int StudentID { get; set; }
        public int StaffID { get; set; }
        public string CommentText { get; set; }
        public DateOnly CommentDate { get; set; }
    }

    public class UpdateTeacherCommentDto
    {
        public int CommentID { get; set; }
        public string CommentText { get; set; }
        public DateOnly CommentDate { get; set; }
    }


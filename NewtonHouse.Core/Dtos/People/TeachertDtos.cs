#nullable disable
using NewtonHouse;

namespace NewtonHouse.Core.Dtos.People;

public class TeachertDtos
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
public class TeacherCommentDto
{
    public int CommentID { get; set; }
    public string CommentText { get; set; }
    public DateOnly CommentDate { get; set; }
    public string SubjectName { get; set; }
    public string StaffName { get; set; }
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

public class TeacherSummaryDto
{
    public int StaffID { get; set; }
    public string FullName { get; set; }
    public string Subject { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Office { get; set; }
    public string ConsultationTimes { get; set; }
}
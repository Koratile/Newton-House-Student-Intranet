#nullable disable
using NewtonHouse;

namespace NewtonHouse.Core.Dtos.Staff;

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
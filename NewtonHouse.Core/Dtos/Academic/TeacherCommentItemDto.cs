namespace NewtonHouse.Core.Dtos.Academic;

public class TeacherCommentItemDto
{
    public string TeacherName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public DateTime DatePosted { get; set; }
    public string Comment { get; set; } = string.Empty;
}
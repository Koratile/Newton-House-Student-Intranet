#nullable disable
namespace NewtonHouse.Core.Dtos.Homework;

public class HomeworkDto
{
    public int HomeworkID { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateOnly DueDate { get; set; }
    public int GradeID { get; set; }
    public string GradeName { get; set; }
    public int SubjectID { get; set; }
    public string SubjectName { get; set; }
    public int AssignedByStaffID { get; set; }
    public string AssignedByStaffName { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateHomeworkDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public DateOnly DueDate { get; set; }
    public int GradeID { get; set; }
    public int SubjectID { get; set; }
    public int AssignedByStaffID { get; set; }
}

public class UpdateHomeworkDto
{
    public int HomeworkID { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateOnly DueDate { get; set; }
    public int GradeID { get; set; }
    public int SubjectID { get; set; }
}
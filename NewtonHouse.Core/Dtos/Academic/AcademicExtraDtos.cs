#nullable disable
namespace NewtonHouse.Core.Dtos.Academic;

public class MarkRecordDto
{
    public int ResultID { get; set; }
    public string Subject { get; set; }
    public string AssessmentName { get; set; }
    public string AssessmentType { get; set; }
    public decimal MarkObtained { get; set; }
    public decimal TotalMarks { get; set; }
    public DateTime DateRecorded { get; set; }
}
public class TeacherSummaryDto
{
    public int StaffID { get; set; }
    public string FullName { get; set; }
    public string Subject { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
}
public class SubjectSummaryDto
{
    public int SubjectID { get; set; }
    public string SubjectName { get; set; }
    public string Description { get; set; }
    public string TeacherName { get; set; }
    public double CurrentMark { get; set; }
}
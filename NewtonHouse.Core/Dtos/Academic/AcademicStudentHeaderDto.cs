namespace NewtonHouse.Core.Dtos.Academic;

public class AcademicStudentHeaderDto
{
    public string StudentName { get; set; } = string.Empty;
    public string Grade { get; set; } = string.Empty;
    public string ClassTeacher { get; set; } = string.Empty;
    public double OverallAverage { get; set; }
}
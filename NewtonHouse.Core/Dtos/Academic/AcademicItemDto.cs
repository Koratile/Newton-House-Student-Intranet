namespace NewtonHouse.Core.Dtos.Academic;

public class AssessmentItemDto
{
    public string AssessmentName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int TotalMarks { get; set; }
    public double Weighting { get; set; }
    public DateTime? DueDate { get; set; }
    public bool IsCompleted { get; set; }
}
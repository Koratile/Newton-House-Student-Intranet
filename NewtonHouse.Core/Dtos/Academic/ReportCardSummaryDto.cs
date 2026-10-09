using NewtonHouse.Core.Data;

namespace NewtonHouse.Core.Dtos.Academic;

public class ReportCardSummaryDto
{
    public int Term { get; set; }
    public int Year { get; set; }
    public string Grade { get; set; } = string.Empty;
    public double AverageMark { get; set; }
    public string ClassTeacher { get; set; } = string.Empty;
    public ReportCardStatus Status { get; set; }
    public DateTime DateIssued { get; set; }
}
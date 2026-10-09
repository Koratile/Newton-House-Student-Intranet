using NewtonHouse.Core.Data;

namespace NewtonHouse.Core.Dtos.Academic;

public class LearningSupportUpdateDto
{
    public string Title { get; set; } = string.Empty;
    public WellbeingCategories Category { get; set; }
    public string SupportStaff { get; set; } = string.Empty;
    public DateTime DatePosted { get; set; }
    public string Update { get; set; } = string.Empty;
    public string? NextSteps { get; set; }
}
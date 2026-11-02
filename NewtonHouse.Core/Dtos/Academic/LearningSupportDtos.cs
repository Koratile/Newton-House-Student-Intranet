#nullable disable
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Academic;

public class LearningSupportUpdateDto
{
    public int UpdateID { get; set; }
    public int StudentID { get; set; }
    public string Title { get; set; }
    public byte CategoryID { get; set; }
    public string CategoryName { get; set; }
    public string Update { get; set; }
    public string NextSteps { get; set; }
    public string SupportStaff { get; set; }
    public DateTime DatePosted { get; set; }
}

public class LearningSupportDetailDto
{
    public int StudentID { get; set; }
    public string StudentName { get; set; }
    public List<LearningSupportUpdateDto> Updates { get; set; } = [];
}

public class CreateLearningSupportUpdateDto
{
    [Required] public int StudentID { get; set; }
    [Required, StringLength(150)] public string Title { get; set; }
    public byte CategoryID { get; set; }
    public string CategoryName { get; set; }
    [Required, StringLength(2000)] public string Update { get; set; }
    [StringLength(1000)] public string NextSteps { get; set; }
    [StringLength(20)] public string Visibility { get; set; } = "Staff";
}

public class WellnessCheckinDto
{
    public int CheckinID { get; set; }
    public int StudentID { get; set; }
    public byte CategoryID { get; set; }
    public string CategoryName { get; set; }
    public byte MoodScore { get; set; }
    public string MoodLabel { get; set; }
    public string Notes { get; set; }
    public DateTime RecordedAt { get; set; }
}

public class CreateWellnessCheckinDto
{
    [Required] public byte CategoryID { get; set; }
    [Required, Range(1, 5)] public byte MoodScore { get; set; }
    [StringLength(1000)] public string Notes { get; set; }
}

public class IncidentDto
{
    public int IncidentID { get; set; }
    public int StudentID { get; set; }
    public string StudentName { get; set; }
    public int? StaffID { get; set; }
    public string StaffName { get; set; }
    public string Description { get; set; }
    public byte Severity { get; set; }
    public string Status { get; set; }
    public DateTime OccurredAt { get; set; }
}

public class CreateIncidentDto
{
    [Required] public int StudentID { get; set; }
    [Required, StringLength(2000)] public string Description { get; set; }
    [Required, Range(1, 5)] public byte Severity { get; set; }
    [Required] public DateTime OccurredAt { get; set; }
}

public class UpdateIncidentDto
{
    [Required, StringLength(20)] public string Status { get; set; }
    [Required, StringLength(2000)] public string Description { get; set; }
}

public class WellnessSummaryDto
{
    public int StudentID { get; set; }
    public string StudentName { get; set; }
    public bool WellnessFlag { get; set; }
    public bool? HasMedicalAlert { get; set; }
    public int? OpenIncidents { get; set; }
    public byte? LatestMoodScore { get; set; }
    public DateTime? LastCheckinAt { get; set; }
}
#nullable disable

using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Academic
{
    // ============================================================
    // SUMMARY (list view)
    // ============================================================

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

    // ============================================================
    // DETAIL (single card)
    // ============================================================

    public class LearningSupportDetailDto
    {
        public int StudentID { get; set; }
        public string StudentName { get; set; }
        public List<LearningSupportUpdateDto> Updates { get; set; } = new();
    }

    // ============================================================
    // CREATE — new support note
    // ============================================================

    public class CreateLearningSupportUpdateDto
    {
        [Required]
        public int StudentID { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; }

        [Required]
        public byte CategoryID { get; set; }

        [Required, StringLength(2000)]
        public string Update { get; set; }

        [StringLength(1000)]
        public string NextSteps { get; set; }

        [Required]
        public string Visibility { get; set; } = "Staff";   // Staff, HOD, Counsellor, Private
    }

    // ============================================================
    // WELLNESS CHECK-IN
    // ============================================================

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
        public string RecordedBy { get; set; }
        public bool IsPrivate { get; set; }
    }

    public class CreateWellnessCheckinDto
    {
        [Required]
        public byte CategoryID { get; set; }

        [Required, Range(1, 5)]
        public byte MoodScore { get; set; }

        [StringLength(1000)]
        public string Notes { get; set; }

        public bool IsPrivate { get; set; }
    }

    // ============================================================
    // INCIDENT
    // ============================================================

    public class IncidentDto
    {
        public int IncidentID { get; set; }
        public int StudentID { get; set; }
        public string StudentName { get; set; }
        public byte CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public byte Severity { get; set; }
        public string SeverityLabel { get; set; }
        public string Status { get; set; }
        public DateTime OccurredAt { get; set; }
        public string ReportedBy { get; set; }
        public string Resolution { get; set; }
    }

    public class CreateIncidentDto
    {
        [Required]
        public byte CategoryID { get; set; }

        [Required, StringLength(2000)]
        public string Description { get; set; }

        [Required, Range(1, 5)]
        public byte Severity { get; set; }

        [Required]
        public DateTime OccurredAt { get; set; }
    }

    public class ResolveIncidentDto
    {
        [Required, StringLength(2000)]
        public string Resolution { get; set; }
    }

    // ============================================================
    // WELLNESS SUMMARY (dashboard)
    // ============================================================

    public class WellnessSummaryDto
    {
        public int StudentID { get; set; }
        public string StudentName { get; set; }
        public bool WellnessFlag { get; set; }
        public bool HasMedicalAlert { get; set; }
        public int OpenIncidents { get; set; }
        public byte? LatestMoodScore { get; set; }
        public DateTime? LastCheckinAt { get; set; }
    }
}

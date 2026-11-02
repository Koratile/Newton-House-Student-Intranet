#nullable disable
using NewtonHouse.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.ViewModels;

// Header strip rendered above the Academic Centre tabs.
// Loaded separately via AcademicController.LoadHeaderAsync.
public class AcademicStudentHeader
{
    public string StudentName { get; set; } = string.Empty;
    public string Grade { get; set; } = string.Empty;
    public string ClassTeacher { get; set; } = string.Empty;
    public double OverallAverage { get; set; }
}

// View-model-only: the API returns a flat DTO, but the Learning Support tab
// shows display labels that aren't part of the DTO.
public class LearningSupportUpdate
{
    public int UpdateID { get; set; }
    public int StudentID { get; set; }

    [Display(Name = "Title")]
    public string Title { get; set; }

    [Display(Name = "Category")]
    public byte Category { get; set; }

    [Display(Name = "Update")]
    public string Update { get; set; }

    [Display(Name = "Next Steps")]
    public string NextSteps { get; set; }

    [Display(Name = "Support Staff")]
    public string SupportStaff { get; set; }

    [Display(Name = "EventDate Posted")]
    public DateTime DatePosted { get; set; }
}
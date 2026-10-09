#nullable disable
using NewtonHouse.Core.Data;
using System;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Timetable;

public class CreateTimetableDto
{
    [Required]
    [Display(Name = "Grade")]
    public int GradeID { get; set; }

    [Required]
    [Display(Name = "Subject")]
    public int SubjectID { get; set; }

    [Required]
    [Display(Name = "Teacher")]
    public int StaffID { get; set; }

    [Required]
    [Display(Name = "Day")]
    public DaysOfWeek DayOfWeek { get; set; }

    [Range(1, 15)]
    [Display(Name = "Period")]
    public int Period { get; set; }

    [Required]
    [Display(Name = "Start Time")]
    [DataType(DataType.Time)]
    public TimeOnly StartTime { get; set; }

    [Required]
    [Display(Name = "End Time")]
    [DataType(DataType.Time)]
    public TimeOnly EndTime { get; set; }

    [Display(Name = "Location")]
    public int? LocationID { get; set; }
}
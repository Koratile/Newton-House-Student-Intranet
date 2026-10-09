#nullable disable
using NewtonHouse.Core.Data;
using System;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Dtos.Timetable;

public class TimetableDto
{
    [Display(Name = "Timetable ID")]
    public int TimetableID { get; set; }

    [Display(Name = "Grade ID")]
    public int GradeID { get; set; }

    [Display(Name = "Grade")]
    public string GradeName { get; set; }

    [Display(Name = "Subject ID")]
    public int SubjectID { get; set; }

    [Display(Name = "Subject")]
    public string SubjectName { get; set; }

    [Display(Name = "Staff ID")]
    public int StaffID { get; set; }

    [Display(Name = "Teacher")]
    public string StaffName { get; set; }

    [Display(Name = "Day")]
    public DaysOfWeek DayOfWeek { get; set; }

    [Display(Name = "Period")]
    public int Period { get; set; }

    [Display(Name = "Start Time")]
    [DataType(DataType.Time)]
    public TimeOnly StartTime { get; set; }

    [Display(Name = "End Time")]
    [DataType(DataType.Time)]
    public TimeOnly EndTime { get; set; }

    [Display(Name = "Location ID")]
    public int? LocationID { get; set; }

    [Display(Name = "Location")]
    public string LocationName { get; set; }
}
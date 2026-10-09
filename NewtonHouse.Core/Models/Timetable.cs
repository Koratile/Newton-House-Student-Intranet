
#nullable disable
using NewtonHouse.Core.Data;
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Timetable
{
    public int TimetableID { get; set; }

    public int GradeID { get; set; }

    public int SubjectID { get; set; }

    public int StaffID { get; set; }

    public DaysOfWeek DayOfWeek { get; set; }

    public int Period { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public int? LocationID { get; set; }

    public virtual Grade Grade { get; set; }

    public virtual Location Location { get; set; }

    public virtual Staff Staff { get; set; }

    public virtual Subject Subject { get; set; }
}
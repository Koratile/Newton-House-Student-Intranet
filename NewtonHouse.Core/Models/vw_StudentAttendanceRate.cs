
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class vw_StudentAttendanceRate
{
    public int StudentID { get; set; }

    public string StudentName { get; set; }

    public decimal? AttendanceRate { get; set; }

    public int? TotalDays { get; set; }

    public int? DaysPresent { get; set; }
}
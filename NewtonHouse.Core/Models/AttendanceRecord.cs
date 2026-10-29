
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class AttendanceRecord
{
    public int AttendanceID { get; set; }

    public int StudentID { get; set; }

    public DateOnly AttendanceDate { get; set; }

    public byte StatusID { get; set; }

    public string Remarks { get; set; }

    public int? RecordedByStaffID { get; set; }

    public virtual Staff RecordedByStaff { get; set; }

    public virtual AttendanceStatus Status { get; set; }

    public virtual Student Student { get; set; }
}
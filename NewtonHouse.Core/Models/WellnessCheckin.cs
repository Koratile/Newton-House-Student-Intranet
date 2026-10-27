
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class WellnessCheckin
{
    public int CheckinID { get; set; }

    public int StudentID { get; set; }

    public byte CategoryID { get; set; }

    public byte MoodScore { get; set; }

    public string Notes { get; set; }

    public int? RecordedByStaffID { get; set; }

    public DateTime RecordedAt { get; set; }

    public bool IsPrivate { get; set; }

    public virtual WellnessCategory Category { get; set; }

    public virtual Staff RecordedByStaff { get; set; }

    public virtual Student Student { get; set; }
}
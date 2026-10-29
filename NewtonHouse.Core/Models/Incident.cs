
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Incident
{
    public int IncidentID { get; set; }

    public int StudentID { get; set; }

    public byte CategoryID { get; set; }

    public string Description { get; set; }

    public byte Severity { get; set; }

    public int? ReportedByStaffID { get; set; }

    public DateTime OccurredAt { get; set; }

    public string Status { get; set; }

    public string Resolution { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual WellnessCategory Category { get; set; }

    public virtual Staff ReportedByStaff { get; set; }

    public virtual Student Student { get; set; }
}
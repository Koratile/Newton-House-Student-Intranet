
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Incident
{
    public int IncidentID { get; set; }

    public int StudentID { get; set; }

    public int? StaffID { get; set; }

    public DateTime OccurredAt { get; set; }

    public byte Severity { get; set; }

    public string Status { get; set; }

    public string Description { get; set; }

    public virtual Staff Staff { get; set; }

    public virtual Student Student { get; set; }
}
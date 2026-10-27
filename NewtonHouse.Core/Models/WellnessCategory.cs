
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class WellnessCategory
{
    public byte CategoryID { get; set; }

    public string Code { get; set; }

    public string DisplayName { get; set; }

    public short SortOrder { get; set; }

    public virtual ICollection<Incident> Incidents { get; set; } = new List<Incident>();

    public virtual ICollection<SupportNote> SupportNotes { get; set; } = new List<SupportNote>();

    public virtual ICollection<WellnessCheckin> WellnessCheckins { get; set; } = new List<WellnessCheckin>();
}
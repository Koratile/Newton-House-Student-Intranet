
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class SupportNote
{
    public int NoteID { get; set; }

    public int StudentID { get; set; }

    public int? StaffID { get; set; }

    public string Category { get; set; }

    public string Note { get; set; }

    public string Visibility { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Staff Staff { get; set; }

    public virtual Student Student { get; set; }
}
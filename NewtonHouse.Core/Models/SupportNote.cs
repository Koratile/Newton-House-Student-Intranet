
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class SupportNote
{
    public int SupportNoteID { get; set; }

    public int StudentID { get; set; }

    public int AuthorStaffID { get; set; }

    public byte? CategoryID { get; set; }

    public string NoteText { get; set; }

    public string Visibility { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public virtual Staff AuthorStaff { get; set; }

    public virtual WellnessCategory Category { get; set; }

    public virtual Student Student { get; set; }
}
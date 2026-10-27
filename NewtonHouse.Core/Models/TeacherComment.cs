
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class TeacherComment
{
    public int CommentID { get; set; }

    public int StudentID { get; set; }

    public int StaffID { get; set; }

    public string CommentText { get; set; }

    public DateOnly CommentDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public virtual Staff Staff { get; set; }

    public virtual Student Student { get; set; }
}
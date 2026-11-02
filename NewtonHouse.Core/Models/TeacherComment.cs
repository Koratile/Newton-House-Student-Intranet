
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class TeacherComment
{
    public int CommentID { get; set; }

    public int StudentID { get; set; }

    public int? StaffID { get; set; }

    public string Comment { get; set; }

    public DateTime CommentDate { get; set; }

    public virtual Staff Staff { get; set; }

    public virtual Student Student { get; set; }
}
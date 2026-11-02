
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Class
{
    public int ClassID { get; set; }

    public int GradeID { get; set; }

    public string ClassSymbol { get; set; }

    public int? ClassTeacherStaffID { get; set; }

    public virtual Staff ClassTeacherStaff { get; set; }

    public virtual Grade Grade { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
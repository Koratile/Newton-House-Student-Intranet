
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class SubjectStaff
{
    public int SubjectID { get; set; }

    public int StaffID { get; set; }

    public int GradeID { get; set; }

    public virtual Grade Grade { get; set; }

    public virtual Staff Staff { get; set; }

    public virtual Subject Subject { get; set; }
}
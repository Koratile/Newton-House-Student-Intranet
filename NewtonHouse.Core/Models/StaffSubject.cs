
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class StaffSubject
{
    public int StaffSubjectID { get; set; }

    public int StaffID { get; set; }

    public int SubjectID { get; set; }

    public int? GradeID { get; set; }

    public string GroupName { get; set; }

    public bool IsHOD { get; set; }

    public virtual Grade Grade { get; set; }

    public virtual Staff Staff { get; set; }

    public virtual Subject Subject { get; set; }
}
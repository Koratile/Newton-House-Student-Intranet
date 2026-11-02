
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class StudentSubject
{
    public int StudentID { get; set; }

    public int SubjectID { get; set; }

    public string GroupName { get; set; }

    public DateTime EnrolledOn { get; set; }

    public virtual Student Student { get; set; }

    public virtual Subject Subject { get; set; }
}
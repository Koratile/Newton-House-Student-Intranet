
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class AssessmentType
{
    public byte AssessmentTypeID { get; set; }

    public string Code { get; set; }

    public string DisplayName { get; set; }

    public short SortOrder { get; set; }
<<<<<<< HEAD
=======

>>>>>>> parent of d7abfff (DB Change)
    public virtual ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();
}
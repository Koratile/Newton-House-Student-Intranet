
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class AssessmentResult
{
    public int ResultID { get; set; }

    public int AssessmentID { get; set; }

    public int StudentID { get; set; }

    public decimal? Mark { get; set; }
    public DateTime RecordedAt { get; set; }

    public DateTime RecordedAt { get; set; }

    public virtual Assessment Assessment { get; set; }

    public virtual Student Student { get; set; }
}
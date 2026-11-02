
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class ReportCardSubject
{
    public int ReportCardSubjectID { get; set; }

    public int ReportCardID { get; set; }

    public int SubjectID { get; set; }

    public decimal? Mark { get; set; }

    public decimal? Percentage { get; set; }

    public string Letter { get; set; }

    public string Status { get; set; }

    public string TeacherComment { get; set; }

    public virtual ReportCard ReportCard { get; set; }

    public virtual Subject Subject { get; set; }
}
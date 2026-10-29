
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class vw_ReportCardSummary
{
    public int ReportCardID { get; set; }

    public int StudentID { get; set; }

    public string StudentName { get; set; }

    public string GradeName { get; set; }

    public short AcademicYear { get; set; }

    public string Term { get; set; }

    public byte StatusID { get; set; }

    public string StatusCode { get; set; }

    public string StatusName { get; set; }

    public decimal? OverallAverage { get; set; }

    public int? OverallPosition { get; set; }

    public int? ClassSize { get; set; }

    public DateTime? PublishedAt { get; set; }

    public int? SubjectCount { get; set; }
}
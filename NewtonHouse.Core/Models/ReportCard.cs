
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class ReportCard
{
    public int ReportCardID { get; set; }

    public int StudentID { get; set; }

    public string Term { get; set; }

    public short AcademicYear { get; set; }

    public byte StatusID { get; set; }

    public decimal? OverallAverage { get; set; }

    public int? OverallPosition { get; set; }

    public int? ClassSize { get; set; }

    public string TeacherComment { get; set; }

    public string PrincipalComment { get; set; }

    public DateTime? PublishedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public virtual ICollection<ReportCardSubject> ReportCardSubjects { get; set; } = new List<ReportCardSubject>();

    public virtual ReportCardStatus Status { get; set; }

    public virtual Student Student { get; set; }
}
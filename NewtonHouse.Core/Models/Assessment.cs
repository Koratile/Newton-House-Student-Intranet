
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Assessment
{
    public int AssessmentID { get; set; }

    public string AssessmentName { get; set; }

    public byte AssessmentTypeID { get; set; }

    public byte AssessmentStatusID { get; set; }

    public DateOnly AssessmentDate { get; set; }

    public DateOnly? DueDate { get; set; }

    public decimal TotalMarks { get; set; }

    public int GradeID { get; set; }

    public int SubjectID { get; set; }

    public int? CreatedByStaffID { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public virtual ICollection<AssessmentResult> AssessmentResults { get; set; } = new List<AssessmentResult>();

    public virtual AssessmentStatus AssessmentStatus { get; set; }

    public virtual AssessmentType AssessmentType { get; set; }

    public virtual Staff CreatedByStaff { get; set; }

    public virtual Grade Grade { get; set; }

    public virtual Subject Subject { get; set; }
}
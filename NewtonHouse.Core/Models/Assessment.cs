
#nullable disable
using NewtonHouse.Core.Data;
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Assessment
{
    public int AssessmentID { get; set; }

    public string AssessmentName { get; set; }

    public DateOnly AssessmentDate { get; set; }

    public Assessments AssessmentType { get; set; }

    public int SubjectID { get; set; }

    public int GradeID { get; set; }

    public decimal TotalMarks { get; set; }

    public DateOnly? DueDate { get; set; }

    public AssessmentStatus AssessmentStatus { get; set; }

    public int? CreatedByStaffID { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<AssessmentResult> AssessmentResults { get; set; } = new List<AssessmentResult>();

    public virtual Staff CreatedByStaff { get; set; }

    public virtual Grade Grade { get; set; }

    public virtual Subject Subject { get; set; }
}
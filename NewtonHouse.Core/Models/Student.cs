
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Student
{
    public int StudentID { get; set; }

    public int UserID { get; set; }

    public DateOnly DOB { get; set; }

    public DateOnly EnrolmentDate { get; set; }

    public int GradeID { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<AssessmentResult> AssessmentResults { get; set; } = new List<AssessmentResult>();

    public virtual ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();

    public virtual Grade Grade { get; set; }

    public virtual ICollection<SignedForm> SignedForms { get; set; } = new List<SignedForm>();

    public virtual ICollection<TeacherComment> TeacherComments { get; set; } = new List<TeacherComment>();

    public virtual User User { get; set; }

    public virtual ICollection<Parent> Parents { get; set; } = new List<Parent>();
}
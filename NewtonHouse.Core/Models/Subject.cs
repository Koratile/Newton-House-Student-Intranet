
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Subject
{
    public int SubjectID { get; set; }

    public string Description { get; set; }

    public string SubjectType { get; set; }

    public virtual ICollection<Assessment> Assessments { get; set; } = [];

    public virtual ICollection<Homework> Homeworks { get; set; } = [];

    public virtual ICollection<ReportCardSubject> ReportCardSubjects { get; set; } = [];

    public virtual StaffSubject StaffSubject { get; set; }

    public virtual ICollection<StudentSubject> StudentSubjects { get; set; } = [];

    public virtual ICollection<Timetable> Timetables { get; set; } = [];

    public virtual ICollection<Grade> Grades { get; set; } = [];
}
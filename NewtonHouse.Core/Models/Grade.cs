
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Grade
{
    public int GradeID { get; set; }

    public string GradeLevel { get; set; }

    public string ClassSymbol { get; set; }

    public int? ClassTeacherStaffID { get; set; }

    public virtual ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();

    public virtual Staff ClassTeacherStaff { get; set; }

    public virtual ICollection<Homework> Homeworks { get; set; } = new List<Homework>();

    public virtual ICollection<Media> Media { get; set; } = new List<Media>();

    public virtual ICollection<StaffSubject> StaffSubjects { get; set; } = new List<StaffSubject>();

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();

    public virtual ICollection<Timetable> Timetables { get; set; } = new List<Timetable>();

    public virtual ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}
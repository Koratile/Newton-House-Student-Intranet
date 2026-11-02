
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Grade
{
    public int GradeID { get; set; }

    public string GradeLevel { get; set; }

<<<<<<< HEAD
    public virtual ICollection<Assessment> Assessments { get; set; } = [];

    public virtual ICollection<Class> Classes { get; set; } = [];

=======
    public string ClassSymbol { get; set; }

    public int? ClassTeacherStaffID { get; set; }

    public virtual ICollection<Assessment> Assessments { get; set; } = [];

    public virtual Staff ClassTeacherStaff { get; set; }

>>>>>>> parent of d7abfff (DB Change)
    public virtual ICollection<Homework> Homeworks { get; set; } = [];

    public virtual ICollection<Media> Media { get; set; } = [];

    public virtual ICollection<StaffSubject> StaffSubjects { get; set; } = [];

    public virtual ICollection<Student> Students { get; set; } = [];

    public virtual ICollection<Timetable> Timetables { get; set; } = [];

    public virtual ICollection<Subject> Subjects { get; set; } = [];
}
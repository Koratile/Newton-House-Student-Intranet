
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Grade
{
    public int GradeID { get; set; }

    public string GradeLevel { get; set; }

    public virtual ICollection<Assessment> Assessments { get; set; } = [];

    public virtual ICollection<Class> Classes { get; set; } = [];

    public virtual ICollection<Homework> Homeworks { get; set; } = [];

    public virtual ICollection<Media> Media { get; set; } = [];

    public virtual ICollection<Notice> Notices { get; set; } = [];

    public virtual ICollection<StaffSubject> StaffSubjects { get; set; } = [];

    public virtual ICollection<Timetable> Timetables { get; set; } = [];

    public virtual ICollection<Subject> Subjects { get; set; } = [];
}
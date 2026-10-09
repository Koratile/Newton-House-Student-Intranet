
#nullable disable
using NewtonHouse.Core.Data;
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Subject
{
    public int SubjectID { get; set; }

    public Subjects SubjectType { get; set; }

    public string Description { get; set; }

    public virtual ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();

    public virtual ICollection<Homework> Homeworks { get; set; } = new List<Homework>();

    public virtual ICollection<SubjectStaff> SubjectStaffs { get; set; } = new List<SubjectStaff>();

    public virtual ICollection<Timetable> Timetables { get; set; } = new List<Timetable>();

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
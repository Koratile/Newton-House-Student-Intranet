
#nullable disable
using NewtonHouse.Core.Data;
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Staff
{
    public int StaffID { get; set; }

    public int UserID { get; set; }

    public string ContactNumber { get; set; }

    public StaffMembers JobRole { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();

    public virtual ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual ICollection<Homework> Homeworks { get; set; } = new List<Homework>();

    public virtual ICollection<Media> Media { get; set; } = new List<Media>();

    public virtual ICollection<Notice> Notices { get; set; } = new List<Notice>();

    public virtual ICollection<SubjectStaff> SubjectStaffs { get; set; } = new List<SubjectStaff>();

    public virtual ICollection<TeacherComment> TeacherComments { get; set; } = new List<TeacherComment>();

    public virtual ICollection<Timetable> Timetables { get; set; } = new List<Timetable>();

    public virtual User User { get; set; }
}
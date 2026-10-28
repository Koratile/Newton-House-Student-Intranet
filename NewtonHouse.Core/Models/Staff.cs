
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Staff
{
    public int StaffID { get; set; }

    public int UserID { get; set; }

    public string JobRole { get; set; }

    public string ContactNumber { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public bool IsActive { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual ICollection<Assessment> Assessments { get; set; } = [];

    public virtual ICollection<AttendanceRecord> AttendanceRecords { get; set; } = [];

    public virtual ICollection<Grade> Grades { get; set; } = [];

    public virtual ICollection<Homework> Homeworks { get; set; } = [];

    public virtual ICollection<Incident> Incidents { get; set; } = [];

    public virtual ICollection<Media> Media { get; set; } = [];

    public virtual ICollection<Notice> Notices { get; set; } = [];

    public virtual ICollection<Payment> Payments { get; set; } = [];

    public virtual ICollection<StaffSubject> StaffSubjects { get; set; } = [];

    public virtual ICollection<SupportNote> SupportNotes { get; set; } = [];

    public virtual ICollection<TeacherComment> TeacherComments { get; set; } = [];

    public virtual ICollection<Timetable> Timetables { get; set; } = [];

    public virtual AppUser User { get; set; }

    public virtual ICollection<WellnessCheckin> WellnessCheckins { get; set; } = [];
}
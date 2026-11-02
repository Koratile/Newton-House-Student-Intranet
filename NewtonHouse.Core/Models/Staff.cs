
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Staff
{
    public int StaffID { get; set; }

    public int UserID { get; set; }

    public string ContactNumber { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public bool IsActive { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();

    public virtual ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();

<<<<<<< HEAD
    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual ICollection<Homework> Homeworks { get; set; } = new List<Homework>();

    public virtual ICollection<Incident> Incidents { get; set; } = new List<Incident>();

    public virtual ICollection<Media> Media { get; set; } = new List<Media>();

    public virtual ICollection<Notice> Notices { get; set; } = new List<Notice>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual ICollection<StaffSubject> StaffSubjects { get; set; } = new List<StaffSubject>();

    public virtual ICollection<SupportNote> SupportNotes { get; set; } = new List<SupportNote>();

    public virtual ICollection<TeacherComment> TeacherComments { get; set; } = new List<TeacherComment>();

=======
    public virtual ICollection<CalendarEvent> CalendarEvents { get; set; } = new List<CalendarEvent>();

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual ICollection<Homework> Homeworks { get; set; } = new List<Homework>();

    public virtual ICollection<Incident> Incidents { get; set; } = new List<Incident>();

    public virtual ICollection<Media> Media { get; set; } = new List<Media>();

    public virtual ICollection<Notice> Notices { get; set; } = new List<Notice>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual ICollection<StaffSubject> StaffSubjects { get; set; } = new List<StaffSubject>();

    public virtual ICollection<SupportNote> SupportNotes { get; set; } = new List<SupportNote>();

    public virtual ICollection<TeacherComment> TeacherComments { get; set; } = new List<TeacherComment>();

>>>>>>> parent of d7abfff (DB Change)
    public virtual ICollection<Timetable> Timetables { get; set; } = new List<Timetable>();

    public virtual AppUser User { get; set; }

    public virtual ICollection<WellnessCheckin> WellnessCheckins { get; set; } = new List<WellnessCheckin>();
}
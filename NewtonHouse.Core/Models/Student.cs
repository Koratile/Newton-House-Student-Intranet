
#nullable disable
using System;
using System.Collections.Generic;

namespace NewtonHouse.Core.Models;

public partial class Student
{
    public int StudentID { get; set; }
    //===========HUMAN READABLE STUDENT NUMBER======ReadOnly=====//
    // FORMAT: 'ST' + DOB(yyMMdd) + StudentID (safty 4-digit padding)
    // EXAMPLE: ST0401010001 ======== Extreme: ST9912319999
    // Grows to 13 chars past StudentID 9999 — no error, only a length change.
    public string StudentNumber => $"ST{DOB:yyMMdd}{StudentID:D4}";
    public int UserID { get; set; }

    public int GradeID { get; set; }

    public DateOnly DOB { get; set; }

    public DateOnly EnrolmentDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public bool IsActive { get; set; }

    public DateTime? DeletedAt { get; set; }

    public string MedicalAlert { get; set; }

    public string EmergencyName { get; set; }

    public string EmergencyPhone { get; set; }

    public bool WellnessFlag { get; set; }

    public string IDNumber { get; set; }

    public string Gender { get; set; }

    public string Ethnicity { get; set; }

    public string HomeLanguage { get; set; }

    public virtual ICollection<AssessmentResult> AssessmentResults { get; set; } = new List<AssessmentResult>();

    public virtual ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();

    public virtual Grade Grade { get; set; }

    public virtual ICollection<Incident> Incidents { get; set; } = new List<Incident>();

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    public virtual ICollection<ReportCard> ReportCards { get; set; } = new List<ReportCard>();

    public virtual ICollection<StudentAddress> Addresses { get; set; } = [];

    public virtual ICollection<StudentConsent> StudentConsents { get; set; } = new List<StudentConsent>();

    public virtual ICollection<StudentSubject> StudentSubjects { get; set; } = new List<StudentSubject>();

    public virtual ICollection<SupportNote> SupportNotes { get; set; } = new List<SupportNote>();

    public virtual ICollection<TeacherComment> TeacherComments { get; set; } = new List<TeacherComment>();

    public virtual AppUser User { get; set; }

    public virtual ICollection<WellnessCheckin> WellnessCheckins { get; set; } = new List<WellnessCheckin>();

    public virtual ICollection<Parent> Parents { get; set; } = new List<Parent>();
}
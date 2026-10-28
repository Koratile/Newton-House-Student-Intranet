#nullable disable
namespace NewtonHouse.Core.Models;

public partial class Student
{
    public int StudentID { get; set; }
    //===========HUMAN READABLE STUDENT NUMBER======ReadOnly=====//
    // FORMAT: 'ST' + DOB(yyMMdd) + StudentID (safty 4-digit padding)
    // EXAMPLE: ST0401010001 ======== Extreme: ST9912319999
    // Grows to 13 chars past StudentID 9999 — no error, only a length change.
    public string StudentNum => $"ST{DOB:yyMMdd}{StudentID:D4}";
    public int UserID { get; set; }
    public string IDNumber { get; set; }
    public int GradeID { get; set; }
    public DateOnly DOB { get; set; }
    public string Gender { get; set; }
    public string Ethnicity { get; set; }
    public string HomeLanguage { get; set; }
    public DateOnly EnrolmentDate { get; set; }
    public DateTime CreatedAt { get; set; } 
    public DateTime? ModifiedAt { get; set; }
    public bool IsActive { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string MedicalAlert { get; set; }
    public string EmergencyName { get; set; }
    public string EmergencyPhone { get; set; }
    public bool WellnessFlag { get; set; }
    public virtual ICollection<AssessmentResult> AssessmentResults { get; set; } = [];
    public virtual ICollection<AttendanceRecord> AttendanceRecords { get; set; } = [];
    public virtual Grade Grade { get; set; }
    public virtual ICollection<Incident> Incidents { get; set; } = [];
    public virtual ICollection<Invoice> Invoices { get; set; } = [];
    public virtual ICollection<ReportCard> ReportCards { get; set; } = [];
    public virtual ICollection<StudentConsent> StudentConsents { get; set; } = [];
    public virtual ICollection<StudentSubject> StudentSubjects { get; set; } = [];
    public virtual ICollection<SupportNote> SupportNotes { get; set; } = [];
    public virtual ICollection<TeacherComment> TeacherComments { get; set; } = [];
    public virtual AppUser User { get; set; }
    public virtual ICollection<WellnessCheckin> WellnessCheckins { get; set; } = [];
    public virtual ICollection<Parent> Parents { get; set; } = [];
    public virtual ICollection<StudentAddress> Addresses { get; set; } = [];
}
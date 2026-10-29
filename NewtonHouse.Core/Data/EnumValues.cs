#nullable disable
namespace NewtonHouse.Core.Data;

// ---------- String-based enums (stored as nvarchar in DB) ----------
#nullable disable

// Byte codes for dbo.PaymentStatus lookup
public static class PaymentStatusCodes
{
    public const byte Pending = 1;
    public const byte Paid = 2;
    public const byte Partial = 3;
    public const byte Overdue = 4;
    public const byte Cancelled = 5;
    public const byte Refunded = 6;
}

// String codes for reference / UI
public static class PaymentStatuses
{
    public const string Pending = "Pending";
    public const string Paid = "Paid";
    public const string Partial = "Partial";
    public const string Overdue = "Overdue";
    public const string Cancelled = "Cancelled";
    public const string Refunded = "Refunded";

    public static readonly string[] All =
        { Pending, Paid, Partial, Overdue, Cancelled, Refunded };
}

// Byte codes for dbo.PaymentMethod lookup
public static class PaymentMethodCodes
{
    public const byte EFT = 1;
    public const byte Card = 2;
    public const byte Cash = 3;
    public const byte DebitOrder = 4;
    public const byte SnapScan = 5;
    public const byte Other = 6;
}

// Byte codes for dbo.FeeType lookup
public static class FeeTypeCodes
{
    public const byte Tuition = 1;
    public const byte Registration = 2;
    public const byte Uniform = 3;
    public const byte Textbook = 4;
    public const byte Trip = 5;
    public const byte Sports = 6;
    public const byte Aftercare = 7;
    public const byte Other = 8;
}
public static class UserRoles
{
        public const string Admin = "Admin";
        public const string Teacher = "Teacher";
        public const string HeadOfDepartment = "HeadOfDepartment";
        public const string Student = "Student";
        public const string Parent = "Parent";
        // Add these if you kept them in the database constraint:
        public const string Principal = "Principal";
        public const string VicePrincipal = "VicePrincipal";
        public const string Support = "Support";
    public static readonly string[] All = { Admin, Teacher, HeadOfDepartment, Student, Parent, Principal, VicePrincipal, Support };
}

public static class StaffMembers
{
    public const string Teacher = "Teacher";
    public const string HeadOfDepartment = "HeadOfDepartment";
    public const string Principal = "Principal";
    public const string VicePrincipal = "VicePrincipal";
    public const string Administrator = "Administrator";
    public const string Support = "Support";

    public static readonly string[] All =
        { Teacher, HeadOfDepartment, Principal, VicePrincipal, Administrator, Support };
}

public static class SubjectTypes
{
    public const string Core = "Core";
    public const string Elective = "Elective";
    public const string Optional = "Optional";
    public const string NSC = "NSC";

    public static readonly string[] All = { Core, Elective, Optional, NSC };
}

public static class ParentRelationships
{
    public const string Mother = "Mother";
    public const string Father = "Father";
    public const string Guardian = "Guardian";
    public const string Other = "Other";

    public static readonly string[] All = { Mother, Father, Guardian, Other };
}

public static class NoticeTypes
{
    public const string General = "General";
    public const string Academic = "Academic";
    public const string Event = "Event";
    public const string Urgent = "Urgent";
    public const string Holiday = "Holiday";

    public static readonly string[] All = { General, Academic, Event, Urgent, Holiday };
}

public static class MediaTypes
{
    public const string Image = "Image";
    public const string Video = "Video";
    public const string Document = "Document";
    public const string Audio = "Audio";

    public static readonly string[] All = { Image, Video, Document, Audio };
}

// ---------- Byte codes for lookup tables (kept as constants, not enums) ----------

public static class AttendanceStatusCodes
{
    public const byte Present = 1;
    public const byte Absent = 2;
    public const byte Late = 3;
    public const byte Excused = 4;
}

public static class AssessmentTypeCodes
{
    public const byte Test = 1;
    public const byte Assignment = 2;
    public const byte Exam = 3;
    public const byte Project = 4;
    public const byte Practical = 5;
}

public static class AssessmentStatusCodes
{
    public const byte Draft = 1;
    public const byte Published = 2;
    public const byte Closed = 3;
    public const byte Marking = 4;
}
// ============================================================
// REPORT CARD
// ============================================================

// Lifecycle status of a report card
public static class ReportCardStatuses
{
    public const string Draft = "Draft";          // created, not yet reviewed
    public const string PendingReview = "PendingReview";  // submitted for HOD approval
    public const string Approved = "Approved";       // HOD approved, ready to publish
    public const string Published = "Published";      // visible to parents/students
    public const string Archived = "Archived";       // past term, read-only
    public const string Withdrawn = "Withdrawn";      // removed (student left, error, etc.)

    public static readonly string[] All =
        { Draft, PendingReview, Approved, Published, Archived, Withdrawn };
}

// Status of an individual subject line within a report card
public static class ReportCardSubjectStatuses
{
    public const string Pending = "Pending";    // marks not yet entered
    public const string Complete = "Complete";   // marks entered, ready
    public const string Exempt = "Exempt";     // student exempt from this subject
    public const string Incomplete = "Incomplete"; // assessment missing — cannot compute final

    public static readonly string[] All = { Pending, Complete, Exempt, Incomplete };
}

// Term period
public static class TermPeriods
{
    public const string Term1 = "Term 1";
    public const string Term2 = "Term 2";
    public const string Term3 = "Term 3";
    public const string Term4 = "Term 4";

    public static readonly string[] All = { Term1, Term2, Term3, Term4 };
}

// Codes for ReportCardStatus (byte-based lookup table — optional)
public static class ReportCardStatusCodes
{
    public const byte Draft = 1;
    public const byte PendingReview = 2;
    public const byte Approved = 3;
    public const byte Published = 4;
    public const byte Archived = 5;
    public const byte Withdrawn = 6;
}
// ---------- Real C# enums (stored as tinyint) ----------

public enum DayOfWeek
{
    Monday = 1,
    Tuesday = 2,
    Wednesday = 3,
    Thursday = 4,
    Friday = 5,
    Saturday = 6,
    Sunday = 7
}

public enum Period
{
    P1 = 1, P2 = 2, P3 = 3, P4 = 4,
    P5 = 5, P6 = 6, P7 = 7, P8 = 8,
    P9 = 9, P10 = 10, P11 = 11, P12 = 12
}

public enum PaymentMethodValues
{
    EFT = 1,
    Card = 2,
    Cash = 3,
    DebitOrder = 4,
    SnapScan = 5,
    Other = 6
}

public enum PaymentStatusValues
{
    Pending = 0,
    ProofUploaded = 1,
    Verified = 2,
    Rejected = 3,
    Paid = 4,        // gateway success
    Failed = 5       // gateway failure
}

public enum NotificationType
{
    PaymentConfirmed = 1,
    ProofVerified = 2,
    ProofRejected = 3,
    NewNotice = 4,
    AttendanceAbsent = 5,
    AttendanceLate = 6,
    AttendanceEarlyLeave = 7
}

// ============================================================
// WELLNESS
// ============================================================

// Byte codes matching dbo.WellnessCategory seed rows
public static class WellnessCategoryCodes
{
    public const byte Wellbeing = 1;
    public const byte Academic = 2;
    public const byte Social = 3;
    public const byte Bullying = 4;
    public const byte Medical = 5;
    public const byte Attendance = 6;
    public const byte Behaviour = 7;
}

// Human-readable names for each wellness category
public static class WellnessCategories
{
    public const string Wellbeing = "Wellbeing";
    public const string Academic = "Academic";
    public const string Social = "Social";
    public const string Bullying = "Bullying";
    public const string Medical = "Medical";
    public const string Attendance = "Attendance";
    public const string Behaviour = "Behaviour";

    public static readonly string[] All =
        { Wellbeing, Academic, Social, Bullying, Medical, Attendance, Behaviour };
}

// Visibility of a SupportNote — controls who can read it
public static class SupportNoteVisibilities
{
    public const string Staff = "Staff";       // any staff member
    public const string HOD = "HOD";         // HOD + Counsellor + Admin
    public const string Counsellor = "Counsellor";  // Counsellor + Admin
    public const string Private = "Private";     // author only

    public static readonly string[] All = { Staff, HOD, Counsellor, Private };
}

// Incident lifecycle status
public static class IncidentStatuses
{
    public const string Open = "Open";
    public const string Investigating = "Investigating";
    public const string Resolved = "Resolved";

    public static readonly string[] All = { Open, Investigating, Resolved };
}

// Severity scale — 1–5, with named labels for UI
public static class IncidentSeverities
{
    public const byte Minor = 1;
    public const byte Low = 2;
    public const byte Moderate = 3;
    public const byte High = 4;
    public const byte Severe = 5;

    public static string Label(byte severity) => severity switch
    {
        1 => "Minor",
        2 => "Low",
        3 => "Moderate",
        4 => "High",
        5 => "Severe",
        _ => "Unknown"
    };
}

// Mood score — 1–5, with named labels for UI
public static class MoodScores
{
    public const byte Struggling = 1;
    public const byte Low = 2;
    public const byte Neutral = 3;
    public const byte Good = 4;
    public const byte Thriving = 5;

    public static string Label(byte score) => score switch
    {
        1 => "Struggling",
        2 => "Low",
        3 => "Neutral",
        4 => "Good",
        5 => "Thriving",
        _ => "Unknown"
    };
}
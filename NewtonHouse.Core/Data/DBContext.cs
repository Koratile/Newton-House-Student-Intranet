#nullable disable
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Core.Data;

public partial class DBContext(DbContextOptions<DBContext> options) : DbContext(options)
{
    public virtual DbSet<AppUser> AppUsers { get; set; }
    public virtual DbSet<Assessment> Assessments { get; set; }
    public virtual DbSet<AssessmentResult> AssessmentResults { get; set; }
    public virtual DbSet<AssessmentStatus> AssessmentStatuses { get; set; }
    public virtual DbSet<AssessmentType> AssessmentTypes { get; set; }
    public virtual DbSet<AttendanceRecord> AttendanceRecords { get; set; }
    public virtual DbSet<AttendanceStatus> AttendanceStatuses { get; set; }
<<<<<<< HEAD
    public virtual DbSet<Class> Classes { get; set; }
    public virtual DbSet<ConsentType> ConsentTypes { get; set; }
=======

    public virtual DbSet<AuditLog> AuditLogs { get; set; }
    public virtual DbSet<CalendarEvent> CalendarEvents { get; set; }

    public virtual DbSet<ConsentType> ConsentTypes { get; set; }

>>>>>>> parent of d7abfff (DB Change)
    public virtual DbSet<FeeType> FeeTypes { get; set; }
    public virtual DbSet<Grade> Grades { get; set; }
    public virtual DbSet<Homework> Homeworks { get; set; }
    public virtual DbSet<Incident> Incidents { get; set; }
    public virtual DbSet<Invoice> Invoices { get; set; }
    public virtual DbSet<Location> Locations { get; set; }
    public virtual DbSet<Media> Media { get; set; }
    public virtual DbSet<Notice> Notices { get; set; }
    public virtual DbSet<Parent> Parents { get; set; }
    public virtual DbSet<ParentAddress> ParentAddresses { get; set; }
    public virtual DbSet<Payment> Payments { get; set; }
    public virtual DbSet<PaymentMethod> PaymentMethods { get; set; }
    public virtual DbSet<PaymentStatus> PaymentStatuses { get; set; }
    public virtual DbSet<ProofOfPayment> ProofOfPayments { get; set; }
    public virtual DbSet<ReportCard> ReportCards { get; set; }
    public virtual DbSet<ReportCardStatus> ReportCardStatuses { get; set; }
    public virtual DbSet<ReportCardSubject> ReportCardSubjects { get; set; }
    public virtual DbSet<Staff> Staff { get; set; }
    public virtual DbSet<StaffSubject> StaffSubjects { get; set; }
    public virtual DbSet<Student> Students { get; set; }
    public virtual DbSet<StudentAddress> StudentAddresses { get; set; }
    public virtual DbSet<StudentConsent> StudentConsents { get; set; }
    public virtual DbSet<StudentSubject> StudentSubjects { get; set; }
    public virtual DbSet<Subject> Subjects { get; set; }
    public virtual DbSet<SupportNote> SupportNotes { get; set; }
    public virtual DbSet<TeacherComment> TeacherComments { get; set; }
    public virtual DbSet<Timetable> Timetables { get; set; }
    public virtual DbSet<WellnessCategory> WellnessCategories { get; set; }
    public virtual DbSet<WellnessCheckin> WellnessCheckins { get; set; }

    public virtual DbSet<vw_InvoiceSummary> vw_InvoiceSummaries { get; set; }
    public virtual DbSet<vw_ReportCardSummary> vw_ReportCardSummaries { get; set; }
    public virtual DbSet<vw_StudentAttendanceRate> vw_StudentAttendanceRates { get; set; }
    public virtual DbSet<vw_StudentBalance> vw_StudentBalances { get; set; }
    public virtual DbSet<vw_StudentConsentCurrent> vw_StudentConsentCurrents { get; set; }
    public virtual DbSet<vw_StudentPendingConsent> vw_StudentPendingConsents { get; set; }
    public virtual DbSet<vw_StudentWellnessSummary> vw_StudentWellnessSummaries { get; set; }
    public virtual DbSet<CalendarEvent> CalendarEvents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.UserID).HasName("PK__AppUser__1788CCAC4289C1C1");
            entity.ToTable("AppUser");
            entity.HasIndex(e => e.UserRole, "IX_AppUser_Role");
=======
            entity.HasKey(e => e.UserID);

            entity.ToTable("AppUser");

            entity.HasIndex(e => e.FullName, "IX_AppUser_FullName");

            entity.HasIndex(e => new { e.UserRole, e.IsActive }, "IX_AppUser_Role_Active");

>>>>>>> parent of d7abfff (DB Change)
            entity.HasIndex(e => e.Email, "UQ_AppUser_Email").IsUnique();
            entity.HasIndex(e => e.Username, "UQ_AppUser_Username").IsUnique();

<<<<<<< HEAD
            entity.Property(e => e.DateCreated).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Firstname).IsRequired().HasMaxLength(150);
=======
            entity.Property(e => e.DateCreated).HasDefaultValueSql("(sysutcdatetime())", "DF_AppUser_DateCreated");
            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(150);
            entity.Property(e => e.Firstname)
                .IsRequired()
                .HasMaxLength(150);
>>>>>>> parent of d7abfff (DB Change)
            entity.Property(e => e.FullName)
                .IsRequired()
                .HasMaxLength(301)
                .HasComputedColumnSql("(([Firstname]+N' ')+[Lastname])", true);
<<<<<<< HEAD
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Lastname).IsRequired().HasMaxLength(150);
            entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(255);
            entity.Property(e => e.UserRole).IsRequired().HasMaxLength(30);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
=======
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_AppUser_IsActive");
            entity.Property(e => e.Lastname)
                .IsRequired()
                .HasMaxLength(150);
            entity.Property(e => e.PasswordHash)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.UserRole)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.Username)
                .IsRequired()
                .HasMaxLength(100);
>>>>>>> parent of d7abfff (DB Change)
        });

        modelBuilder.Entity<Assessment>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.AssessmentID).HasName("PK__Assessme__3D2BF83E82810CF1");
            entity.ToTable("Assessment");
            entity.HasIndex(e => new { e.GradeID, e.SubjectID }, "IX_Assessment_GradeSubject");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Title).IsRequired().HasMaxLength(150);
            entity.Property(e => e.TotalMark).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Weight).HasColumnType("decimal(5, 2)");
=======
            entity.ToTable("Assessment");

            entity.HasIndex(e => e.CreatedByStaffID, "IX_Assessment_CreatedByStaff");

            entity.HasIndex(e => e.AssessmentDate, "IX_Assessment_Date").IsDescending();

            entity.HasIndex(e => e.GradeID, "IX_Assessment_GradeID");

            entity.HasIndex(e => new { e.GradeID, e.SubjectID, e.AssessmentStatusID }, "IX_Assessment_GradeSubject_Status");

            entity.HasIndex(e => e.AssessmentStatusID, "IX_Assessment_StatusID");

            entity.HasIndex(e => e.SubjectID, "IX_Assessment_SubjectID");

            entity.HasIndex(e => e.AssessmentTypeID, "IX_Assessment_TypeID");

            entity.Property(e => e.AssessmentName)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.AssessmentStatusID).HasDefaultValue((byte)1, "DF_Assessment_Status");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Assessment_CreatedAt");
            entity.Property(e => e.TotalMarks)
                .HasDefaultValue(100m, "DF_Assessment_TotalMarks")
                .HasColumnType("decimal(5, 2)");
>>>>>>> parent of d7abfff (DB Change)

            entity.HasOne(d => d.AssessmentStatus).WithMany(p => p.Assessments)
                .HasForeignKey(d => d.AssessmentStatusID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Assessment_Status");
            entity.HasOne(d => d.AssessmentType).WithMany(p => p.Assessments)
                .HasForeignKey(d => d.AssessmentTypeID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Assessment_Type");
            entity.HasOne(d => d.CreatedByStaff).WithMany(p => p.Assessments)
                .HasForeignKey(d => d.CreatedByStaffID)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Assessment_Staff");
            entity.HasOne(d => d.Grade).WithMany(p => p.Assessments)
                .HasForeignKey(d => d.GradeID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Assessment_Grade");
            entity.HasOne(d => d.Subject).WithMany(p => p.Assessments)
                .HasForeignKey(d => d.SubjectID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Assessment_Subject");
        });

        modelBuilder.Entity<AssessmentResult>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.AssessmentResultID).HasName("PK__Assessme__B8018D34896E9763");
            entity.ToTable("AssessmentResult");
            entity.HasIndex(e => new { e.AssessmentID, e.StudentID }, "UQ_AssessmentResult").IsUnique();
=======
            entity.HasKey(e => e.ResultID);

            entity.ToTable("AssessmentResult");

            entity.HasIndex(e => e.StudentID, "IX_AssessmentResult_Student");

            entity.HasIndex(e => new { e.AssessmentID, e.StudentID }, "UQ_Result_AssessmentStudent").IsUnique();

>>>>>>> parent of d7abfff (DB Change)
            entity.Property(e => e.Mark).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.RecordedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Result_RecordedAt");

            entity.HasOne(d => d.Assessment).WithMany(p => p.AssessmentResults)
                .HasForeignKey(d => d.AssessmentID)
<<<<<<< HEAD
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AssessmentResult_Assessment");
=======
                .HasConstraintName("FK_Result_Assessment");

>>>>>>> parent of d7abfff (DB Change)
            entity.HasOne(d => d.Student).WithMany(p => p.AssessmentResults)
                .HasForeignKey(d => d.StudentID)
                .HasConstraintName("FK_Result_Student");
        });

        modelBuilder.Entity<AssessmentStatus>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.StatusID).HasName("PK__Assessme__C8EE20430160255C");
            entity.ToTable("AssessmentStatus");
            entity.Property(e => e.Code).IsRequired().HasMaxLength(30);
            entity.Property(e => e.DisplayName).IsRequired().HasMaxLength(50);
=======
            entity.ToTable("AssessmentStatus");

            entity.HasIndex(e => e.Code, "UQ_AssessmentStatus_Code").IsUnique();

            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(e => e.DisplayName)
                .IsRequired()
                .HasMaxLength(40);
>>>>>>> parent of d7abfff (DB Change)
        });

        modelBuilder.Entity<AssessmentType>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.TypeID).HasName("PK__Assessme__516F03958BFA1826");
            entity.ToTable("AssessmentType");
            entity.Property(e => e.Code).IsRequired().HasMaxLength(30);
            entity.Property(e => e.DisplayName).IsRequired().HasMaxLength(50);
=======
            entity.ToTable("AssessmentType");

            entity.HasIndex(e => e.Code, "UQ_AssessmentType_Code").IsUnique();

            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(e => e.DisplayName)
                .IsRequired()
                .HasMaxLength(40);
>>>>>>> parent of d7abfff (DB Change)
        });

        modelBuilder.Entity<AttendanceRecord>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.AttendanceID).HasName("PK__Attendan__8B69263CA9285929");
            entity.ToTable("AttendanceRecord");
            entity.HasIndex(e => new { e.StudentID, e.AttendanceDate }, "UQ_Attendance").IsUnique();
            entity.Property(e => e.Notes).HasMaxLength(500);
=======
            entity.HasKey(e => e.AttendanceID).HasName("PK_Attendance");

            entity.ToTable("AttendanceRecord");

            entity.HasIndex(e => e.AttendanceDate, "IX_Attendance_Date").IsDescending();

            entity.HasIndex(e => e.StatusID, "IX_Attendance_Status");

            entity.HasIndex(e => new { e.StudentID, e.AttendanceDate }, "IX_Attendance_Student_Date").IsDescending(false, true);

            entity.HasIndex(e => new { e.StudentID, e.AttendanceDate }, "UQ_Attendance_StudentDate").IsUnique();

            entity.Property(e => e.Remarks).HasMaxLength(500);
>>>>>>> parent of d7abfff (DB Change)

            entity.HasOne(d => d.RecordedByStaff).WithMany(p => p.AttendanceRecords)
                .HasForeignKey(d => d.RecordedByStaffID)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Attendance_Staff");
            entity.HasOne(d => d.Status).WithMany(p => p.AttendanceRecords)
                .HasForeignKey(d => d.StatusID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Attendance_Status");
            entity.HasOne(d => d.Student).WithMany(p => p.AttendanceRecords)
                .HasForeignKey(d => d.StudentID)
                .HasConstraintName("FK_Attendance_Student");
        });

        modelBuilder.Entity<AttendanceStatus>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.StatusID).HasName("PK__Attendan__C8EE204386D3DDE3");
            entity.ToTable("AttendanceStatus");
            entity.Property(e => e.Code).IsRequired().HasMaxLength(30);
            entity.Property(e => e.DisplayName).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.ClassID).HasName("PK__Class__CB1927A0BA34C9FF");
            entity.ToTable("Class");
            entity.HasIndex(e => e.GradeID, "IX_Class_GradeID");
            entity.HasIndex(e => e.ClassTeacherStaffID, "IX_Class_Teacher");
            entity.HasIndex(e => new { e.GradeID, e.ClassSymbol }, "UQ_Class_GradeSymbol").IsUnique();
            entity.Property(e => e.ClassSymbol).IsRequired().HasMaxLength(10);

            entity.HasOne(d => d.ClassTeacherStaff).WithMany(p => p.Classes)
                .HasForeignKey(d => d.ClassTeacherStaffID)
                .HasConstraintName("FK_Class_ClassTeacher");
            entity.HasOne(d => d.Grade).WithMany(p => p.Classes)
                .HasForeignKey(d => d.GradeID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Class_Grade");
=======
            entity.HasKey(e => e.StatusID);

            entity.ToTable("AttendanceStatus");

            entity.HasIndex(e => e.Code, "UQ_AttendanceStatus_Code").IsUnique();

            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(e => e.DisplayName)
                .IsRequired()
                .HasMaxLength(40);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.AuditID);

            entity.ToTable("AuditLog");

            entity.HasIndex(e => e.ChangedAt, "IX_AuditLog_ChangedAt").IsDescending();

            entity.HasIndex(e => new { e.TableName, e.RowID }, "IX_AuditLog_Table_Row");

            entity.Property(e => e.Action)
                .IsRequired()
                .HasMaxLength(10);
            entity.Property(e => e.ChangedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_AuditLog_ChangedAt");
            entity.Property(e => e.TableName)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasOne(d => d.ChangedByNavigation).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.ChangedBy)
                .HasConstraintName("FK_AuditLog_User");
        });
        modelBuilder.Entity<CalendarEvent>(entity =>
        {
            entity.HasKey(e => e.EventID);

            entity.ToTable("CalendarEvent");

            entity.Property(e => e.Color).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.EventType)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.IsPublic).HasDefaultValue(true);
            entity.Property(e => e.Location).HasMaxLength(150);
            entity.Property(e => e.Subtitle).HasMaxLength(200);
            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(150);

            entity.HasOne(d => d.CreatedByStaff).WithMany(p => p.CalendarEvents)
                .HasForeignKey(d => d.CreatedByStaffID)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_CalendarEvent_Staff");
        });

        modelBuilder.Entity<ConsentType>(entity =>
        {
            entity.ToTable("ConsentType");

            entity.HasIndex(e => e.Code, "UQ_ConsentType_Code").IsUnique();

            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.DisplayName)
                .IsRequired()
                .HasMaxLength(80);
            entity.Property(e => e.IsRequired).HasDefaultValue(true, "DF_ConsentType_IsRequired");
            entity.Property(e => e.Version).HasDefaultValue(1, "DF_ConsentType_Version");
>>>>>>> parent of d7abfff (DB Change)
        });

        modelBuilder.Entity<ConsentType>(entity =>
        {
            entity.HasKey(e => e.ConsentTypeID).HasName("PK__ConsentT__9C65C0C42F0A1234");
            entity.ToTable("ConsentType");
            entity.Property(e => e.Code).IsRequired().HasMaxLength(50);
            entity.Property(e => e.DisplayName).IsRequired().HasMaxLength(150);
            entity.Property(e => e.IsRequired).HasDefaultValue(true);
            entity.Property(e => e.Version).HasDefaultValue(1);
            entity.Property(e => e.SortOrder).HasDefaultValue((short)0);
        });

        modelBuilder.Entity<FeeType>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.FeeTypeID).HasName("PK__FeeType__D276A580852C6CA2");
            entity.ToTable("FeeType");
            entity.Property(e => e.Code).IsRequired().HasMaxLength(30);
            entity.Property(e => e.DisplayName).IsRequired().HasMaxLength(50);
=======
            entity.ToTable("FeeType");

            entity.HasIndex(e => e.Code, "UQ_FeeType_Code").IsUnique();

            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.DisplayName)
                .IsRequired()
                .HasMaxLength(60);
>>>>>>> parent of d7abfff (DB Change)
        });

        modelBuilder.Entity<Grade>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.GradeID).HasName("PK__Grade__54F87A377AE35306");
            entity.ToTable("Grade");
            entity.HasIndex(e => e.GradeLevel, "UQ_Grade_Level").IsUnique();
            entity.Property(e => e.GradeLevel).IsRequired().HasMaxLength(10);
=======
            entity.ToTable("Grade");

            entity.HasIndex(e => e.ClassTeacherStaffID, "IX_Grade_ClassTeacherStaffID");

            entity.HasIndex(e => new { e.GradeLevel, e.ClassSymbol }, "UQ_Grade_LevelSymbol").IsUnique();

            entity.Property(e => e.ClassSymbol)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(e => e.GradeLevel)
                .IsRequired()
                .HasMaxLength(20);

            entity.HasOne(d => d.ClassTeacherStaff).WithMany(p => p.Grades)
                .HasForeignKey(d => d.ClassTeacherStaffID)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Grade_ClassTeacher");
>>>>>>> parent of d7abfff (DB Change)

            entity.HasMany(d => d.Subjects).WithMany(p => p.Grades)
                .UsingEntity<Dictionary<string, object>>(
                    "GradeSubject",
                    r => r.HasOne<Subject>().WithMany()
                        .HasForeignKey("SubjectID")
                        .HasConstraintName("FK_GradeSubject_Subject"),
                    l => l.HasOne<Grade>().WithMany()
                        .HasForeignKey("GradeID")
                        .HasConstraintName("FK_GradeSubject_Grade"),
                    j =>
                    {
                        j.HasKey("GradeID", "SubjectID");
                        j.ToTable("GradeSubject");
                        j.HasIndex(new[] { "SubjectID" }, "IX_GradeSubject_Subject");
                    });
        });

        modelBuilder.Entity<Homework>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.HomeworkID).HasName("PK__Homework__FDE46A92E89DDE29");
            entity.ToTable("Homework");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(150);
=======
            entity.ToTable("Homework");

            entity.HasIndex(e => e.DueDate, "IX_Homework_DueDate").IsDescending();

            entity.HasIndex(e => e.GradeID, "IX_Homework_GradeID");

            entity.HasIndex(e => e.AssignedByStaffID, "IX_Homework_Staff");

            entity.HasIndex(e => e.SubjectID, "IX_Homework_SubjectID");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Homework_CreatedAt");
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.HasOne(d => d.AssignedByStaff).WithMany(p => p.Homeworks)
                .HasForeignKey(d => d.AssignedByStaffID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Homework_Staff");
>>>>>>> parent of d7abfff (DB Change)

            entity.HasOne(d => d.Grade).WithMany(p => p.Homeworks)
                .HasForeignKey(d => d.GradeID)
                .HasConstraintName("FK_Homework_Grade");
<<<<<<< HEAD
            entity.HasOne(d => d.Staff).WithMany(p => p.Homeworks)
                .HasForeignKey(d => d.StaffID)
                .HasConstraintName("FK_Homework_Staff");
=======

>>>>>>> parent of d7abfff (DB Change)
            entity.HasOne(d => d.Subject).WithMany(p => p.Homeworks)
                .HasForeignKey(d => d.SubjectID)
                .HasConstraintName("FK_Homework_Subject");
        });

        modelBuilder.Entity<Incident>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.IncidentID).HasName("PK__Incident__3D80539216DF8A4B");
            entity.ToTable("Incident");
            entity.Property(e => e.Description).IsRequired().HasMaxLength(2000);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Open");
=======
            entity.ToTable("Incident", tb => tb.HasTrigger("trg_Incident_Audit"));

            entity.HasIndex(e => e.Severity, "IX_Incident_Severity").IsDescending();

            entity.HasIndex(e => e.Status, "IX_Incident_Status").HasFilter("([Status]<>'Resolved')");

            entity.HasIndex(e => new { e.StudentID, e.OccurredAt }, "IX_Incident_Student").IsDescending(false, true);

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(2000);
            entity.Property(e => e.Resolution).HasMaxLength(2000);
            entity.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("Open");
>>>>>>> parent of d7abfff (DB Change)

            entity.HasOne(d => d.Category).WithMany(p => p.Incidents)
                .HasForeignKey(d => d.CategoryID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Incident_Category");

            entity.HasOne(d => d.ReportedByStaff).WithMany(p => p.Incidents)
                .HasForeignKey(d => d.ReportedByStaffID)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Incident_Staff");
            entity.HasOne(d => d.Student).WithMany(p => p.Incidents)
                .HasForeignKey(d => d.StudentID)
                .HasConstraintName("FK_Incident_Student");
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.InvoiceID).HasName("PK__Invoice__D796AAD5DA356D5E");
            entity.ToTable("Invoice");
            entity.HasIndex(e => new { e.StudentID, e.IssueDate }, "IX_Invoice_Student");
=======
            entity.ToTable("Invoice", tb => tb.HasTrigger("trg_Invoice_Audit"));

            entity.HasIndex(e => e.DueDate, "IX_Invoice_DueDate").HasFilter("([StatusID] IN ((1), (3), (4)))");

            entity.HasIndex(e => e.StatusID, "IX_Invoice_Status").HasFilter("([StatusID]<>(5))");

            entity.HasIndex(e => new { e.StudentID, e.IssueDate }, "IX_Invoice_Student").IsDescending(false, true);

            entity.HasIndex(e => new { e.AcademicYear, e.Term }, "IX_Invoice_YearTerm").IsDescending(true, false);

            entity.HasIndex(e => e.InvoiceNumber, "UQ_Invoice_Number").IsUnique();

>>>>>>> parent of d7abfff (DB Change)
            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.AmountPaid).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Invoice_CreatedAt");
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.InvoiceNumber)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.StatusID).HasDefaultValue((byte)1, "DF_Invoice_Status");
            entity.Property(e => e.Term).HasMaxLength(20);

            entity.HasOne(d => d.FeeType).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.FeeTypeID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Invoice_FeeType");

            entity.HasOne(d => d.Status).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.StatusID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Invoice_Status");
            entity.HasOne(d => d.Student).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.StudentID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Invoice_Student");
        });

        modelBuilder.Entity<Location>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.LocationID).HasName("PK__Location__E7FEA4774A7D8828");
            entity.ToTable("Location");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
=======
            entity.ToTable("Location");

            entity.Property(e => e.LocationName)
                .IsRequired()
                .HasMaxLength(150);
            entity.Property(e => e.LocationType).HasMaxLength(30);
            entity.Property(e => e.MapURL).HasMaxLength(500);
>>>>>>> parent of d7abfff (DB Change)
        });

        modelBuilder.Entity<Media>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.MediaID).HasName("PK__Media__B2C2B5AFCBD3DB29");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.FileURL).IsRequired().HasMaxLength(500);
            entity.Property(e => e.MediaType).IsRequired().HasMaxLength(20);
            entity.Property(e => e.UploadedAt).HasDefaultValueSql("(sysutcdatetime())");
=======
            entity.HasKey(e => e.MediaID);

            entity.HasIndex(e => e.EventDate, "IX_Media_EventDate").IsDescending();

            entity.HasIndex(e => e.GradeID, "IX_Media_GradeID");

            entity.HasIndex(e => e.UploadedByStaffID, "IX_Media_StaffID");

            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.FileURL)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.MediaType)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.UploadedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Media_UploadedAt");
>>>>>>> parent of d7abfff (DB Change)

            entity.HasOne(d => d.Grade).WithMany(p => p.Media)
                .HasForeignKey(d => d.GradeID)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Media_Grade");
            entity.HasOne(d => d.UploadedByStaff).WithMany(p => p.Media)
                .HasForeignKey(d => d.UploadedByStaffID)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Media_Staff");
        });

        modelBuilder.Entity<Notice>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.NoticeID).HasName("PK__Notice__CE83CB859B61B033");
            entity.ToTable("Notice");
            entity.Property(e => e.DatePosted).HasDefaultValueSql("(sysutcdatetime())");
=======
            entity.ToTable("Notice");

            entity.HasIndex(e => e.DatePosted, "IX_Notice_DatePosted").IsDescending();

            entity.HasIndex(e => e.IsPinned, "IX_Notice_IsPinned").HasFilter("([IsPinned]=(1))");

            entity.Property(e => e.DatePosted).HasDefaultValueSql("(sysutcdatetime())", "DF_Notice_DatePosted");
>>>>>>> parent of d7abfff (DB Change)
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.NoticeName).IsRequired().HasMaxLength(150);
            entity.Property(e => e.NoticeType).IsRequired().HasMaxLength(30);

<<<<<<< HEAD
            entity.HasOne(d => d.Grade).WithMany(p => p.Notices)
                .HasForeignKey(d => d.GradeID)
                .HasConstraintName("FK_Notice_Grade");
=======
>>>>>>> parent of d7abfff (DB Change)
            entity.HasOne(d => d.Staff).WithMany(p => p.Notices)
                .HasForeignKey(d => d.StaffID)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Notice_Staff");
        });

        modelBuilder.Entity<Parent>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.ParentID).HasName("PK__Parent__D339510F7F87BE76");
            entity.ToTable("Parent");
            entity.HasIndex(e => e.UserID, "IX_Parent_UserID");
            entity.HasIndex(e => e.UserID, "UQ_Parent_User").IsUnique();
=======
            entity.ToTable("Parent");

            entity.HasIndex(e => e.IsActive, "IX_Parent_IsActive").HasFilter("([IsActive]=(1))");

            entity.HasIndex(e => e.IDNumber, "UQ_Parent_IDNumber")
                .IsUnique()
                .HasFilter("([IDNumber] IS NOT NULL)");

            entity.HasIndex(e => e.UserID, "UQ_Parent_UserID").IsUnique();

>>>>>>> parent of d7abfff (DB Change)
            entity.Property(e => e.ContactNumber).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Parent_CreatedAt");
            entity.Property(e => e.Ethnicity).HasMaxLength(60);
            entity.Property(e => e.Gender).HasMaxLength(30);
            entity.Property(e => e.HomeLanguage).HasMaxLength(60);
            entity.Property(e => e.IDNumber).HasMaxLength(13);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Parent_IsActive");
            entity.Property(e => e.Relationship)
                .IsRequired()
                .HasMaxLength(20);

            entity.HasOne(d => d.User).WithOne(p => p.Parent)
                .HasForeignKey<Parent>(d => d.UserID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Parent_User");

            entity.HasMany(d => d.Students).WithMany(p => p.Parents)
                .UsingEntity<Dictionary<string, object>>(
                    "ParentStudent",
                    r => r.HasOne<Student>().WithMany()
                        .HasForeignKey("StudentID")
                        .HasConstraintName("FK_ParentStudent_Student"),
                    l => l.HasOne<Parent>().WithMany()
                        .HasForeignKey("ParentID")
                        .HasConstraintName("FK_ParentStudent_Parent"),
                    j =>
                    {
                        j.HasKey("ParentID", "StudentID");
                        j.ToTable("ParentStudent");
                        j.HasIndex(new[] { "StudentID" }, "IX_ParentStudent_Student");
                    });
        });

        modelBuilder.Entity<ParentAddress>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.AddressID).HasName("PK__ParentAd__091C2A1B60396FF6");
=======
            entity.HasKey(e => e.AddressID);

>>>>>>> parent of d7abfff (DB Change)
            entity.ToTable("ParentAddress");
            entity.HasIndex(e => e.ParentID, "IX_ParentAddress_ParentID");
<<<<<<< HEAD
            entity.Property(e => e.AddressType).HasMaxLength(20);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Country).HasMaxLength(50).HasDefaultValue("South Africa");
            entity.Property(e => e.IsPrimary).HasDefaultValue(true);
            entity.Property(e => e.Line1).HasMaxLength(200);
=======

            entity.HasIndex(e => e.ParentID, "UQ_ParentAddress_OnePrimary")
                .IsUnique()
                .HasFilter("([IsPrimary]=(1))");

            entity.Property(e => e.AddressType)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(e => e.City)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.Country)
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValue("South Africa", "DF_ParentAddress_Country");
            entity.Property(e => e.Line1)
                .IsRequired()
                .HasMaxLength(200);
>>>>>>> parent of d7abfff (DB Change)
            entity.Property(e => e.Line2).HasMaxLength(200);
            entity.Property(e => e.PostalCode)
                .IsRequired()
                .HasMaxLength(10);
            entity.Property(e => e.Province)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Suburb).HasMaxLength(100);

            entity.HasOne(d => d.Parent).WithOne(p => p.ParentAddress)
                .HasForeignKey<ParentAddress>(d => d.ParentID)
                .HasConstraintName("FK_ParentAddress_Parent");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.PaymentID).HasName("PK__Payment__9B556A589305A7B7");
            entity.ToTable("Payment");
=======
            entity.ToTable("Payment", tb =>
                {
                    tb.HasTrigger("trg_Payment_Audit");
                    tb.HasTrigger("trg_Payment_UpdateInvoice");
                });

            entity.HasIndex(e => e.PaidOn, "IX_Payment_Date").IsDescending();

            entity.HasIndex(e => new { e.InvoiceID, e.PaidOn }, "IX_Payment_Invoice").IsDescending(false, true);

            entity.HasIndex(e => e.MethodID, "IX_Payment_Method");

            entity.HasIndex(e => e.PaymentReference, "UQ_Payment_Reference").IsUnique();

>>>>>>> parent of d7abfff (DB Change)
            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Payment_CreatedAt");
            entity.Property(e => e.ExternalReference).HasMaxLength(100);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.PaymentReference)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.StatusID).HasDefaultValue((byte)2, "DF_Payment_Status");

            entity.HasOne(d => d.Invoice).WithMany(p => p.Payments)
                .HasForeignKey(d => d.InvoiceID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payment_Invoice");
            entity.HasOne(d => d.Method).WithMany(p => p.Payments)
                .HasForeignKey(d => d.MethodID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payment_Method");
            entity.HasOne(d => d.ReceivedByStaff).WithMany(p => p.Payments)
                .HasForeignKey(d => d.ReceivedByStaffID)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Payment_Staff");
            entity.HasOne(d => d.Status).WithMany(p => p.Payments)
                .HasForeignKey(d => d.StatusID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payment_Status");
        });

        modelBuilder.Entity<PaymentMethod>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.MethodID).HasName("PK__PaymentM__FC681FB1C422C20D");
            entity.ToTable("PaymentMethod");
            entity.Property(e => e.Code).IsRequired().HasMaxLength(30);
            entity.Property(e => e.DisplayName).IsRequired().HasMaxLength(50);
=======
            entity.HasKey(e => e.MethodID);

            entity.ToTable("PaymentMethod");

            entity.HasIndex(e => e.Code, "UQ_PaymentMethod_Code").IsUnique();

            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.DisplayName)
                .IsRequired()
                .HasMaxLength(60);
>>>>>>> parent of d7abfff (DB Change)
        });

        modelBuilder.Entity<PaymentStatus>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.StatusID).HasName("PK__PaymentS__C8EE2043379B9C58");
            entity.ToTable("PaymentStatus");
            entity.Property(e => e.Code).IsRequired().HasMaxLength(30);
            entity.Property(e => e.DisplayName).IsRequired().HasMaxLength(50);
=======
            entity.HasKey(e => e.StatusID);

            entity.ToTable("PaymentStatus");

            entity.HasIndex(e => e.Code, "UQ_PaymentStatus_Code").IsUnique();

            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(e => e.DisplayName)
                .IsRequired()
                .HasMaxLength(40);
>>>>>>> parent of d7abfff (DB Change)
        });

        modelBuilder.Entity<ProofOfPayment>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.ProofID).HasName("PK__ProofOfP__E33C702C3ACBECE6");
            entity.ToTable("ProofOfPayment");
            entity.Property(e => e.ContentType).HasMaxLength(100);
            entity.Property(e => e.FileName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.FilePath).IsRequired().HasMaxLength(500);
            entity.Property(e => e.UploadedAt).HasDefaultValueSql("(sysutcdatetime())");
=======
            entity.HasKey(e => e.ProofID);

            entity.ToTable("ProofOfPayment");

            entity.HasIndex(e => e.PaymentID, "IX_ProofOfPayment_PaymentID");

            entity.Property(e => e.ContentType)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.FileName)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.FilePath)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.UploadedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_ProofOfPayment_UploadedAt");
>>>>>>> parent of d7abfff (DB Change)

            entity.HasOne(d => d.Payment).WithMany(p => p.ProofOfPayments)
                .HasForeignKey(d => d.PaymentID)
                .HasConstraintName("FK_ProofOfPayment_Payment");
        });

        modelBuilder.Entity<ReportCard>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.ReportCardID).HasName("PK__ReportCa__CBAAABBCF2781D3A");
            entity.ToTable("ReportCard");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.OverallAverage).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.PrincipalComment).HasMaxLength(2000);
            entity.Property(e => e.TeacherComment).HasMaxLength(2000);
            entity.Property(e => e.Term).IsRequired().HasMaxLength(10);
=======
            entity.ToTable("ReportCard");

            entity.HasIndex(e => new { e.StudentID, e.AcademicYear, e.Term }, "UQ_ReportCard_StudentTerm").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.OverallAverage).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.PrincipalComment).HasMaxLength(1000);
            entity.Property(e => e.StatusID).HasDefaultValue((byte)1);
            entity.Property(e => e.TeacherComment).HasMaxLength(1000);
            entity.Property(e => e.Term)
                .IsRequired()
                .HasMaxLength(20);
>>>>>>> parent of d7abfff (DB Change)

            entity.HasOne(d => d.Status).WithMany(p => p.ReportCards)
                .HasForeignKey(d => d.StatusID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ReportCard_Status");
            entity.HasOne(d => d.Student).WithMany(p => p.ReportCards)
                .HasForeignKey(d => d.StudentID)
                .HasConstraintName("FK_ReportCard_Student");
        });

        modelBuilder.Entity<ReportCardStatus>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.StatusID).HasName("PK__ReportCa__C8EE2043C33205D2");
            entity.ToTable("ReportCardStatus");
            entity.Property(e => e.Code).IsRequired().HasMaxLength(30);
            entity.Property(e => e.DisplayName).IsRequired().HasMaxLength(50);
=======
            entity.HasKey(e => e.StatusID);

            entity.ToTable("ReportCardStatus");

            entity.HasIndex(e => e.Code, "UQ_ReportCardStatus_Code").IsUnique();

            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.DisplayName)
                .IsRequired()
                .HasMaxLength(60);
>>>>>>> parent of d7abfff (DB Change)
        });

        modelBuilder.Entity<ReportCardSubject>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.ReportCardSubjectID).HasName("PK__ReportCa__BA2472754960876A");
            entity.ToTable("ReportCardSubject");
            entity.HasIndex(e => new { e.ReportCardID, e.SubjectID }, "UQ_ReportCardSubject").IsUnique();
            entity.Property(e => e.Letter).HasMaxLength(5);
=======
            entity.ToTable("ReportCardSubject");

            entity.HasIndex(e => e.ReportCardID, "IX_ReportCardSubject_ReportCard");

            entity.HasIndex(e => e.SubjectID, "IX_ReportCardSubject_Subject");

            entity.HasIndex(e => new { e.ReportCardID, e.SubjectID }, "UQ_ReportCardSubject").IsUnique();

            entity.Property(e => e.Letter).HasMaxLength(3);
>>>>>>> parent of d7abfff (DB Change)
            entity.Property(e => e.Mark).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Percentage).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("Pending", "DF_RCS_Status");
            entity.Property(e => e.TeacherComment).HasMaxLength(500);

            entity.HasOne(d => d.ReportCard).WithMany(p => p.ReportCardSubjects)
                .HasForeignKey(d => d.ReportCardID)
                .HasConstraintName("FK_ReportCardSubject_ReportCard");
            entity.HasOne(d => d.Subject).WithMany(p => p.ReportCardSubjects)
                .HasForeignKey(d => d.SubjectID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ReportCardSubject_Subject");
        });

        modelBuilder.Entity<Staff>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.StaffID).HasName("PK__Staff__96D4AAF7F70A885D");
            entity.HasIndex(e => e.UserID, "IX_Staff_UserID");
            entity.HasIndex(e => e.UserID, "UQ_Staff_User").IsUnique();
=======
            entity.HasIndex(e => e.IsActive, "IX_Staff_IsActive").HasFilter("([IsActive]=(1))");

            entity.HasIndex(e => e.UserID, "UQ_Staff_UserID").IsUnique();

>>>>>>> parent of d7abfff (DB Change)
            entity.Property(e => e.ContactNumber).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Staff_CreatedAt");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Staff_IsActive");

            entity.HasOne(d => d.User).WithOne(p => p.Staff)
                .HasForeignKey<Staff>(d => d.UserID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Staff_User");
        });

        modelBuilder.Entity<StaffSubject>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.StaffSubjectID).HasName("PK__StaffSub__18CB6ED870B74B46");
=======
>>>>>>> parent of d7abfff (DB Change)
            entity.ToTable("StaffSubject");
            entity.HasIndex(e => e.GradeID, "IX_StaffSubject_Grade");
<<<<<<< HEAD
            entity.HasIndex(e => e.StaffID, "IX_StaffSubject_Staff");
            entity.HasIndex(e => e.SubjectID, "IX_StaffSubject_Subject");
            entity.Property(e => e.GroupName).HasMaxLength(20);
=======

            entity.HasIndex(e => e.SubjectID, "IX_StaffSubject_Subject");

            entity.HasIndex(e => e.SubjectID, "UQ_StaffSubject_OneHODPerSubject")
                .IsUnique()
                .HasFilter("([IsHOD]=(1))");

            entity.HasIndex(e => new { e.StaffID, e.SubjectID }, "UQ_StaffSubject_UniqueAllGrades")
                .IsUnique()
                .HasFilter("([GradeID] IS NULL)");

            entity.HasIndex(e => new { e.StaffID, e.SubjectID, e.GradeID }, "UQ_StaffSubject_UniqueGrade")
                .IsUnique()
                .HasFilter("([GradeID] IS NOT NULL)");

            entity.Property(e => e.GroupName).HasMaxLength(50);
>>>>>>> parent of d7abfff (DB Change)

            entity.HasOne(d => d.Grade).WithMany(p => p.StaffSubjects)
                .HasForeignKey(d => d.GradeID)
                .HasConstraintName("FK_StaffSubject_Grade");
            entity.HasOne(d => d.Staff).WithMany(p => p.StaffSubjects)
                .HasForeignKey(d => d.StaffID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StaffSubject_Staff");
<<<<<<< HEAD
            entity.HasOne(d => d.Subject).WithMany(p => p.StaffSubjects)
                .HasForeignKey(d => d.SubjectID)
=======

            entity.HasOne(d => d.Subject).WithOne(p => p.StaffSubject)
                .HasForeignKey<StaffSubject>(d => d.SubjectID)
>>>>>>> parent of d7abfff (DB Change)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StaffSubject_Subject");
        });
        modelBuilder.Entity<Student>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.StudentID).HasName("PK__Student__32C52A7953C0B109");
            entity.ToTable("Student");
            entity.HasIndex(e => e.ClassID, "IX_Student_ClassID");
            entity.HasIndex(e => e.IDNumber, "IX_Student_IDNumber");
            entity.HasIndex(e => e.UserID, "UQ_Student_User").IsUnique();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
=======
            entity.ToTable("Student");

            entity.HasIndex(e => e.GradeID, "IX_Student_GradeID");

            entity.HasIndex(e => e.IsActive, "IX_Student_IsActive").HasFilter("([IsActive]=(1))");

            entity.HasIndex(e => e.WellnessFlag, "IX_Student_WellnessFlag").HasFilter("([WellnessFlag]=(1))");

            entity.HasIndex(e => e.IDNumber, "UQ_Student_IDNumber")
                .IsUnique()
                .HasFilter("([IDNumber] IS NOT NULL)");

            entity.HasIndex(e => e.UserID, "UQ_Student_UserID").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Student_CreatedAt");
>>>>>>> parent of d7abfff (DB Change)
            entity.Property(e => e.EmergencyName).HasMaxLength(150);
            entity.Property(e => e.EmergencyPhone).HasMaxLength(20);
            entity.Property(e => e.Ethnicity).HasMaxLength(60);
            entity.Property(e => e.Gender).HasMaxLength(30);
            entity.Property(e => e.HomeLanguage).HasMaxLength(60);
            entity.Property(e => e.IDNumber).HasMaxLength(13);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Student_IsActive");
            entity.Property(e => e.MedicalAlert).HasMaxLength(500);

            entity.HasOne(d => d.Grade).WithMany(p => p.Students)
                .HasForeignKey(d => d.GradeID)
                .OnDelete(DeleteBehavior.ClientSetNull)
<<<<<<< HEAD
                .HasConstraintName("FK_Student_Class");
=======
                .HasConstraintName("FK_Student_Grade");

>>>>>>> parent of d7abfff (DB Change)
            entity.HasOne(d => d.User).WithOne(p => p.Student)
                .HasForeignKey<Student>(d => d.UserID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Student_User");
        });

        modelBuilder.Entity<StudentAddress>(entity =>
        {
            entity.HasKey(e => new { e.StudentID, e.AddressID });
            entity.ToTable("StudentAddress");
<<<<<<< HEAD
            entity.Property(e => e.IsPrimary).HasDefaultValue(true);

            entity.HasOne(d => d.Address).WithMany(p => p.StudentAddresses)
                .HasForeignKey(d => d.AddressID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentAddress_Address");
            entity.HasOne(d => d.Student).WithMany(p => p.StudentAddresses)
                .HasForeignKey(d => d.StudentID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentAddress_Student");
=======

            entity.HasIndex(e => e.AddressID, "IX_StudentAddress_AddressID");

            entity.HasIndex(e => e.StudentID, "UQ_StudentAddress_OnePrimary")
                  .IsUnique()
                  .HasFilter("([IsPrimary]=(1))");

            entity.Property(e => e.IsPrimary)
                  .HasDefaultValue(false, "DF_StudentAddress_IsPrimary");

            entity.HasOne(d => d.Student)
                  .WithMany(p => p.Addresses)
                  .HasForeignKey(d => d.StudentID)
                  .OnDelete(DeleteBehavior.Cascade)
                  .HasConstraintName("FK_StudentAddress_Student");

            entity.HasOne(d => d.ParentAddress)
                  .WithMany(p => p.StudentAddresses)
                  .HasForeignKey(d => d.AddressID)
                  .OnDelete(DeleteBehavior.Cascade)
                  .HasConstraintName("FK_StudentAddress_ParentAddress");
>>>>>>> parent of d7abfff (DB Change)
        });

        modelBuilder.Entity<StudentConsent>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.ConsentID).HasName("PK__StudentC__374AB0A6023600A9");
            entity.ToTable("StudentConsent");
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.IpAddress).HasMaxLength(50);
=======
            entity.HasKey(e => e.ConsentID);

            entity.ToTable("StudentConsent", tb => tb.HasTrigger("trg_StudentConsent_Audit"));

            entity.HasIndex(e => new { e.ConsentTypeID, e.StudentID, e.SignedAt }, "IX_StudentConsent_Current").IsDescending(false, false, true);

            entity.HasIndex(e => e.IpAddress, "IX_StudentConsent_IpAddress").HasFilter("([IpAddress] IS NOT NULL)");

            entity.HasIndex(e => new { e.StudentID, e.ConsentTypeID, e.SignedYear }, "UQ_StudentConsent_CurrentYear")
                .IsUnique()
                .HasFilter("([RevokedAt] IS NULL)");

            entity.Property(e => e.ConsentVersion).HasDefaultValue(1, "DF_StudentConsent_Version");
            entity.Property(e => e.IpAddress).HasMaxLength(45);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.RevokedReason).HasMaxLength(500);
            entity.Property(e => e.SignedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_StudentConsent_SignedAt");
            entity.Property(e => e.SignedYear).HasComputedColumnSql("(datepart(year,[SignedAt]))", true);

            entity.HasOne(d => d.ConsentType).WithMany(p => p.StudentConsents)
                .HasForeignKey(d => d.ConsentTypeID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentConsent_Type");

            entity.HasOne(d => d.SignedByParent).WithMany(p => p.StudentConsents)
                .HasForeignKey(d => d.SignedByParentID)
                .HasConstraintName("FK_StudentConsent_Parent");
>>>>>>> parent of d7abfff (DB Change)

            entity.HasOne(d => d.Student).WithMany(p => p.StudentConsents)
                .HasForeignKey(d => d.StudentID)
                .HasConstraintName("FK_StudentConsent_Student");

            entity.HasOne(d => d.ConsentType).WithMany(p => p.StudentConsents)
                .HasForeignKey(d => d.ConsentTypeID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentConsent_ConsentType");

            entity.HasOne(d => d.SignedByParent).WithMany(p => p.StudentConsents)
                .HasForeignKey(d => d.SignedByParentID)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_StudentConsent_Parent");
        });

        modelBuilder.Entity<StudentSubject>(entity =>
        {
            entity.HasKey(e => new { e.StudentID, e.SubjectID });
            entity.ToTable("StudentSubject");
<<<<<<< HEAD
            entity.Property(e => e.EnrolledOn).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.GroupName).HasMaxLength(20);
=======

            entity.HasIndex(e => e.EnrolledOn, "IX_StudentSubject_EnrolledOn");

            entity.HasIndex(e => e.SubjectID, "IX_StudentSubject_Subject");

            entity.Property(e => e.EnrolledOn).HasDefaultValueSql("(sysutcdatetime())", "DF_StudentSubject_EnrolledOn");
            entity.Property(e => e.GroupName).HasMaxLength(50);
>>>>>>> parent of d7abfff (DB Change)

            entity.HasOne(d => d.Student).WithMany(p => p.StudentSubjects)
                .HasForeignKey(d => d.StudentID)
                .HasConstraintName("FK_StudentSubject_Student");
            entity.HasOne(d => d.Subject).WithMany(p => p.StudentSubjects)
                .HasForeignKey(d => d.SubjectID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentSubject_Subject");
        });

        modelBuilder.Entity<Subject>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.SubjectID).HasName("PK__Subject__AC1BA388140A9D5D");
            entity.ToTable("Subject");
            entity.HasIndex(e => e.SubjectType, "IX_Subject_Type");
            entity.Property(e => e.Description).IsRequired().HasMaxLength(150);
            entity.Property(e => e.SubjectType).IsRequired().HasMaxLength(30).HasDefaultValue("Core");
=======
            entity.ToTable("Subject");

            entity.HasIndex(e => e.SubjectType, "IX_Subject_SubjectType");

            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.SubjectType)
                .IsRequired()
                .HasMaxLength(30);
>>>>>>> parent of d7abfff (DB Change)
        });

        modelBuilder.Entity<SupportNote>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.NoteID).HasName("PK__SupportN__EACE357FE527772D");
            entity.ToTable("SupportNote");
            entity.Property(e => e.Category).HasMaxLength(30);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Note).IsRequired().HasMaxLength(2000);
            entity.Property(e => e.Visibility).IsRequired().HasMaxLength(20).HasDefaultValue("Staff");
=======
            entity.ToTable("SupportNote", tb => tb.HasTrigger("trg_SupportNote_Audit"));

            entity.HasIndex(e => new { e.StudentID, e.CreatedAt }, "IX_SupportNote_Student").IsDescending(false, true);

            entity.HasIndex(e => new { e.Visibility, e.CreatedAt }, "IX_SupportNote_Visibility").IsDescending(false, true);

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_SupportNote_CreatedAt");
            entity.Property(e => e.NoteText)
                .IsRequired()
                .HasMaxLength(2000);
            entity.Property(e => e.Visibility)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("Staff", "DF_SupportNote_Visibility");
>>>>>>> parent of d7abfff (DB Change)

            entity.HasOne(d => d.AuthorStaff).WithMany(p => p.SupportNotes)
                .HasForeignKey(d => d.AuthorStaffID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupportNote_Staff");
<<<<<<< HEAD
=======

            entity.HasOne(d => d.Category).WithMany(p => p.SupportNotes)
                .HasForeignKey(d => d.CategoryID)
                .HasConstraintName("FK_SupportNote_Category");

>>>>>>> parent of d7abfff (DB Change)
            entity.HasOne(d => d.Student).WithMany(p => p.SupportNotes)
                .HasForeignKey(d => d.StudentID)
                .HasConstraintName("FK_SupportNote_Student");
        });

        modelBuilder.Entity<TeacherComment>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.CommentID).HasName("PK__TeacherC__C3B4DFAA60FFAA37");
            entity.ToTable("TeacherComment");
            entity.Property(e => e.Comment).IsRequired().HasMaxLength(2000);
            entity.Property(e => e.CommentDate).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Staff).WithMany(p => p.TeacherComments)
                .HasForeignKey(d => d.StaffID)
                .HasConstraintName("FK_TeacherComment_Staff");
=======
            entity.HasKey(e => e.CommentID);

            entity.ToTable("TeacherComment");

            entity.HasIndex(e => e.StaffID, "IX_Comment_Staff");

            entity.HasIndex(e => new { e.StudentID, e.CommentDate }, "IX_Comment_Student").IsDescending(false, true);

            entity.Property(e => e.CommentText)
                .IsRequired()
                .HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Comment_CreatedAt");

            entity.HasOne(d => d.Staff).WithMany(p => p.TeacherComments)
                .HasForeignKey(d => d.StaffID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Comment_Staff");

>>>>>>> parent of d7abfff (DB Change)
            entity.HasOne(d => d.Student).WithMany(p => p.TeacherComments)
                .HasForeignKey(d => d.StudentID)
                .HasConstraintName("FK_Comment_Student");
        });

        modelBuilder.Entity<Timetable>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.TimetableID).HasName("PK__Timetabl__68413F40D9C1387F");
            entity.ToTable("Timetable");
            entity.HasIndex(e => new { e.GradeID, e.DayOfWeek, e.Period }, "UQ_Timetable_Slot").IsUnique();
=======
            entity.ToTable("Timetable");

            entity.HasIndex(e => new { e.DayOfWeek, e.Period }, "IX_Timetable_DayPeriod");

            entity.HasIndex(e => e.LocationID, "IX_Timetable_LocationID");

            entity.HasIndex(e => e.StaffID, "IX_Timetable_StaffID");

            entity.HasIndex(e => e.SubjectID, "IX_Timetable_SubjectID");

            entity.HasIndex(e => new { e.GradeID, e.DayOfWeek, e.Period }, "UQ_Timetable_GradeSlot").IsUnique();

            entity.HasIndex(e => new { e.LocationID, e.DayOfWeek, e.Period }, "UQ_Timetable_LocationSlot")
                .IsUnique()
                .HasFilter("([LocationID] IS NOT NULL)");

            entity.HasIndex(e => new { e.StaffID, e.DayOfWeek, e.Period }, "UQ_Timetable_StaffSlot").IsUnique();

            entity.Property(e => e.GroupName).HasMaxLength(50);
>>>>>>> parent of d7abfff (DB Change)

            entity.HasOne(d => d.Grade).WithMany(p => p.Timetables)
                .HasForeignKey(d => d.GradeID)
                .HasConstraintName("FK_Timetable_Grade");

<<<<<<< HEAD
            // NEW — Timetable → Location
            entity.HasOne(d => d.Location).WithMany(p => p.Timetables)
                .HasForeignKey(d => d.LocationID)
=======
            entity.HasOne(d => d.Location).WithMany(p => p.Timetables)
                .HasForeignKey(d => d.LocationID)
                .OnDelete(DeleteBehavior.SetNull)
>>>>>>> parent of d7abfff (DB Change)
                .HasConstraintName("FK_Timetable_Location");

            entity.HasOne(d => d.Staff).WithMany(p => p.Timetables)
                .HasForeignKey(d => d.StaffID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Timetable_Staff");
            entity.HasOne(d => d.Subject).WithMany(p => p.Timetables)
                .HasForeignKey(d => d.SubjectID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Timetable_Subject");
        });

        modelBuilder.Entity<WellnessCategory>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.CategoryID).HasName("PK__Wellness__19093A2B80282C38");
            entity.ToTable("WellnessCategory");
            entity.Property(e => e.Code).IsRequired().HasMaxLength(30);
            entity.Property(e => e.DisplayName).IsRequired().HasMaxLength(50);
=======
            entity.HasKey(e => e.CategoryID);

            entity.ToTable("WellnessCategory");

            entity.HasIndex(e => e.Code, "UQ_WellnessCategory_Code").IsUnique();

            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.DisplayName)
                .IsRequired()
                .HasMaxLength(60);
>>>>>>> parent of d7abfff (DB Change)
        });

        modelBuilder.Entity<WellnessCheckin>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.CheckinID).HasName("PK__Wellness__F3C85D51D730E702");
            entity.ToTable("WellnessCheckin");
=======
            entity.HasKey(e => e.CheckinID);

            entity.ToTable("WellnessCheckin", tb => tb.HasTrigger("trg_WellnessCheckin_Audit"));

            entity.HasIndex(e => e.CategoryID, "IX_WellnessCheckin_Category");

            entity.HasIndex(e => e.RecordedAt, "IX_WellnessCheckin_Recent").IsDescending();

            entity.HasIndex(e => new { e.StudentID, e.RecordedAt }, "IX_WellnessCheckin_Student").IsDescending(false, true);

>>>>>>> parent of d7abfff (DB Change)
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.RecordedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_WellnessCheckin_RecordedAt");

            entity.HasOne(d => d.Category).WithMany(p => p.WellnessCheckins)
                .HasForeignKey(d => d.CategoryID)
                .OnDelete(DeleteBehavior.ClientSetNull)
<<<<<<< HEAD
                .HasConstraintName("FK_Wellness_Category");
=======
                .HasConstraintName("FK_WellnessCheckin_Category");

            entity.HasOne(d => d.RecordedByStaff).WithMany(p => p.WellnessCheckins)
                .HasForeignKey(d => d.RecordedByStaffID)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_WellnessCheckin_Staff");

>>>>>>> parent of d7abfff (DB Change)
            entity.HasOne(d => d.Student).WithMany(p => p.WellnessCheckins)
                .HasForeignKey(d => d.StudentID)
                .HasConstraintName("FK_WellnessCheckin_Student");
        });

        modelBuilder.Entity<vw_InvoiceSummary>(entity =>
        {
            entity.HasNoKey().ToView("vw_InvoiceSummary");
            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.AmountPaid).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Balance).HasColumnType("decimal(11, 2)");
            entity.Property(e => e.FeeTypeName).IsRequired().HasMaxLength(60);
            entity.Property(e => e.GradeName).IsRequired().HasMaxLength(41);
            entity.Property(e => e.InvoiceNumber).IsRequired().HasMaxLength(30);
            entity.Property(e => e.StatusCode).IsRequired().HasMaxLength(20);
            entity.Property(e => e.StatusName).IsRequired().HasMaxLength(40);
            entity.Property(e => e.StudentName).IsRequired().HasMaxLength(301);
            entity.Property(e => e.Term).HasMaxLength(20);
        });

        modelBuilder.Entity<vw_ReportCardSummary>(entity =>
        {
            entity.HasNoKey().ToView("vw_ReportCardSummary");
            entity.Property(e => e.GradeName).IsRequired().HasMaxLength(41);
            entity.Property(e => e.OverallAverage).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.StatusCode).IsRequired().HasMaxLength(30);
            entity.Property(e => e.StatusName).IsRequired().HasMaxLength(60);
            entity.Property(e => e.StudentName).IsRequired().HasMaxLength(301);
            entity.Property(e => e.Term).IsRequired().HasMaxLength(20);
        });

        modelBuilder.Entity<vw_StudentAttendanceRate>(entity =>
        {
            entity.HasNoKey().ToView("vw_StudentAttendanceRate");
            entity.Property(e => e.AttendanceRate).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.StudentName).IsRequired().HasMaxLength(301);
        });

        modelBuilder.Entity<vw_StudentBalance>(entity =>
        {
            entity.HasNoKey().ToView("vw_StudentBalance");
            entity.Property(e => e.GradeName).IsRequired().HasMaxLength(41);
            entity.Property(e => e.OutstandingBalance).HasColumnType("decimal(38, 2)");
            entity.Property(e => e.StudentName).IsRequired().HasMaxLength(301);
            entity.Property(e => e.TotalInvoiced).HasColumnType("decimal(38, 2)");
            entity.Property(e => e.TotalPaid).HasColumnType("decimal(38, 2)");
        });

        modelBuilder.Entity<vw_StudentConsentCurrent>(entity =>
        {
            entity.HasNoKey().ToView("vw_StudentConsentCurrent");
            entity.Property(e => e.ConsentCode).IsRequired().HasMaxLength(30);
            entity.Property(e => e.ConsentName).IsRequired().HasMaxLength(80);
        });

        modelBuilder.Entity<vw_StudentPendingConsent>(entity =>
        {
            entity.HasNoKey().ToView("vw_StudentPendingConsents");
            entity.Property(e => e.ConsentCode).IsRequired().HasMaxLength(30);
            entity.Property(e => e.ConsentName).IsRequired().HasMaxLength(80);
        });

        modelBuilder.Entity<vw_StudentWellnessSummary>(entity =>
        {
            entity.HasNoKey().ToView("vw_StudentWellnessSummary");
            entity.Property(e => e.StudentName).IsRequired().HasMaxLength(301);
        });

        modelBuilder.Entity<CalendarEvent>(entity =>
        {
            entity.HasKey(e => e.EventID).HasName("PK_CalendarEvent");
            entity.ToTable("CalendarEvent");
            entity.Property(e => e.Title).IsRequired().HasMaxLength(150);
            entity.Property(e => e.EventType).HasMaxLength(30);
            entity.Property(e => e.Subtitle).HasMaxLength(255);
            entity.Property(e => e.Color).HasMaxLength(20);
            entity.Property(e => e.Location).HasMaxLength(200);
            entity.Property(e => e.IsPublic).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(e => e.CreatedByStaff)
                  .WithMany()
                  .HasForeignKey(e => e.CreatedByStaffID)
                  .OnDelete(DeleteBehavior.SetNull)
                  .HasConstraintName("FK_CalendarEvent_Staff");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
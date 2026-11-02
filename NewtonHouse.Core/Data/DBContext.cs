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
    public virtual DbSet<CalendarEvent> CalendarEvents { get; set; }


    public virtual DbSet<Class> Classes { get; set; }

    public virtual DbSet<ConsentType> ConsentTypes { get; set; }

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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasKey(e => e.UserID).HasName("PK__AppUser__1788CCAC4289C1C1");

            entity.ToTable("AppUser");

            entity.HasIndex(e => e.UserRole, "IX_AppUser_Role");

            entity.HasIndex(e => e.Email, "UQ_AppUser_Email").IsUnique();

            entity.HasIndex(e => e.Username, "UQ_AppUser_Username").IsUnique();

            entity.Property(e => e.DateCreated).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(150);
            entity.Property(e => e.Firstname)
                .IsRequired()
                .HasMaxLength(150);
            entity.Property(e => e.FullName)
                .IsRequired()
                .HasMaxLength(301)
                .HasComputedColumnSql("(([Firstname]+N' ')+[Lastname])", true);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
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
        });

        modelBuilder.Entity<Assessment>(entity =>
        {
            entity.HasKey(e => e.AssessmentID).HasName("PK__Assessme__3D2BF83E82810CF1");

            entity.ToTable("Assessment");

            entity.HasIndex(e => new { e.GradeID, e.SubjectID }, "IX_Assessment_GradeSubject");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(150);
            entity.Property(e => e.TotalMark).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Weight).HasColumnType("decimal(5, 2)");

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
            entity.HasKey(e => e.AssessmentResultID).HasName("PK__Assessme__B8018D34896E9763");

            entity.ToTable("AssessmentResult");

            entity.HasIndex(e => new { e.AssessmentID, e.StudentID }, "UQ_AssessmentResult").IsUnique();

            entity.Property(e => e.Mark).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Assessment).WithMany(p => p.AssessmentResults)
                .HasForeignKey(d => d.AssessmentID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AssessmentResult_Assessment");

            entity.HasOne(d => d.Student).WithMany(p => p.AssessmentResults)
                .HasForeignKey(d => d.StudentID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AssessmentResult_Student");
        });

        modelBuilder.Entity<AssessmentStatus>(entity =>
        {
            entity.HasKey(e => e.StatusID).HasName("PK__Assessme__C8EE20430160255C");

            entity.ToTable("AssessmentStatus");

            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.DisplayName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<AssessmentType>(entity =>
        {
            entity.HasKey(e => e.TypeID).HasName("PK__Assessme__516F03958BFA1826");

            entity.ToTable("AssessmentType");

            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.DisplayName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<AttendanceRecord>(entity =>
        {
            entity.HasKey(e => e.AttendanceID).HasName("PK__Attendan__8B69263CA9285929");

            entity.ToTable("AttendanceRecord");

            entity.HasIndex(e => new { e.StudentID, e.AttendanceDate }, "UQ_Attendance").IsUnique();

            entity.Property(e => e.Notes).HasMaxLength(500);

            entity.HasOne(d => d.RecordedByStaff).WithMany(p => p.AttendanceRecords)
                .HasForeignKey(d => d.RecordedByStaffID)
                .HasConstraintName("FK_Attendance_Staff");

            entity.HasOne(d => d.Status).WithMany(p => p.AttendanceRecords)
                .HasForeignKey(d => d.StatusID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Attendance_Status");

            entity.HasOne(d => d.Student).WithMany(p => p.AttendanceRecords)
                .HasForeignKey(d => d.StudentID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Attendance_Student");
        });

        modelBuilder.Entity<AttendanceStatus>(entity =>
        {
            entity.HasKey(e => e.StatusID).HasName("PK__Attendan__C8EE204386D3DDE3");

            entity.ToTable("AttendanceStatus");

            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.DisplayName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.ClassID).HasName("PK__Class__CB1927A0BA34C9FF");

            entity.ToTable("Class");

            entity.HasIndex(e => e.GradeID, "IX_Class_GradeID");

            entity.HasIndex(e => e.ClassTeacherStaffID, "IX_Class_Teacher");

            entity.HasIndex(e => new { e.GradeID, e.ClassSymbol }, "UQ_Class_GradeSymbol").IsUnique();

            entity.Property(e => e.ClassSymbol)
                .IsRequired()
                .HasMaxLength(10);

            entity.HasOne(d => d.ClassTeacherStaff).WithMany(p => p.Classes)
                .HasForeignKey(d => d.ClassTeacherStaffID)
                .HasConstraintName("FK_Class_ClassTeacher");

            entity.HasOne(d => d.Grade).WithMany(p => p.Classes)
                .HasForeignKey(d => d.GradeID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Class_Grade");
        });

        modelBuilder.Entity<ConsentType>(entity =>
        {
            entity.ToTable("ConsentType");

            entity.Property(e => e.ConsentTypeID).ValueGeneratedNever();
            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.DisplayName)
                .IsRequired()
                .HasMaxLength(150);
            entity.Property(e => e.IsRequired).HasDefaultValue(true);
            entity.Property(e => e.Version).HasDefaultValue(1);
        });

        modelBuilder.Entity<FeeType>(entity =>
        {
            entity.HasKey(e => e.FeeTypeID).HasName("PK__FeeType__D276A580852C6CA2");

            entity.ToTable("FeeType");

            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.DisplayName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.GradeID).HasName("PK__Grade__54F87A377AE35306");

            entity.ToTable("Grade");

            entity.HasIndex(e => e.GradeLevel, "UQ_Grade_Level").IsUnique();

            entity.Property(e => e.GradeLevel)
                .IsRequired()
                .HasMaxLength(10);

            entity.HasMany(d => d.Subjects).WithMany(p => p.Grades)
                .UsingEntity<Dictionary<string, object>>(
                    "GradeSubject",
                    r => r.HasOne<Subject>().WithMany()
                        .HasForeignKey("SubjectID")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_GradeSubject_Subject"),
                    l => l.HasOne<Grade>().WithMany()
                        .HasForeignKey("GradeID")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_GradeSubject_Grade"),
                    j =>
                    {
                        j.HasKey("GradeID", "SubjectID");
                        j.ToTable("GradeSubject");
                    });
        });

        modelBuilder.Entity<Homework>(entity =>
        {
            entity.HasKey(e => e.HomeworkID).HasName("PK__Homework__FDE46A92E89DDE29");

            entity.ToTable("Homework");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(150);

            entity.HasOne(d => d.Grade).WithMany(p => p.Homeworks)
                .HasForeignKey(d => d.GradeID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Homework_Grade");

            entity.HasOne(d => d.Staff).WithMany(p => p.Homeworks)
                .HasForeignKey(d => d.StaffID)
                .HasConstraintName("FK_Homework_Staff");

            entity.HasOne(d => d.Subject).WithMany(p => p.Homeworks)
                .HasForeignKey(d => d.SubjectID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Homework_Subject");
        });

        modelBuilder.Entity<Incident>(entity =>
        {
            entity.HasKey(e => e.IncidentID).HasName("PK__Incident__3D80539216DF8A4B");

            entity.ToTable("Incident");

            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(2000);
            entity.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(20)
                .HasDefaultValue("Open");

            entity.HasOne(d => d.Staff).WithMany(p => p.Incidents)
                .HasForeignKey(d => d.StaffID)
                .HasConstraintName("FK_Incident_Staff");

            entity.HasOne(d => d.Student).WithMany(p => p.Incidents)
                .HasForeignKey(d => d.StudentID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Incident_Student");
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.InvoiceID).HasName("PK__Invoice__D796AAD5DA356D5E");

            entity.ToTable("Invoice");

            entity.HasIndex(e => new { e.StudentID, e.IssueDate }, "IX_Invoice_Student");

            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.AmountPaid).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Description).HasMaxLength(255);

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
            entity.HasKey(e => e.LocationID).HasName("PK__Location__E7FEA4774A7D8828");

            entity.ToTable("Location");

            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.MapURL).HasMaxLength(500);
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);
        });

        modelBuilder.Entity<Media>(entity =>
        {
            entity.HasKey(e => e.MediaID).HasName("PK__Media__B2C2B5AFCBD3DB29");

            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.FileURL)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.MediaType)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(e => e.UploadedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Grade).WithMany(p => p.Media)
                .HasForeignKey(d => d.GradeID)
                .HasConstraintName("FK_Media_Grade");

            entity.HasOne(d => d.UploadedByStaff).WithMany(p => p.Media)
                .HasForeignKey(d => d.UploadedByStaffID)
                .HasConstraintName("FK_Media_Staff");
        });

        modelBuilder.Entity<Notice>(entity =>
        {
            entity.HasKey(e => e.NoticeID).HasName("PK__Notice__CE83CB859B61B033");

            entity.ToTable("Notice");

            entity.Property(e => e.DatePosted).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.NoticeName)
                .IsRequired()
                .HasMaxLength(150);
            entity.Property(e => e.NoticeType)
                .IsRequired()
                .HasMaxLength(30);

            entity.HasOne(d => d.Grade).WithMany(p => p.Notices)
                .HasForeignKey(d => d.GradeID)
                .HasConstraintName("FK_Notice_Grade");

            entity.HasOne(d => d.Staff).WithMany(p => p.Notices)
                .HasForeignKey(d => d.StaffID)
                .HasConstraintName("FK_Notice_Staff");
        });
        modelBuilder.Entity<CalendarEvent>(entity =>
        {
            entity.HasKey(e => e.EventID).HasName("PK_CalendarEvent");

            entity.ToTable("CalendarEvent");

            entity.HasIndex(e => e.EventDate, "IX_CalendarEvent_Date");

            entity.Property(e => e.Title).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Subtitle).HasMaxLength(150);
            entity.Property(e => e.EventType).HasMaxLength(30);
            entity.Property(e => e.Color).HasMaxLength(20);
            entity.Property(e => e.Location).HasMaxLength(200);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.CreatedByStaff)
                .WithMany()
                .HasForeignKey(d => d.CreatedByStaffID)
                .HasConstraintName("FK_CalendarEvent_Staff");
        });

        modelBuilder.Entity<Parent>(entity =>
        {
            entity.HasKey(e => e.ParentID).HasName("PK__Parent__D339510F7F87BE76");

            entity.ToTable("Parent");

            entity.HasIndex(e => e.UserID, "IX_Parent_UserID");

            entity.HasIndex(e => e.UserID, "UQ_Parent_User").IsUnique();

            entity.Property(e => e.ContactNumber).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Ethnicity).HasMaxLength(60);
            entity.Property(e => e.Gender).HasMaxLength(30);
            entity.Property(e => e.HomeLanguage).HasMaxLength(60);
            entity.Property(e => e.IDNumber).HasMaxLength(13);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Relationship).HasMaxLength(20);

            entity.HasOne(d => d.User).WithOne(p => p.Parent)
                .HasForeignKey<Parent>(d => d.UserID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Parent_User");

            entity.HasMany(d => d.Students).WithMany(p => p.Parents)
                .UsingEntity<Dictionary<string, object>>(
                    "ParentStudent",
                    r => r.HasOne<Student>().WithMany()
                        .HasForeignKey("StudentID")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_ParentStudent_Student"),
                    l => l.HasOne<Parent>().WithMany()
                        .HasForeignKey("ParentID")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_ParentStudent_Parent"),
                    j =>
                    {
                        j.HasKey("ParentID", "StudentID");
                        j.ToTable("ParentStudent");
                    });
        });

        modelBuilder.Entity<ParentAddress>(entity =>
        {
            entity.HasKey(e => e.AddressID).HasName("PK__ParentAd__091C2A1B60396FF6");

            entity.ToTable("ParentAddress");

            entity.HasIndex(e => e.ParentID, "IX_ParentAddress_ParentID");

            entity.Property(e => e.AddressType).HasMaxLength(20);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Country)
                .HasMaxLength(50)
                .HasDefaultValue("South Africa");
            entity.Property(e => e.IsPrimary).HasDefaultValue(true);
            entity.Property(e => e.Line1).HasMaxLength(200);
            entity.Property(e => e.Line2).HasMaxLength(200);
            entity.Property(e => e.PostalCode).HasMaxLength(10);
            entity.Property(e => e.Province).HasMaxLength(50);
            entity.Property(e => e.Suburb).HasMaxLength(100);

            entity.HasOne(d => d.Parent).WithMany(p => p.ParentAddresses)
                .HasForeignKey(d => d.ParentID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ParentAddress_Parent");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentID).HasName("PK__Payment__9B556A589305A7B7");

            entity.ToTable("Payment");

            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.ExternalReference).HasMaxLength(100);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.PaymentReference).HasMaxLength(100);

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
                .HasConstraintName("FK_Payment_Staff");

            entity.HasOne(d => d.Status).WithMany(p => p.Payments)
                .HasForeignKey(d => d.StatusID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payment_Status");
        });

        modelBuilder.Entity<PaymentMethod>(entity =>
        {
            entity.HasKey(e => e.MethodID).HasName("PK__PaymentM__FC681FB1C422C20D");

            entity.ToTable("PaymentMethod");

            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.DisplayName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<PaymentStatus>(entity =>
        {
            entity.HasKey(e => e.StatusID).HasName("PK__PaymentS__C8EE2043379B9C58");

            entity.ToTable("PaymentStatus");

            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.DisplayName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<ProofOfPayment>(entity =>
        {
            entity.HasKey(e => e.ProofID).HasName("PK__ProofOfP__E33C702C3ACBECE6");

            entity.ToTable("ProofOfPayment");

            entity.Property(e => e.ContentType).HasMaxLength(100);
            entity.Property(e => e.FileName)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.FilePath)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.UploadedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Payment).WithMany(p => p.ProofOfPayments)
                .HasForeignKey(d => d.PaymentID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Proof_Payment");
        });

        modelBuilder.Entity<ReportCard>(entity =>
        {
            entity.HasKey(e => e.ReportCardID).HasName("PK__ReportCa__CBAAABBCF2781D3A");

            entity.ToTable("ReportCard");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.OverallAverage).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.PrincipalComment).HasMaxLength(2000);
            entity.Property(e => e.TeacherComment).HasMaxLength(2000);
            entity.Property(e => e.Term)
                .IsRequired()
                .HasMaxLength(10);

            entity.HasOne(d => d.Status).WithMany(p => p.ReportCards)
                .HasForeignKey(d => d.StatusID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ReportCard_Status");

            entity.HasOne(d => d.Student).WithMany(p => p.ReportCards)
                .HasForeignKey(d => d.StudentID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ReportCard_Student");
        });

        modelBuilder.Entity<ReportCardStatus>(entity =>
        {
            entity.HasKey(e => e.StatusID).HasName("PK__ReportCa__C8EE2043C33205D2");

            entity.ToTable("ReportCardStatus");

            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.DisplayName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<ReportCardSubject>(entity =>
        {
            entity.HasKey(e => e.ReportCardSubjectID).HasName("PK__ReportCa__BA2472754960876A");

            entity.ToTable("ReportCardSubject");

            entity.HasIndex(e => new { e.ReportCardID, e.SubjectID }, "UQ_ReportCardSubject").IsUnique();

            entity.Property(e => e.Letter).HasMaxLength(5);
            entity.Property(e => e.Mark).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Percentage).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TeacherComment).HasMaxLength(1000);

            entity.HasOne(d => d.ReportCard).WithMany(p => p.ReportCardSubjects)
                .HasForeignKey(d => d.ReportCardID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ReportCardSubject_ReportCard");

            entity.HasOne(d => d.Subject).WithMany(p => p.ReportCardSubjects)
                .HasForeignKey(d => d.SubjectID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ReportCardSubject_Subject");
        });

        modelBuilder.Entity<Staff>(entity =>
        {
            entity.HasKey(e => e.StaffID).HasName("PK__Staff__96D4AAF7F70A885D");

            entity.HasIndex(e => e.UserID, "IX_Staff_UserID");

            entity.HasIndex(e => e.UserID, "UQ_Staff_User").IsUnique();

            entity.Property(e => e.ContactNumber).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.User).WithOne(p => p.Staff)
                .HasForeignKey<Staff>(d => d.UserID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Staff_User");
        });

        modelBuilder.Entity<StaffSubject>(entity =>
        {
            entity.HasKey(e => e.StaffSubjectID).HasName("PK__StaffSub__18CB6ED870B74B46");

            entity.ToTable("StaffSubject");

            entity.HasIndex(e => e.GradeID, "IX_StaffSubject_Grade");

            entity.HasIndex(e => e.StaffID, "IX_StaffSubject_Staff");

            entity.HasIndex(e => e.SubjectID, "IX_StaffSubject_Subject");

            entity.Property(e => e.GroupName).HasMaxLength(20);

            entity.HasOne(d => d.Grade).WithMany(p => p.StaffSubjects)
                .HasForeignKey(d => d.GradeID)
                .HasConstraintName("FK_StaffSubject_Grade");

            entity.HasOne(d => d.Staff).WithMany(p => p.StaffSubjects)
                .HasForeignKey(d => d.StaffID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StaffSubject_Staff");

            entity.HasOne(d => d.Subject).WithMany(p => p.StaffSubjects)
                .HasForeignKey(d => d.SubjectID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StaffSubject_Subject");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentID).HasName("PK__Student__32C52A7953C0B109");

            entity.ToTable("Student");

            entity.HasIndex(e => e.ClassID, "IX_Student_ClassID");

            entity.HasIndex(e => e.IDNumber, "IX_Student_IDNumber");

            entity.HasIndex(e => e.UserID, "UQ_Student_User").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.EmergencyName).HasMaxLength(150);
            entity.Property(e => e.EmergencyPhone).HasMaxLength(20);
            entity.Property(e => e.Ethnicity).HasMaxLength(60);
            entity.Property(e => e.Gender).HasMaxLength(30);
            entity.Property(e => e.HomeLanguage).HasMaxLength(60);
            entity.Property(e => e.IDNumber).HasMaxLength(13);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MedicalAlert).HasMaxLength(500);
            entity.Property(e => e.StudentNumber)
                .HasMaxLength(6)
                .HasComputedColumnSql("('ST'+right('0000'+CONVERT([nvarchar](10),[StudentID]),(4)))", true);

            entity.HasOne(d => d.Class).WithMany(p => p.Students)
                .HasForeignKey(d => d.ClassID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Student_Class");

            entity.HasOne(d => d.User).WithOne(p => p.Student)
                .HasForeignKey<Student>(d => d.UserID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Student_User");
        });

        modelBuilder.Entity<StudentAddress>(entity =>
        {
            entity.HasKey(e => new { e.StudentID, e.AddressID });

            entity.ToTable("StudentAddress");

            entity.Property(e => e.IsPrimary).HasDefaultValue(true);

            entity.HasOne(d => d.Address).WithMany(p => p.StudentAddresses)
                .HasForeignKey(d => d.AddressID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentAddress_Address");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentAddresses)
                .HasForeignKey(d => d.StudentID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentAddress_Student");
        });

        modelBuilder.Entity<StudentConsent>(entity =>
        {
            entity.HasKey(e => e.ConsentID).HasName("PK__StudentC__374AB0A6023600A9");

            entity.ToTable("StudentConsent");

            entity.Property(e => e.IpAddress).HasMaxLength(50);
            entity.Property(e => e.Notes).HasMaxLength(500);

            entity.HasOne(d => d.ConsentType).WithMany(p => p.StudentConsents)
                .HasForeignKey(d => d.ConsentTypeID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentConsent_ConsentType");

            entity.HasOne(d => d.SignedByParent).WithMany(p => p.StudentConsents)
                .HasForeignKey(d => d.SignedByParentID)
                .HasConstraintName("FK_StudentConsent_Parent");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentConsents)
                .HasForeignKey(d => d.StudentID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentConsent_Student");
        });

        modelBuilder.Entity<StudentSubject>(entity =>
        {
            entity.HasKey(e => new { e.StudentID, e.SubjectID });

            entity.ToTable("StudentSubject");

            entity.Property(e => e.EnrolledOn).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.GroupName).HasMaxLength(20);

            entity.HasOne(d => d.Student).WithMany(p => p.StudentSubjects)
                .HasForeignKey(d => d.StudentID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentSubject_Student");

            entity.HasOne(d => d.Subject).WithMany(p => p.StudentSubjects)
                .HasForeignKey(d => d.SubjectID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentSubject_Subject");
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.SubjectID).HasName("PK__Subject__AC1BA388140A9D5D");

            entity.ToTable("Subject");

            entity.HasIndex(e => e.SubjectType, "IX_Subject_Type");

            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(150);
            entity.Property(e => e.SubjectType)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("Core");
        });

        modelBuilder.Entity<SupportNote>(entity =>
        {
            entity.HasKey(e => e.NoteID).HasName("PK__SupportN__EACE357FE527772D");

            entity.ToTable("SupportNote");

            entity.Property(e => e.Category).HasMaxLength(30);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Note)
                .IsRequired()
                .HasMaxLength(2000);
            entity.Property(e => e.Visibility)
                .IsRequired()
                .HasMaxLength(20)
                .HasDefaultValue("Staff");

            entity.HasOne(d => d.Staff).WithMany(p => p.SupportNotes)
                .HasForeignKey(d => d.StaffID)
                .HasConstraintName("FK_SupportNote_Staff");

            entity.HasOne(d => d.Student).WithMany(p => p.SupportNotes)
                .HasForeignKey(d => d.StudentID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupportNote_Student");
        });

        modelBuilder.Entity<TeacherComment>(entity =>
        {
            entity.HasKey(e => e.CommentID).HasName("PK__TeacherC__C3B4DFAA60FFAA37");

            entity.ToTable("TeacherComment");

            entity.Property(e => e.Comment)
                .IsRequired()
                .HasMaxLength(2000);
            entity.Property(e => e.CommentDate).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Staff).WithMany(p => p.TeacherComments)
                .HasForeignKey(d => d.StaffID)
                .HasConstraintName("FK_TeacherComment_Staff");

            entity.HasOne(d => d.Student).WithMany(p => p.TeacherComments)
                .HasForeignKey(d => d.StudentID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TeacherComment_Student");
        });

        modelBuilder.Entity<Timetable>(entity =>
        {
            entity.HasKey(e => e.TimetableID).HasName("PK__Timetabl__68413F40D9C1387F");
            entity.ToTable("Timetable");
            entity.HasIndex(e => new { e.GradeID, e.DayOfWeek, e.Period }, "UQ_Timetable_Slot").IsUnique();
            entity.HasOne(d => d.Grade).WithMany(p => p.Timetables)
                .HasForeignKey(d => d.GradeID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Timetable_Grade");
            entity.HasOne(d => d.Staff).WithMany(p => p.Timetables)
                .HasForeignKey(d => d.StaffID)
                .HasConstraintName("FK_Timetable_Staff");
            entity.HasOne(d => d.Subject).WithMany(p => p.Timetables)
                .HasForeignKey(d => d.SubjectID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Timetable_Subject");
            entity.HasOne(d => d.Location).WithMany(p => p.Timetables)
                .HasForeignKey(d => d.LocationID)
                .HasConstraintName("FK_Timetable_Location");
        });

        modelBuilder.Entity<WellnessCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryID).HasName("PK__Wellness__19093A2B80282C38");

            entity.ToTable("WellnessCategory");

            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.DisplayName)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<WellnessCheckin>(entity =>
        {
            entity.HasKey(e => e.CheckinID).HasName("PK__Wellness__F3C85D51D730E702");

            entity.ToTable("WellnessCheckin");

            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.RecordedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Category).WithMany(p => p.WellnessCheckins)
                .HasForeignKey(d => d.CategoryID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Wellness_Category");

            entity.HasOne(d => d.Student).WithMany(p => p.WellnessCheckins)
                .HasForeignKey(d => d.StudentID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Wellness_Student");
        });

        modelBuilder.Entity<vw_InvoiceSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_InvoiceSummary");

            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.AmountPaid).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Balance).HasColumnType("decimal(11, 2)");
            entity.Property(e => e.FeeTypeName)
                .IsRequired()
                .HasMaxLength(60);
            entity.Property(e => e.GradeName)
                .IsRequired()
                .HasMaxLength(41);
            entity.Property(e => e.InvoiceNumber)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.StatusCode)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(e => e.StatusName)
                .IsRequired()
                .HasMaxLength(40);
            entity.Property(e => e.StudentName)
                .IsRequired()
                .HasMaxLength(301);
            entity.Property(e => e.Term).HasMaxLength(20);
        });

        modelBuilder.Entity<vw_ReportCardSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_ReportCardSummary");

            entity.Property(e => e.GradeName)
                .IsRequired()
                .HasMaxLength(41);
            entity.Property(e => e.OverallAverage).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.StatusCode)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.StatusName)
                .IsRequired()
                .HasMaxLength(60);
            entity.Property(e => e.StudentName)
                .IsRequired()
                .HasMaxLength(301);
            entity.Property(e => e.Term)
                .IsRequired()
                .HasMaxLength(20);
        });

        modelBuilder.Entity<vw_StudentAttendanceRate>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_StudentAttendanceRate");

            entity.Property(e => e.AttendanceRate).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.StudentName)
                .IsRequired()
                .HasMaxLength(301);
        });

        modelBuilder.Entity<vw_StudentBalance>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_StudentBalance");

            entity.Property(e => e.GradeName)
                .IsRequired()
                .HasMaxLength(41);
            entity.Property(e => e.OutstandingBalance).HasColumnType("decimal(38, 2)");
            entity.Property(e => e.StudentName)
                .IsRequired()
                .HasMaxLength(301);
            entity.Property(e => e.TotalInvoiced).HasColumnType("decimal(38, 2)");
            entity.Property(e => e.TotalPaid).HasColumnType("decimal(38, 2)");
        });

        modelBuilder.Entity<vw_StudentConsentCurrent>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_StudentConsentCurrent");

            entity.Property(e => e.ConsentCode)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.ConsentName)
                .IsRequired()
                .HasMaxLength(80);
        });

        modelBuilder.Entity<vw_StudentPendingConsent>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_StudentPendingConsents");

            entity.Property(e => e.ConsentCode)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.ConsentName)
                .IsRequired()
                .HasMaxLength(80);
        });

        modelBuilder.Entity<vw_StudentWellnessSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_StudentWellnessSummary");

            entity.Property(e => e.StudentName)
                .IsRequired()
                .HasMaxLength(301);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
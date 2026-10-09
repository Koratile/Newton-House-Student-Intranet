#nullable disable
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Core.Data;

public partial class DBContext(DbContextOptions<DBContext> options) : DbContext(options)
{
    public virtual DbSet<Assessment> Assessments { get; set; }
    public virtual DbSet<AssessmentResult> AssessmentResults { get; set; }
    public virtual DbSet<AttendanceRecord> AttendanceRecords { get; set; }
    public virtual DbSet<Form> Forms { get; set; }
    public virtual DbSet<Grade> Grades { get; set; }
    public virtual DbSet<Homework> Homeworks { get; set; }
    public virtual DbSet<Location> Locations { get; set; }
    public virtual DbSet<Media> Media { get; set; }
    public virtual DbSet<Notice> Notices { get; set; }
    public virtual DbSet<Parent> Parents { get; set; }
    public virtual DbSet<SignedForm> SignedForms { get; set; }
    public virtual DbSet<Staff> Staff { get; set; }
    public virtual DbSet<Student> Students { get; set; }
    public virtual DbSet<Subject> Subjects { get; set; }
    public virtual DbSet<SubjectStaff> SubjectStaffs { get; set; }
    public virtual DbSet<TeacherComment> TeacherComments { get; set; }
    public virtual DbSet<Timetable> Timetables { get; set; }
    public virtual DbSet<User> Users { get; set; }
    public virtual DbSet<vw_StudentAttendanceRate> vw_StudentAttendanceRates { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Assessment>(entity =>
        {
            entity.HasKey(e => e.AssessmentID).HasName("PK__Assessme__3D2BF83E84D1EAC2");
            entity.ToTable("Assessment");

            entity.Property(e => e.AssessmentName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.AssessmentStatus).HasMaxLength(20);
            entity.Property(e => e.AssessmentType).IsRequired().HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Assessment_CreatedAt");
            entity.Property(e => e.TotalMarks).HasDefaultValue(100m, "DF_Assessment_TotalMarks").HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.CreatedByStaff).WithMany(p => p.Assessments)
                .HasForeignKey(d => d.CreatedByStaffID).OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Assessment_Staff");

            entity.HasOne(d => d.Grade).WithMany(p => p.Assessments)
                .HasForeignKey(d => d.GradeID).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Assessment_Grade");

            entity.HasOne(d => d.Subject).WithMany(p => p.Assessments)
                .HasForeignKey(d => d.SubjectID)
                .HasConstraintName("FK_Assessment_Subject");
        });

        modelBuilder.Entity<AssessmentResult>(entity =>
        {
            entity.HasKey(e => e.ResultID).HasName("PK__Assessme__97690228DBB91DDD");
            entity.ToTable("AssessmentResult");
            entity.HasIndex(e => new { e.AssessmentID, e.StudentID }, "UQ_Result_AssessmentStudent").IsUnique();

            entity.Property(e => e.Mark).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.RecordedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Result_RecordedAt");

            entity.HasOne(d => d.Assessment).WithMany(p => p.AssessmentResults)
                .HasForeignKey(d => d.AssessmentID)
                .HasConstraintName("FK_Result_Assessment");

            entity.HasOne(d => d.Student).WithMany(p => p.AssessmentResults)
                .HasForeignKey(d => d.StudentID)
                .HasConstraintName("FK_Result_Student");
        });

        modelBuilder.Entity<AttendanceRecord>(entity =>
        {
            entity.HasKey(e => e.AttendanceID).HasName("PK__Attendan__8B69263CED18EE46");
            entity.ToTable("AttendanceRecord");
            entity.HasIndex(e => new { e.StudentID, e.AttendanceDate }, "UQ_Attendance_StudentDate").IsUnique();

            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20);

            entity.HasOne(d => d.RecordedByStaff).WithMany(p => p.AttendanceRecords)
                .HasForeignKey(d => d.RecordedByStaffID).OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Attendance_Staff");

            entity.HasOne(d => d.Student).WithMany(p => p.AttendanceRecords)
                .HasForeignKey(d => d.StudentID)
                .HasConstraintName("FK_Attendance_Student");
        });

        modelBuilder.Entity<Form>(entity =>
        {
            entity.HasKey(e => e.FormID).HasName("PK__Form__FB05B7BDE00FF87D");
            entity.ToTable("Form");

            entity.Property(e => e.DigitalForm).IsRequired().HasMaxLength(200);
            entity.Property(e => e.FormType).IsRequired().HasMaxLength(20);
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.GradeID).HasName("PK__Grade__54F87A375E6DF092");
            entity.ToTable("Grade");
            entity.HasIndex(e => new { e.GradeLevel, e.ClassSymbol }, "UQ_Grade_LevelSymbol").IsUnique();

            entity.Property(e => e.ClassSymbol).HasMaxLength(10);

            entity.HasOne(d => d.ClassTeacherStaff).WithMany(p => p.Grades)
                .HasForeignKey(d => d.ClassTeacherStaffID).OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Grade_ClassTeacher");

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
                    });
        });

        modelBuilder.Entity<Homework>(entity =>
        {
            entity.HasKey(e => e.HomeworkID).HasName("PK__Homework__FDE46A921F5F7A94");
            entity.ToTable("Homework");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Homework_CreatedAt");
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);

            entity.HasOne(d => d.AssignedByStaff).WithMany(p => p.Homeworks)
                .HasForeignKey(d => d.AssignedByStaffID).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Homework_Staff");

            entity.HasOne(d => d.Grade).WithMany(p => p.Homeworks)
                .HasForeignKey(d => d.GradeID)
                .HasConstraintName("FK_Homework_Grade");

            entity.HasOne(d => d.Subject).WithMany(p => p.Homeworks)
                .HasForeignKey(d => d.SubjectID)
                .HasConstraintName("FK_Homework_Subject");
        });

        modelBuilder.Entity<Location>(entity =>
        {
            entity.HasKey(e => e.LocationID).HasName("PK__Location__E7FEA4779F5677C5");
            entity.ToTable("Location");

            entity.Property(e => e.LocationName).IsRequired().HasMaxLength(150);
            entity.Property(e => e.LocationType).HasMaxLength(50);
            entity.Property(e => e.MapURL).HasMaxLength(500);
        });

        modelBuilder.Entity<Media>(entity =>
        {
            entity.HasKey(e => e.MediaID).HasName("PK__Media__B2C2B5AFDE42FC14");

            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.FileURL).IsRequired().HasMaxLength(500);
            entity.Property(e => e.MediaType).IsRequired().HasMaxLength(20);
            entity.Property(e => e.UploadedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Media_UploadedAt");

            entity.HasOne(d => d.Grade).WithMany(p => p.Media)
                .HasForeignKey(d => d.GradeID).OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Media_Grade");

            entity.HasOne(d => d.UploadedByStaff).WithMany(p => p.Media)
                .HasForeignKey(d => d.UploadedByStaffID).OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Media_Staff");
        });

        modelBuilder.Entity<Notice>(entity =>
        {
            entity.HasKey(e => e.NoticeID).HasName("PK__Notice__CE83CB85529F5CE0");
            entity.ToTable("Notice");

            entity.Property(e => e.DatePosted).HasDefaultValueSql("(sysutcdatetime())", "DF_Notice_DatePosted");
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.NoticeName).IsRequired().HasMaxLength(150);
            entity.Property(e => e.NoticeType).IsRequired().HasMaxLength(20);

            entity.HasOne(d => d.Staff).WithMany(p => p.Notices)
                .HasForeignKey(d => d.StaffID).OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Notice_Staff");
        });

        modelBuilder.Entity<Parent>(entity =>
        {
            entity.HasKey(e => e.ParentID).HasName("PK__Parent__D339510FF03751DF");
            entity.ToTable("Parent");
            entity.HasIndex(e => e.UserID, "UQ_Parent_UserID").IsUnique();

            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.ContactNumber).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Parent_CreatedAt");
            entity.Property(e => e.Relationship).IsRequired().HasMaxLength(20);

            entity.HasOne(d => d.User).WithOne(p => p.Parent)
                .HasForeignKey<Parent>(d => d.UserID).OnDelete(DeleteBehavior.ClientSetNull)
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
                    });
        });

        modelBuilder.Entity<SignedForm>(entity =>
        {
            entity.HasKey(e => e.SignedFormID).HasName("PK__SignedFo__74282BEAF6A0238F");
            entity.ToTable("SignedForm");
            entity.HasIndex(e => new { e.FormID, e.StudentID, e.ParentID }, "UQ_SignedForm_FormStudentParent").IsUnique();

            entity.Property(e => e.FileReference).HasColumnType("nvarchar(max)");
            entity.Property(e => e.SignedDate).HasDefaultValueSql("(sysutcdatetime())", "DF_SignedForm_SignedDate");

            entity.HasOne(d => d.Form).WithMany(p => p.SignedForms)
                .HasForeignKey(d => d.FormID)
                .HasConstraintName("FK_SignedForm_Form");

            entity.HasOne(d => d.Parent).WithMany(p => p.SignedForms)
                .HasForeignKey(d => d.ParentID).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SignedForm_Parent");

            entity.HasOne(d => d.Student).WithMany(p => p.SignedForms)
                .HasForeignKey(d => d.StudentID)
                .HasConstraintName("FK_SignedForm_Student");
        });

        modelBuilder.Entity<Staff>(entity =>
        {
            entity.HasKey(e => e.StaffID).HasName("PK__Staff__96D4AAF798B819A8");
            entity.HasIndex(e => e.UserID, "UQ_Staff_UserID").IsUnique();

            entity.Property(e => e.ContactNumber).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Staff_CreatedAt");
            entity.Property(e => e.JobRole).IsRequired().HasMaxLength(20);

            entity.HasOne(d => d.User).WithOne(p => p.Staff)
                .HasForeignKey<Staff>(d => d.UserID).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Staff_User");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentID).HasName("PK__Student__32C52A799A488FAA");
            entity.ToTable("Student");
            entity.HasIndex(e => e.UserID, "UQ_Student_UserID").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Student_CreatedAt");

            entity.HasOne(d => d.Grade).WithMany(p => p.Students)
                .HasForeignKey(d => d.GradeID).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Student_Grade");

            entity.HasOne(d => d.User).WithOne(p => p.Student)
                .HasForeignKey<Student>(d => d.UserID).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Student_User");
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.SubjectID).HasName("PK__Subject__AC1BA3885E48B746");
            entity.ToTable("Subject");

            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.SubjectType).IsRequired().HasMaxLength(20);
        });

        modelBuilder.Entity<SubjectStaff>(entity =>
        {
            entity.HasKey(e => new { e.SubjectID, e.StaffID, e.GradeID });
            entity.ToTable("SubjectStaff");

            entity.HasOne(d => d.Grade).WithMany(p => p.SubjectStaffs)
                .HasForeignKey(d => d.GradeID)
                .HasConstraintName("FK_SubjectStaff_Grade");

            entity.HasOne(d => d.Staff).WithMany(p => p.SubjectStaffs)
                .HasForeignKey(d => d.StaffID)
                .HasConstraintName("FK_SubjectStaff_Staff");

            entity.HasOne(d => d.Subject).WithMany(p => p.SubjectStaffs)
                .HasForeignKey(d => d.SubjectID)
                .HasConstraintName("FK_SubjectStaff_Subject");
        });

        modelBuilder.Entity<TeacherComment>(entity =>
        {
            entity.HasKey(e => e.CommentID).HasName("PK__TeacherC__C3B4DFAA8B1ED337");
            entity.ToTable("TeacherComment");

            entity.Property(e => e.CommentText).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Comment_CreatedAt");

            entity.HasOne(d => d.Staff).WithMany(p => p.TeacherComments)
                .HasForeignKey(d => d.StaffID).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Comment_Staff");

            entity.HasOne(d => d.Student).WithMany(p => p.TeacherComments)
                .HasForeignKey(d => d.StudentID)
                .HasConstraintName("FK_Comment_Student");
        });

        modelBuilder.Entity<Timetable>(entity =>
        {
            entity.HasKey(e => e.TimetableID).HasName("PK__Timetabl__68413F40F8271339");
            entity.ToTable("Timetable");
            entity.HasIndex(e => new { e.GradeID, e.DayOfWeek, e.Period }, "UQ_Timetable_GradeSlot").IsUnique();
            entity.HasIndex(e => new { e.LocationID, e.DayOfWeek, e.Period }, "UQ_Timetable_LocationSlot").IsUnique();
            entity.HasIndex(e => new { e.StaffID, e.DayOfWeek, e.Period }, "UQ_Timetable_StaffSlot").IsUnique();

            entity.HasOne(d => d.Grade).WithMany(p => p.Timetables)
                .HasForeignKey(d => d.GradeID)
                .HasConstraintName("FK_Timetable_Grade");

            entity.HasOne(d => d.Location).WithMany(p => p.Timetables)
                .HasForeignKey(d => d.LocationID).OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Timetable_Location");

            entity.HasOne(d => d.Staff).WithMany(p => p.Timetables)
                .HasForeignKey(d => d.StaffID)
                .HasConstraintName("FK_Timetable_Staff");

            entity.HasOne(d => d.Subject).WithMany(p => p.Timetables)
                .HasForeignKey(d => d.SubjectID)
                .HasConstraintName("FK_Timetable_Subject");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserID).HasName("PK__User__1788CCAC3D6FC509");
            entity.ToTable("User");
            entity.HasIndex(e => e.Email, "UQ_User_Email").IsUnique();
            entity.HasIndex(e => e.Username, "UQ_User_Username").IsUnique();

            entity.Property(e => e.DateCreated).HasDefaultValueSql("(sysutcdatetime())", "DF_User_DateCreated");
            entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Firstname).IsRequired().HasMaxLength(150);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_User_IsActive");
            entity.Property(e => e.Lastname).IsRequired().HasMaxLength(150);
            entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(255);
            entity.Property(e => e.UserRole).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<vw_StudentAttendanceRate>(entity =>
        {
            entity.HasNoKey().ToView("vw_StudentAttendanceRate");
            entity.Property(e => e.AttendanceRate).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.StudentName).IsRequired().HasMaxLength(301);
        });

        // All enum properties are stored as their string names in the database,
        // EXCEPT the ones listed below which map to int columns.
        var intBackedEnums = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "DayOfWeek",
            "Period"
        };

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                var clrType = Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType;
                if (!clrType.IsEnum) continue;

                if (intBackedEnums.Contains(property.Name)) continue;

                property.SetProviderClrType(typeof(string));
                property.SetMaxLength(20);
            }
        }

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
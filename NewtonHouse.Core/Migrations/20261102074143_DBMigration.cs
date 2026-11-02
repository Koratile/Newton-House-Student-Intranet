using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NewtonHouse.Core.Migrations
{
    /// <inheritdoc />
    public partial class DBMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppUser",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Firstname = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Lastname = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(301)", maxLength: 301, nullable: false, computedColumnSql: "(([Firstname]+N' ')+[Lastname])", stored: true),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    UserRole = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_AppUser_IsActive"),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_AppUser_DateCreated"),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppUser", x => x.UserID);
                });

            migrationBuilder.CreateTable(
                name: "AssessmentStatus",
                columns: table => new
                {
                    AssessmentStatusID = table.Column<byte>(type: "tinyint", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    SortOrder = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssessmentStatus", x => x.AssessmentStatusID);
                });

            migrationBuilder.CreateTable(
                name: "AssessmentType",
                columns: table => new
                {
                    AssessmentTypeID = table.Column<byte>(type: "tinyint", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    SortOrder = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssessmentType", x => x.AssessmentTypeID);
                });

            migrationBuilder.CreateTable(
                name: "AttendanceStatus",
                columns: table => new
                {
                    StatusID = table.Column<byte>(type: "tinyint", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    IsPresent = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttendanceStatus", x => x.StatusID);
                });

            migrationBuilder.CreateTable(
                name: "ConsentType",
                columns: table => new
                {
                    ConsentTypeID = table.Column<byte>(type: "tinyint", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_ConsentType_IsRequired"),
                    Version = table.Column<int>(type: "int", nullable: false, defaultValue: 1)
                        .Annotation("Relational:DefaultConstraintName", "DF_ConsentType_Version"),
                    SortOrder = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsentType", x => x.ConsentTypeID);
                });

            migrationBuilder.CreateTable(
                name: "FeeType",
                columns: table => new
                {
                    FeeTypeID = table.Column<byte>(type: "tinyint", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    IsRecurring = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeType", x => x.FeeTypeID);
                });

            migrationBuilder.CreateTable(
                name: "Location",
                columns: table => new
                {
                    LocationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    LocationType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    MapURL = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Location", x => x.LocationID);
                });

            migrationBuilder.CreateTable(
                name: "PaymentMethod",
                columns: table => new
                {
                    MethodID = table.Column<byte>(type: "tinyint", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    SortOrder = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentMethod", x => x.MethodID);
                });

            migrationBuilder.CreateTable(
                name: "PaymentStatus",
                columns: table => new
                {
                    StatusID = table.Column<byte>(type: "tinyint", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    SortOrder = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentStatus", x => x.StatusID);
                });

            migrationBuilder.CreateTable(
                name: "ReportCardStatus",
                columns: table => new
                {
                    StatusID = table.Column<byte>(type: "tinyint", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    SortOrder = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportCardStatus", x => x.StatusID);
                });

            migrationBuilder.CreateTable(
                name: "Subject",
                columns: table => new
                {
                    SubjectID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SubjectType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subject", x => x.SubjectID);
                });

            migrationBuilder.CreateTable(
                name: "WellnessCategory",
                columns: table => new
                {
                    CategoryID = table.Column<byte>(type: "tinyint", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    SortOrder = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WellnessCategory", x => x.CategoryID);
                });

            migrationBuilder.CreateTable(
                name: "AuditLog",
                columns: table => new
                {
                    AuditID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TableName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RowID = table.Column<int>(type: "int", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ChangedBy = table.Column<int>(type: "int", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_AuditLog_ChangedAt"),
                    OldValues = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewValues = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLog", x => x.AuditID);
                    table.ForeignKey(
                        name: "FK_AuditLog_User",
                        column: x => x.ChangedBy,
                        principalTable: "AppUser",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "Parent",
                columns: table => new
                {
                    ParentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    Relationship = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ContactNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_Parent_CreatedAt"),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Parent_IsActive"),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IDNumber = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Ethnicity = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    HomeLanguage = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parent", x => x.ParentID);
                    table.ForeignKey(
                        name: "FK_Parent_User",
                        column: x => x.UserID,
                        principalTable: "AppUser",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "Staff",
                columns: table => new
                {
                    StaffID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    ContactNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_Staff_CreatedAt"),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Staff_IsActive"),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Staff", x => x.StaffID);
                    table.ForeignKey(
                        name: "FK_Staff_User",
                        column: x => x.UserID,
                        principalTable: "AppUser",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "ParentAddress",
                columns: table => new
                {
                    AddressID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentID = table.Column<int>(type: "int", nullable: false),
                    AddressType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Line1 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Line2 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Suburb = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Province = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PostalCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Country = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "South Africa")
                        .Annotation("Relational:DefaultConstraintName", "DF_ParentAddress_Country"),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParentAddress", x => x.AddressID);
                    table.ForeignKey(
                        name: "FK_ParentAddress_Parent",
                        column: x => x.ParentID,
                        principalTable: "Parent",
                        principalColumn: "ParentID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CalendarEvent",
                columns: table => new
                {
                    EventID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Subtitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Color = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    IsPublic = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Location = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CreatedByStaffID = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalendarEvent", x => x.EventID);
                    table.ForeignKey(
                        name: "FK_CalendarEvent_Staff",
                        column: x => x.CreatedByStaffID,
                        principalTable: "Staff",
                        principalColumn: "StaffID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Grade",
                columns: table => new
                {
                    GradeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GradeLevel = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ClassSymbol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ClassTeacherStaffID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grade", x => x.GradeID);
                    table.ForeignKey(
                        name: "FK_Grade_ClassTeacher",
                        column: x => x.ClassTeacherStaffID,
                        principalTable: "Staff",
                        principalColumn: "StaffID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Notice",
                columns: table => new
                {
                    NoticeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NoticeName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    NoticeType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    StaffID = table.Column<int>(type: "int", nullable: true),
                    DatePosted = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_Notice_DatePosted"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsPinned = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notice", x => x.NoticeID);
                    table.ForeignKey(
                        name: "FK_Notice_Staff",
                        column: x => x.StaffID,
                        principalTable: "Staff",
                        principalColumn: "StaffID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Assessment",
                columns: table => new
                {
                    AssessmentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssessmentName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AssessmentTypeID = table.Column<byte>(type: "tinyint", nullable: false),
                    AssessmentStatusID = table.Column<byte>(type: "tinyint", nullable: false, defaultValue: (byte)1)
                        .Annotation("Relational:DefaultConstraintName", "DF_Assessment_Status"),
                    AssessmentDate = table.Column<DateOnly>(type: "date", nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: true),
                    TotalMarks = table.Column<decimal>(type: "decimal(5,2)", nullable: false, defaultValue: 100m)
                        .Annotation("Relational:DefaultConstraintName", "DF_Assessment_TotalMarks"),
                    GradeID = table.Column<int>(type: "int", nullable: false),
                    SubjectID = table.Column<int>(type: "int", nullable: false),
                    CreatedByStaffID = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_Assessment_CreatedAt"),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assessment", x => x.AssessmentID);
                    table.ForeignKey(
                        name: "FK_Assessment_Grade",
                        column: x => x.GradeID,
                        principalTable: "Grade",
                        principalColumn: "GradeID");
                    table.ForeignKey(
                        name: "FK_Assessment_Staff",
                        column: x => x.CreatedByStaffID,
                        principalTable: "Staff",
                        principalColumn: "StaffID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Assessment_Status",
                        column: x => x.AssessmentStatusID,
                        principalTable: "AssessmentStatus",
                        principalColumn: "AssessmentStatusID");
                    table.ForeignKey(
                        name: "FK_Assessment_Subject",
                        column: x => x.SubjectID,
                        principalTable: "Subject",
                        principalColumn: "SubjectID");
                    table.ForeignKey(
                        name: "FK_Assessment_Type",
                        column: x => x.AssessmentTypeID,
                        principalTable: "AssessmentType",
                        principalColumn: "AssessmentTypeID");
                });

            migrationBuilder.CreateTable(
                name: "GradeSubject",
                columns: table => new
                {
                    GradeID = table.Column<int>(type: "int", nullable: false),
                    SubjectID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GradeSubject", x => new { x.GradeID, x.SubjectID });
                    table.ForeignKey(
                        name: "FK_GradeSubject_Grade",
                        column: x => x.GradeID,
                        principalTable: "Grade",
                        principalColumn: "GradeID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GradeSubject_Subject",
                        column: x => x.SubjectID,
                        principalTable: "Subject",
                        principalColumn: "SubjectID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Homework",
                columns: table => new
                {
                    HomeworkID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    GradeID = table.Column<int>(type: "int", nullable: false),
                    SubjectID = table.Column<int>(type: "int", nullable: false),
                    AssignedByStaffID = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_Homework_CreatedAt"),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Homework", x => x.HomeworkID);
                    table.ForeignKey(
                        name: "FK_Homework_Grade",
                        column: x => x.GradeID,
                        principalTable: "Grade",
                        principalColumn: "GradeID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Homework_Staff",
                        column: x => x.AssignedByStaffID,
                        principalTable: "Staff",
                        principalColumn: "StaffID");
                    table.ForeignKey(
                        name: "FK_Homework_Subject",
                        column: x => x.SubjectID,
                        principalTable: "Subject",
                        principalColumn: "SubjectID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Media",
                columns: table => new
                {
                    MediaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileURL = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MediaType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    GradeID = table.Column<int>(type: "int", nullable: true),
                    UploadedByStaffID = table.Column<int>(type: "int", nullable: true),
                    EventDate = table.Column<DateOnly>(type: "date", nullable: true),
                    UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_Media_UploadedAt")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Media", x => x.MediaID);
                    table.ForeignKey(
                        name: "FK_Media_Grade",
                        column: x => x.GradeID,
                        principalTable: "Grade",
                        principalColumn: "GradeID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Media_Staff",
                        column: x => x.UploadedByStaffID,
                        principalTable: "Staff",
                        principalColumn: "StaffID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "StaffSubject",
                columns: table => new
                {
                    StaffSubjectID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StaffID = table.Column<int>(type: "int", nullable: false),
                    SubjectID = table.Column<int>(type: "int", nullable: false),
                    GradeID = table.Column<int>(type: "int", nullable: true),
                    IsHOD = table.Column<bool>(type: "bit", nullable: false),
                    GroupName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffSubject", x => x.StaffSubjectID);
                    table.ForeignKey(
                        name: "FK_StaffSubject_Grade",
                        column: x => x.GradeID,
                        principalTable: "Grade",
                        principalColumn: "GradeID");
                    table.ForeignKey(
                        name: "FK_StaffSubject_Staff",
                        column: x => x.StaffID,
                        principalTable: "Staff",
                        principalColumn: "StaffID");
                    table.ForeignKey(
                        name: "FK_StaffSubject_Subject",
                        column: x => x.SubjectID,
                        principalTable: "Subject",
                        principalColumn: "SubjectID");
                });

            migrationBuilder.CreateTable(
                name: "Student",
                columns: table => new
                {
                    StudentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    GradeID = table.Column<int>(type: "int", nullable: false),
                    DOB = table.Column<DateOnly>(type: "date", nullable: false),
                    EnrolmentDate = table.Column<DateOnly>(type: "date", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_Student_CreatedAt"),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                        .Annotation("Relational:DefaultConstraintName", "DF_Student_IsActive"),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MedicalAlert = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EmergencyName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    EmergencyPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    WellnessFlag = table.Column<bool>(type: "bit", nullable: false),
                    IDNumber = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Ethnicity = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    HomeLanguage = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Student", x => x.StudentID);
                    table.ForeignKey(
                        name: "FK_Student_Grade",
                        column: x => x.GradeID,
                        principalTable: "Grade",
                        principalColumn: "GradeID");
                    table.ForeignKey(
                        name: "FK_Student_User",
                        column: x => x.UserID,
                        principalTable: "AppUser",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "Timetable",
                columns: table => new
                {
                    TimetableID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GradeID = table.Column<int>(type: "int", nullable: false),
                    SubjectID = table.Column<int>(type: "int", nullable: false),
                    StaffID = table.Column<int>(type: "int", nullable: false),
                    LocationID = table.Column<int>(type: "int", nullable: true),
                    DayOfWeek = table.Column<byte>(type: "tinyint", nullable: false),
                    Period = table.Column<byte>(type: "tinyint", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    GroupName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Timetable", x => x.TimetableID);
                    table.ForeignKey(
                        name: "FK_Timetable_Grade",
                        column: x => x.GradeID,
                        principalTable: "Grade",
                        principalColumn: "GradeID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Timetable_Location",
                        column: x => x.LocationID,
                        principalTable: "Location",
                        principalColumn: "LocationID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Timetable_Staff",
                        column: x => x.StaffID,
                        principalTable: "Staff",
                        principalColumn: "StaffID");
                    table.ForeignKey(
                        name: "FK_Timetable_Subject",
                        column: x => x.SubjectID,
                        principalTable: "Subject",
                        principalColumn: "SubjectID");
                });

            migrationBuilder.CreateTable(
                name: "AssessmentResult",
                columns: table => new
                {
                    ResultID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssessmentID = table.Column<int>(type: "int", nullable: false),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    Mark = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    RecordedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_Result_RecordedAt")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssessmentResult", x => x.ResultID);
                    table.ForeignKey(
                        name: "FK_Result_Assessment",
                        column: x => x.AssessmentID,
                        principalTable: "Assessment",
                        principalColumn: "AssessmentID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Result_Student",
                        column: x => x.StudentID,
                        principalTable: "Student",
                        principalColumn: "StudentID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AttendanceRecord",
                columns: table => new
                {
                    AttendanceID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    AttendanceDate = table.Column<DateOnly>(type: "date", nullable: false),
                    StatusID = table.Column<byte>(type: "tinyint", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RecordedByStaffID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attendance", x => x.AttendanceID);
                    table.ForeignKey(
                        name: "FK_Attendance_Staff",
                        column: x => x.RecordedByStaffID,
                        principalTable: "Staff",
                        principalColumn: "StaffID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Attendance_Status",
                        column: x => x.StatusID,
                        principalTable: "AttendanceStatus",
                        principalColumn: "StatusID");
                    table.ForeignKey(
                        name: "FK_Attendance_Student",
                        column: x => x.StudentID,
                        principalTable: "Student",
                        principalColumn: "StudentID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Incident",
                columns: table => new
                {
                    IncidentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    CategoryID = table.Column<byte>(type: "tinyint", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Severity = table.Column<byte>(type: "tinyint", nullable: false),
                    ReportedByStaffID = table.Column<int>(type: "int", nullable: true),
                    OccurredAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "Open"),
                    Resolution = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Incident", x => x.IncidentID);
                    table.ForeignKey(
                        name: "FK_Incident_Category",
                        column: x => x.CategoryID,
                        principalTable: "WellnessCategory",
                        principalColumn: "CategoryID");
                    table.ForeignKey(
                        name: "FK_Incident_Staff",
                        column: x => x.ReportedByStaffID,
                        principalTable: "Staff",
                        principalColumn: "StaffID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Incident_Student",
                        column: x => x.StudentID,
                        principalTable: "Student",
                        principalColumn: "StudentID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Invoice",
                columns: table => new
                {
                    InvoiceID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvoiceNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    FeeTypeID = table.Column<byte>(type: "tinyint", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    AmountPaid = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    IssueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    AcademicYear = table.Column<short>(type: "smallint", nullable: false),
                    Term = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    StatusID = table.Column<byte>(type: "tinyint", nullable: false, defaultValue: (byte)1)
                        .Annotation("Relational:DefaultConstraintName", "DF_Invoice_Status"),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_Invoice_CreatedAt"),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invoice", x => x.InvoiceID);
                    table.ForeignKey(
                        name: "FK_Invoice_FeeType",
                        column: x => x.FeeTypeID,
                        principalTable: "FeeType",
                        principalColumn: "FeeTypeID");
                    table.ForeignKey(
                        name: "FK_Invoice_Status",
                        column: x => x.StatusID,
                        principalTable: "PaymentStatus",
                        principalColumn: "StatusID");
                    table.ForeignKey(
                        name: "FK_Invoice_Student",
                        column: x => x.StudentID,
                        principalTable: "Student",
                        principalColumn: "StudentID");
                });

            migrationBuilder.CreateTable(
                name: "ParentStudent",
                columns: table => new
                {
                    ParentID = table.Column<int>(type: "int", nullable: false),
                    StudentID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParentStudent", x => new { x.ParentID, x.StudentID });
                    table.ForeignKey(
                        name: "FK_ParentStudent_Parent",
                        column: x => x.ParentID,
                        principalTable: "Parent",
                        principalColumn: "ParentID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ParentStudent_Student",
                        column: x => x.StudentID,
                        principalTable: "Student",
                        principalColumn: "StudentID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReportCard",
                columns: table => new
                {
                    ReportCardID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    Term = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AcademicYear = table.Column<short>(type: "smallint", nullable: false),
                    StatusID = table.Column<byte>(type: "tinyint", nullable: false, defaultValue: (byte)1),
                    OverallAverage = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    OverallPosition = table.Column<int>(type: "int", nullable: true),
                    ClassSize = table.Column<int>(type: "int", nullable: true),
                    TeacherComment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PrincipalComment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PublishedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())"),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportCard", x => x.ReportCardID);
                    table.ForeignKey(
                        name: "FK_ReportCard_Status",
                        column: x => x.StatusID,
                        principalTable: "ReportCardStatus",
                        principalColumn: "StatusID");
                    table.ForeignKey(
                        name: "FK_ReportCard_Student",
                        column: x => x.StudentID,
                        principalTable: "Student",
                        principalColumn: "StudentID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentAddress",
                columns: table => new
                {
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    AddressID = table.Column<int>(type: "int", nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                        .Annotation("Relational:DefaultConstraintName", "DF_StudentAddress_IsPrimary")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentAddress", x => new { x.StudentID, x.AddressID });
                    table.ForeignKey(
                        name: "FK_StudentAddress_ParentAddress",
                        column: x => x.AddressID,
                        principalTable: "ParentAddress",
                        principalColumn: "AddressID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentAddress_Student",
                        column: x => x.StudentID,
                        principalTable: "Student",
                        principalColumn: "StudentID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentConsent",
                columns: table => new
                {
                    ConsentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    ConsentTypeID = table.Column<byte>(type: "tinyint", nullable: false),
                    ConsentVersion = table.Column<int>(type: "int", nullable: false, defaultValue: 1)
                        .Annotation("Relational:DefaultConstraintName", "DF_StudentConsent_Version"),
                    SignedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_StudentConsent_SignedAt"),
                    SignedByParentID = table.Column<int>(type: "int", nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RevokedReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SignedYear = table.Column<int>(type: "int", nullable: true, computedColumnSql: "(datepart(year,[SignedAt]))", stored: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentConsent", x => x.ConsentID);
                    table.ForeignKey(
                        name: "FK_StudentConsent_Parent",
                        column: x => x.SignedByParentID,
                        principalTable: "Parent",
                        principalColumn: "ParentID");
                    table.ForeignKey(
                        name: "FK_StudentConsent_Student",
                        column: x => x.StudentID,
                        principalTable: "Student",
                        principalColumn: "StudentID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentConsent_Type",
                        column: x => x.ConsentTypeID,
                        principalTable: "ConsentType",
                        principalColumn: "ConsentTypeID");
                });

            migrationBuilder.CreateTable(
                name: "StudentSubject",
                columns: table => new
                {
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    SubjectID = table.Column<int>(type: "int", nullable: false),
                    EnrolledOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_StudentSubject_EnrolledOn"),
                    GroupName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentSubject", x => new { x.StudentID, x.SubjectID });
                    table.ForeignKey(
                        name: "FK_StudentSubject_Student",
                        column: x => x.StudentID,
                        principalTable: "Student",
                        principalColumn: "StudentID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentSubject_Subject",
                        column: x => x.SubjectID,
                        principalTable: "Subject",
                        principalColumn: "SubjectID");
                });

            migrationBuilder.CreateTable(
                name: "SupportNote",
                columns: table => new
                {
                    SupportNoteID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    AuthorStaffID = table.Column<int>(type: "int", nullable: false),
                    CategoryID = table.Column<byte>(type: "tinyint", nullable: true),
                    NoteText = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Visibility = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "Staff")
                        .Annotation("Relational:DefaultConstraintName", "DF_SupportNote_Visibility"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_SupportNote_CreatedAt"),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupportNote", x => x.SupportNoteID);
                    table.ForeignKey(
                        name: "FK_SupportNote_Category",
                        column: x => x.CategoryID,
                        principalTable: "WellnessCategory",
                        principalColumn: "CategoryID");
                    table.ForeignKey(
                        name: "FK_SupportNote_Staff",
                        column: x => x.AuthorStaffID,
                        principalTable: "Staff",
                        principalColumn: "StaffID");
                    table.ForeignKey(
                        name: "FK_SupportNote_Student",
                        column: x => x.StudentID,
                        principalTable: "Student",
                        principalColumn: "StudentID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TeacherComment",
                columns: table => new
                {
                    CommentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    StaffID = table.Column<int>(type: "int", nullable: false),
                    CommentText = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CommentDate = table.Column<DateOnly>(type: "date", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_Comment_CreatedAt"),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherComment", x => x.CommentID);
                    table.ForeignKey(
                        name: "FK_Comment_Staff",
                        column: x => x.StaffID,
                        principalTable: "Staff",
                        principalColumn: "StaffID");
                    table.ForeignKey(
                        name: "FK_Comment_Student",
                        column: x => x.StudentID,
                        principalTable: "Student",
                        principalColumn: "StudentID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WellnessCheckin",
                columns: table => new
                {
                    CheckinID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    CategoryID = table.Column<byte>(type: "tinyint", nullable: false),
                    MoodScore = table.Column<byte>(type: "tinyint", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RecordedByStaffID = table.Column<int>(type: "int", nullable: true),
                    RecordedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_WellnessCheckin_RecordedAt"),
                    IsPrivate = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WellnessCheckin", x => x.CheckinID);
                    table.ForeignKey(
                        name: "FK_WellnessCheckin_Category",
                        column: x => x.CategoryID,
                        principalTable: "WellnessCategory",
                        principalColumn: "CategoryID");
                    table.ForeignKey(
                        name: "FK_WellnessCheckin_Staff",
                        column: x => x.RecordedByStaffID,
                        principalTable: "Staff",
                        principalColumn: "StaffID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_WellnessCheckin_Student",
                        column: x => x.StudentID,
                        principalTable: "Student",
                        principalColumn: "StudentID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payment",
                columns: table => new
                {
                    PaymentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentReference = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    InvoiceID = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    PaidOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MethodID = table.Column<byte>(type: "tinyint", nullable: false),
                    StatusID = table.Column<byte>(type: "tinyint", nullable: false, defaultValue: (byte)2)
                        .Annotation("Relational:DefaultConstraintName", "DF_Payment_Status"),
                    ExternalReference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ReceivedByStaffID = table.Column<int>(type: "int", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_Payment_CreatedAt")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payment", x => x.PaymentID);
                    table.ForeignKey(
                        name: "FK_Payment_Invoice",
                        column: x => x.InvoiceID,
                        principalTable: "Invoice",
                        principalColumn: "InvoiceID");
                    table.ForeignKey(
                        name: "FK_Payment_Method",
                        column: x => x.MethodID,
                        principalTable: "PaymentMethod",
                        principalColumn: "MethodID");
                    table.ForeignKey(
                        name: "FK_Payment_Staff",
                        column: x => x.ReceivedByStaffID,
                        principalTable: "Staff",
                        principalColumn: "StaffID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Payment_Status",
                        column: x => x.StatusID,
                        principalTable: "PaymentStatus",
                        principalColumn: "StatusID");
                });

            migrationBuilder.CreateTable(
                name: "ReportCardSubject",
                columns: table => new
                {
                    ReportCardSubjectID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReportCardID = table.Column<int>(type: "int", nullable: false),
                    SubjectID = table.Column<int>(type: "int", nullable: false),
                    Mark = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    Percentage = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    Letter = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "Pending")
                        .Annotation("Relational:DefaultConstraintName", "DF_RCS_Status"),
                    TeacherComment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportCardSubject", x => x.ReportCardSubjectID);
                    table.ForeignKey(
                        name: "FK_ReportCardSubject_ReportCard",
                        column: x => x.ReportCardID,
                        principalTable: "ReportCard",
                        principalColumn: "ReportCardID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReportCardSubject_Subject",
                        column: x => x.SubjectID,
                        principalTable: "Subject",
                        principalColumn: "SubjectID");
                });

            migrationBuilder.CreateTable(
                name: "ProofOfPayment",
                columns: table => new
                {
                    ProofID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentID = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_ProofOfPayment_UploadedAt"),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProofOfPayment", x => x.ProofID);
                    table.ForeignKey(
                        name: "FK_ProofOfPayment_Payment",
                        column: x => x.PaymentID,
                        principalTable: "Payment",
                        principalColumn: "PaymentID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppUser_FullName",
                table: "AppUser",
                column: "FullName");

            migrationBuilder.CreateIndex(
                name: "IX_AppUser_Role_Active",
                table: "AppUser",
                columns: new[] { "UserRole", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "UQ_AppUser_Email",
                table: "AppUser",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_AppUser_Username",
                table: "AppUser",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Assessment_CreatedByStaff",
                table: "Assessment",
                column: "CreatedByStaffID");

            migrationBuilder.CreateIndex(
                name: "IX_Assessment_Date",
                table: "Assessment",
                column: "AssessmentDate",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_Assessment_GradeID",
                table: "Assessment",
                column: "GradeID");

            migrationBuilder.CreateIndex(
                name: "IX_Assessment_GradeSubject_Status",
                table: "Assessment",
                columns: new[] { "GradeID", "SubjectID", "AssessmentStatusID" });

            migrationBuilder.CreateIndex(
                name: "IX_Assessment_StatusID",
                table: "Assessment",
                column: "AssessmentStatusID");

            migrationBuilder.CreateIndex(
                name: "IX_Assessment_SubjectID",
                table: "Assessment",
                column: "SubjectID");

            migrationBuilder.CreateIndex(
                name: "IX_Assessment_TypeID",
                table: "Assessment",
                column: "AssessmentTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_AssessmentResult_Student",
                table: "AssessmentResult",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "UQ_Result_AssessmentStudent",
                table: "AssessmentResult",
                columns: new[] { "AssessmentID", "StudentID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_AssessmentStatus_Code",
                table: "AssessmentStatus",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_AssessmentType_Code",
                table: "AssessmentType",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Attendance_Date",
                table: "AttendanceRecord",
                column: "AttendanceDate",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_Attendance_Status",
                table: "AttendanceRecord",
                column: "StatusID");

            migrationBuilder.CreateIndex(
                name: "IX_Attendance_Student_Date",
                table: "AttendanceRecord",
                columns: new[] { "StudentID", "AttendanceDate" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceRecord_RecordedByStaffID",
                table: "AttendanceRecord",
                column: "RecordedByStaffID");

            migrationBuilder.CreateIndex(
                name: "UQ_Attendance_StudentDate",
                table: "AttendanceRecord",
                columns: new[] { "StudentID", "AttendanceDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_AttendanceStatus_Code",
                table: "AttendanceStatus",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_ChangedAt",
                table: "AuditLog",
                column: "ChangedAt",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_ChangedBy",
                table: "AuditLog",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_Table_Row",
                table: "AuditLog",
                columns: new[] { "TableName", "RowID" });

            migrationBuilder.CreateIndex(
                name: "IX_CalendarEvent_CreatedByStaffID",
                table: "CalendarEvent",
                column: "CreatedByStaffID");

            migrationBuilder.CreateIndex(
                name: "UQ_ConsentType_Code",
                table: "ConsentType",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_FeeType_Code",
                table: "FeeType",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Grade_ClassTeacherStaffID",
                table: "Grade",
                column: "ClassTeacherStaffID");

            migrationBuilder.CreateIndex(
                name: "UQ_Grade_LevelSymbol",
                table: "Grade",
                columns: new[] { "GradeLevel", "ClassSymbol" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GradeSubject_Subject",
                table: "GradeSubject",
                column: "SubjectID");

            migrationBuilder.CreateIndex(
                name: "IX_Homework_DueDate",
                table: "Homework",
                column: "DueDate",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_Homework_GradeID",
                table: "Homework",
                column: "GradeID");

            migrationBuilder.CreateIndex(
                name: "IX_Homework_Staff",
                table: "Homework",
                column: "AssignedByStaffID");

            migrationBuilder.CreateIndex(
                name: "IX_Homework_SubjectID",
                table: "Homework",
                column: "SubjectID");

            migrationBuilder.CreateIndex(
                name: "IX_Incident_CategoryID",
                table: "Incident",
                column: "CategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_Incident_ReportedByStaffID",
                table: "Incident",
                column: "ReportedByStaffID");

            migrationBuilder.CreateIndex(
                name: "IX_Incident_Severity",
                table: "Incident",
                column: "Severity",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_Incident_Status",
                table: "Incident",
                column: "Status",
                filter: "([Status]<>'Resolved')");

            migrationBuilder.CreateIndex(
                name: "IX_Incident_Student",
                table: "Incident",
                columns: new[] { "StudentID", "OccurredAt" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_DueDate",
                table: "Invoice",
                column: "DueDate",
                filter: "([StatusID] IN ((1), (3), (4)))");

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_FeeTypeID",
                table: "Invoice",
                column: "FeeTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_Status",
                table: "Invoice",
                column: "StatusID",
                filter: "([StatusID]<>(5))");

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_Student",
                table: "Invoice",
                columns: new[] { "StudentID", "IssueDate" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_YearTerm",
                table: "Invoice",
                columns: new[] { "AcademicYear", "Term" },
                descending: new[] { true, false });

            migrationBuilder.CreateIndex(
                name: "UQ_Invoice_Number",
                table: "Invoice",
                column: "InvoiceNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Media_EventDate",
                table: "Media",
                column: "EventDate",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_Media_GradeID",
                table: "Media",
                column: "GradeID");

            migrationBuilder.CreateIndex(
                name: "IX_Media_StaffID",
                table: "Media",
                column: "UploadedByStaffID");

            migrationBuilder.CreateIndex(
                name: "IX_Notice_DatePosted",
                table: "Notice",
                column: "DatePosted",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_Notice_IsPinned",
                table: "Notice",
                column: "IsPinned",
                filter: "([IsPinned]=(1))");

            migrationBuilder.CreateIndex(
                name: "IX_Notice_StaffID",
                table: "Notice",
                column: "StaffID");

            migrationBuilder.CreateIndex(
                name: "IX_Parent_IsActive",
                table: "Parent",
                column: "IsActive",
                filter: "([IsActive]=(1))");

            migrationBuilder.CreateIndex(
                name: "UQ_Parent_IDNumber",
                table: "Parent",
                column: "IDNumber",
                unique: true,
                filter: "([IDNumber] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "UQ_Parent_UserID",
                table: "Parent",
                column: "UserID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ParentAddress_ParentID",
                table: "ParentAddress",
                column: "ParentID");

            migrationBuilder.CreateIndex(
                name: "UQ_ParentAddress_OnePrimary",
                table: "ParentAddress",
                column: "ParentID",
                unique: true,
                filter: "([IsPrimary]=(1))");

            migrationBuilder.CreateIndex(
                name: "IX_ParentStudent_Student",
                table: "ParentStudent",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_Date",
                table: "Payment",
                column: "PaidOn",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_Payment_Invoice",
                table: "Payment",
                columns: new[] { "InvoiceID", "PaidOn" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_Payment_Method",
                table: "Payment",
                column: "MethodID");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_ReceivedByStaffID",
                table: "Payment",
                column: "ReceivedByStaffID");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_StatusID",
                table: "Payment",
                column: "StatusID");

            migrationBuilder.CreateIndex(
                name: "UQ_Payment_Reference",
                table: "Payment",
                column: "PaymentReference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_PaymentMethod_Code",
                table: "PaymentMethod",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_PaymentStatus_Code",
                table: "PaymentStatus",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProofOfPayment_PaymentID",
                table: "ProofOfPayment",
                column: "PaymentID");

            migrationBuilder.CreateIndex(
                name: "IX_ReportCard_StatusID",
                table: "ReportCard",
                column: "StatusID");

            migrationBuilder.CreateIndex(
                name: "UQ_ReportCard_StudentTerm",
                table: "ReportCard",
                columns: new[] { "StudentID", "AcademicYear", "Term" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_ReportCardStatus_Code",
                table: "ReportCardStatus",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReportCardSubject_ReportCard",
                table: "ReportCardSubject",
                column: "ReportCardID");

            migrationBuilder.CreateIndex(
                name: "IX_ReportCardSubject_Subject",
                table: "ReportCardSubject",
                column: "SubjectID");

            migrationBuilder.CreateIndex(
                name: "UQ_ReportCardSubject",
                table: "ReportCardSubject",
                columns: new[] { "ReportCardID", "SubjectID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Staff_IsActive",
                table: "Staff",
                column: "IsActive",
                filter: "([IsActive]=(1))");

            migrationBuilder.CreateIndex(
                name: "UQ_Staff_UserID",
                table: "Staff",
                column: "UserID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StaffSubject_Grade",
                table: "StaffSubject",
                column: "GradeID");

            migrationBuilder.CreateIndex(
                name: "IX_StaffSubject_Subject",
                table: "StaffSubject",
                column: "SubjectID");

            migrationBuilder.CreateIndex(
                name: "UQ_StaffSubject_OneHODPerSubject",
                table: "StaffSubject",
                column: "SubjectID",
                unique: true,
                filter: "([IsHOD]=(1))");

            migrationBuilder.CreateIndex(
                name: "UQ_StaffSubject_UniqueAllGrades",
                table: "StaffSubject",
                columns: new[] { "StaffID", "SubjectID" },
                unique: true,
                filter: "([GradeID] IS NULL)");

            migrationBuilder.CreateIndex(
                name: "UQ_StaffSubject_UniqueGrade",
                table: "StaffSubject",
                columns: new[] { "StaffID", "SubjectID", "GradeID" },
                unique: true,
                filter: "([GradeID] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_Student_GradeID",
                table: "Student",
                column: "GradeID");

            migrationBuilder.CreateIndex(
                name: "IX_Student_IsActive",
                table: "Student",
                column: "IsActive",
                filter: "([IsActive]=(1))");

            migrationBuilder.CreateIndex(
                name: "IX_Student_WellnessFlag",
                table: "Student",
                column: "WellnessFlag",
                filter: "([WellnessFlag]=(1))");

            migrationBuilder.CreateIndex(
                name: "UQ_Student_IDNumber",
                table: "Student",
                column: "IDNumber",
                unique: true,
                filter: "([IDNumber] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "UQ_Student_UserID",
                table: "Student",
                column: "UserID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentAddress_AddressID",
                table: "StudentAddress",
                column: "AddressID");

            migrationBuilder.CreateIndex(
                name: "UQ_StudentAddress_OnePrimary",
                table: "StudentAddress",
                column: "StudentID",
                unique: true,
                filter: "([IsPrimary]=(1))");

            migrationBuilder.CreateIndex(
                name: "IX_StudentConsent_Current",
                table: "StudentConsent",
                columns: new[] { "ConsentTypeID", "StudentID", "SignedAt" },
                descending: new[] { false, false, true });

            migrationBuilder.CreateIndex(
                name: "IX_StudentConsent_IpAddress",
                table: "StudentConsent",
                column: "IpAddress",
                filter: "([IpAddress] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_StudentConsent_SignedByParentID",
                table: "StudentConsent",
                column: "SignedByParentID");

            migrationBuilder.CreateIndex(
                name: "UQ_StudentConsent_CurrentYear",
                table: "StudentConsent",
                columns: new[] { "StudentID", "ConsentTypeID", "SignedYear" },
                unique: true,
                filter: "([RevokedAt] IS NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_StudentSubject_EnrolledOn",
                table: "StudentSubject",
                column: "EnrolledOn");

            migrationBuilder.CreateIndex(
                name: "IX_StudentSubject_Subject",
                table: "StudentSubject",
                column: "SubjectID");

            migrationBuilder.CreateIndex(
                name: "IX_Subject_SubjectType",
                table: "Subject",
                column: "SubjectType");

            migrationBuilder.CreateIndex(
                name: "IX_SupportNote_AuthorStaffID",
                table: "SupportNote",
                column: "AuthorStaffID");

            migrationBuilder.CreateIndex(
                name: "IX_SupportNote_CategoryID",
                table: "SupportNote",
                column: "CategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_SupportNote_Student",
                table: "SupportNote",
                columns: new[] { "StudentID", "CreatedAt" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_SupportNote_Visibility",
                table: "SupportNote",
                columns: new[] { "Visibility", "CreatedAt" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_Comment_Staff",
                table: "TeacherComment",
                column: "StaffID");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_Student",
                table: "TeacherComment",
                columns: new[] { "StudentID", "CommentDate" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_Timetable_DayPeriod",
                table: "Timetable",
                columns: new[] { "DayOfWeek", "Period" });

            migrationBuilder.CreateIndex(
                name: "IX_Timetable_LocationID",
                table: "Timetable",
                column: "LocationID");

            migrationBuilder.CreateIndex(
                name: "IX_Timetable_StaffID",
                table: "Timetable",
                column: "StaffID");

            migrationBuilder.CreateIndex(
                name: "IX_Timetable_SubjectID",
                table: "Timetable",
                column: "SubjectID");

            migrationBuilder.CreateIndex(
                name: "UQ_Timetable_GradeSlot",
                table: "Timetable",
                columns: new[] { "GradeID", "DayOfWeek", "Period" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Timetable_LocationSlot",
                table: "Timetable",
                columns: new[] { "LocationID", "DayOfWeek", "Period" },
                unique: true,
                filter: "([LocationID] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "UQ_Timetable_StaffSlot",
                table: "Timetable",
                columns: new[] { "StaffID", "DayOfWeek", "Period" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_WellnessCategory_Code",
                table: "WellnessCategory",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WellnessCheckin_Category",
                table: "WellnessCheckin",
                column: "CategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_WellnessCheckin_Recent",
                table: "WellnessCheckin",
                column: "RecordedAt",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_WellnessCheckin_RecordedByStaffID",
                table: "WellnessCheckin",
                column: "RecordedByStaffID");

            migrationBuilder.CreateIndex(
                name: "IX_WellnessCheckin_Student",
                table: "WellnessCheckin",
                columns: new[] { "StudentID", "RecordedAt" },
                descending: new[] { false, true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssessmentResult");

            migrationBuilder.DropTable(
                name: "AttendanceRecord");

            migrationBuilder.DropTable(
                name: "AuditLog");

            migrationBuilder.DropTable(
                name: "CalendarEvent");

            migrationBuilder.DropTable(
                name: "GradeSubject");

            migrationBuilder.DropTable(
                name: "Homework");

            migrationBuilder.DropTable(
                name: "Incident");

            migrationBuilder.DropTable(
                name: "Media");

            migrationBuilder.DropTable(
                name: "Notice");

            migrationBuilder.DropTable(
                name: "ParentStudent");

            migrationBuilder.DropTable(
                name: "ProofOfPayment");

            migrationBuilder.DropTable(
                name: "ReportCardSubject");

            migrationBuilder.DropTable(
                name: "StaffSubject");

            migrationBuilder.DropTable(
                name: "StudentAddress");

            migrationBuilder.DropTable(
                name: "StudentConsent");

            migrationBuilder.DropTable(
                name: "StudentSubject");

            migrationBuilder.DropTable(
                name: "SupportNote");

            migrationBuilder.DropTable(
                name: "TeacherComment");

            migrationBuilder.DropTable(
                name: "Timetable");

            migrationBuilder.DropTable(
                name: "WellnessCheckin");

            migrationBuilder.DropTable(
                name: "Assessment");

            migrationBuilder.DropTable(
                name: "AttendanceStatus");

            migrationBuilder.DropTable(
                name: "Payment");

            migrationBuilder.DropTable(
                name: "ReportCard");

            migrationBuilder.DropTable(
                name: "ParentAddress");

            migrationBuilder.DropTable(
                name: "ConsentType");

            migrationBuilder.DropTable(
                name: "Location");

            migrationBuilder.DropTable(
                name: "WellnessCategory");

            migrationBuilder.DropTable(
                name: "AssessmentStatus");

            migrationBuilder.DropTable(
                name: "Subject");

            migrationBuilder.DropTable(
                name: "AssessmentType");

            migrationBuilder.DropTable(
                name: "Invoice");

            migrationBuilder.DropTable(
                name: "PaymentMethod");

            migrationBuilder.DropTable(
                name: "ReportCardStatus");

            migrationBuilder.DropTable(
                name: "Parent");

            migrationBuilder.DropTable(
                name: "FeeType");

            migrationBuilder.DropTable(
                name: "PaymentStatus");

            migrationBuilder.DropTable(
                name: "Student");

            migrationBuilder.DropTable(
                name: "Grade");

            migrationBuilder.DropTable(
                name: "Staff");

            migrationBuilder.DropTable(
                name: "AppUser");
        }
    }
}

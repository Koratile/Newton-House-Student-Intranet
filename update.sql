IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [AppUser] (
        [UserID] int NOT NULL IDENTITY,
        [Username] nvarchar(100) NOT NULL,
        [PasswordHash] nvarchar(255) NOT NULL,
        [Firstname] nvarchar(150) NOT NULL,
        [Lastname] nvarchar(150) NOT NULL,
        [FullName] AS (([Firstname]+N' ')+[Lastname]) PERSISTED,
        [Email] nvarchar(150) NOT NULL,
        [UserRole] nvarchar(30) NOT NULL,
        [IsActive] bit NOT NULL CONSTRAINT [DF_AppUser_IsActive] DEFAULT CAST(1 AS bit),
        [DeletedAt] datetime2 NULL,
        [DateCreated] datetime2 NOT NULL CONSTRAINT [DF_AppUser_DateCreated] DEFAULT ((sysutcdatetime())),
        [ModifiedAt] datetime2 NULL,
        CONSTRAINT [PK_AppUser] PRIMARY KEY ([UserID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [AssessmentStatus] (
        [AssessmentStatusID] tinyint NOT NULL,
        [Code] nvarchar(20) NOT NULL,
        [DisplayName] nvarchar(40) NOT NULL,
        [SortOrder] smallint NOT NULL,
        CONSTRAINT [PK_AssessmentStatus] PRIMARY KEY ([AssessmentStatusID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [AssessmentType] (
        [AssessmentTypeID] tinyint NOT NULL,
        [Code] nvarchar(20) NOT NULL,
        [DisplayName] nvarchar(40) NOT NULL,
        [SortOrder] smallint NOT NULL,
        CONSTRAINT [PK_AssessmentType] PRIMARY KEY ([AssessmentTypeID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [AttendanceStatus] (
        [StatusID] tinyint NOT NULL,
        [Code] nvarchar(20) NOT NULL,
        [DisplayName] nvarchar(40) NOT NULL,
        [IsPresent] bit NOT NULL,
        [SortOrder] smallint NOT NULL,
        CONSTRAINT [PK_AttendanceStatus] PRIMARY KEY ([StatusID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [ConsentType] (
        [ConsentTypeID] tinyint NOT NULL,
        [Code] nvarchar(30) NOT NULL,
        [DisplayName] nvarchar(80) NOT NULL,
        [IsRequired] bit NOT NULL CONSTRAINT [DF_ConsentType_IsRequired] DEFAULT CAST(1 AS bit),
        [Version] int NOT NULL CONSTRAINT [DF_ConsentType_Version] DEFAULT 1,
        [SortOrder] smallint NOT NULL,
        CONSTRAINT [PK_ConsentType] PRIMARY KEY ([ConsentTypeID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [FeeType] (
        [FeeTypeID] tinyint NOT NULL,
        [Code] nvarchar(30) NOT NULL,
        [DisplayName] nvarchar(60) NOT NULL,
        [IsRecurring] bit NOT NULL,
        [SortOrder] smallint NOT NULL,
        CONSTRAINT [PK_FeeType] PRIMARY KEY ([FeeTypeID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [Location] (
        [LocationID] int NOT NULL IDENTITY,
        [LocationName] nvarchar(150) NOT NULL,
        [LocationType] nvarchar(30) NULL,
        [MapURL] nvarchar(500) NULL,
        CONSTRAINT [PK_Location] PRIMARY KEY ([LocationID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [PaymentMethod] (
        [MethodID] tinyint NOT NULL,
        [Code] nvarchar(30) NOT NULL,
        [DisplayName] nvarchar(60) NOT NULL,
        [SortOrder] smallint NOT NULL,
        CONSTRAINT [PK_PaymentMethod] PRIMARY KEY ([MethodID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [PaymentStatus] (
        [StatusID] tinyint NOT NULL,
        [Code] nvarchar(20) NOT NULL,
        [DisplayName] nvarchar(40) NOT NULL,
        [SortOrder] smallint NOT NULL,
        CONSTRAINT [PK_PaymentStatus] PRIMARY KEY ([StatusID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [ReportCardStatus] (
        [StatusID] tinyint NOT NULL,
        [Code] nvarchar(30) NOT NULL,
        [DisplayName] nvarchar(60) NOT NULL,
        [SortOrder] smallint NOT NULL,
        CONSTRAINT [PK_ReportCardStatus] PRIMARY KEY ([StatusID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [Subject] (
        [SubjectID] int NOT NULL IDENTITY,
        [Description] nvarchar(500) NOT NULL,
        [SubjectType] nvarchar(30) NOT NULL,
        CONSTRAINT [PK_Subject] PRIMARY KEY ([SubjectID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [WellnessCategory] (
        [CategoryID] tinyint NOT NULL,
        [Code] nvarchar(30) NOT NULL,
        [DisplayName] nvarchar(60) NOT NULL,
        [SortOrder] smallint NOT NULL,
        CONSTRAINT [PK_WellnessCategory] PRIMARY KEY ([CategoryID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [AuditLog] (
        [AuditID] bigint NOT NULL IDENTITY,
        [TableName] nvarchar(100) NOT NULL,
        [RowID] int NOT NULL,
        [Action] nvarchar(10) NOT NULL,
        [ChangedBy] int NULL,
        [ChangedAt] datetime2 NOT NULL CONSTRAINT [DF_AuditLog_ChangedAt] DEFAULT ((sysutcdatetime())),
        [OldValues] nvarchar(max) NULL,
        [NewValues] nvarchar(max) NULL,
        CONSTRAINT [PK_AuditLog] PRIMARY KEY ([AuditID]),
        CONSTRAINT [FK_AuditLog_User] FOREIGN KEY ([ChangedBy]) REFERENCES [AppUser] ([UserID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [Parent] (
        [ParentID] int NOT NULL IDENTITY,
        [UserID] int NOT NULL,
        [Relationship] nvarchar(20) NOT NULL,
        [ContactNumber] nvarchar(20) NULL,
        [CreatedAt] datetime2 NOT NULL CONSTRAINT [DF_Parent_CreatedAt] DEFAULT ((sysutcdatetime())),
        [ModifiedAt] datetime2 NULL,
        [IsActive] bit NOT NULL CONSTRAINT [DF_Parent_IsActive] DEFAULT CAST(1 AS bit),
        [DeletedAt] datetime2 NULL,
        [IDNumber] nvarchar(13) NULL,
        [Gender] nvarchar(30) NULL,
        [Ethnicity] nvarchar(60) NULL,
        [HomeLanguage] nvarchar(60) NULL,
        CONSTRAINT [PK_Parent] PRIMARY KEY ([ParentID]),
        CONSTRAINT [FK_Parent_User] FOREIGN KEY ([UserID]) REFERENCES [AppUser] ([UserID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [Staff] (
        [StaffID] int NOT NULL IDENTITY,
        [UserID] int NOT NULL,
        [ContactNumber] nvarchar(20) NULL,
        [CreatedAt] datetime2 NOT NULL CONSTRAINT [DF_Staff_CreatedAt] DEFAULT ((sysutcdatetime())),
        [ModifiedAt] datetime2 NULL,
        [IsActive] bit NOT NULL CONSTRAINT [DF_Staff_IsActive] DEFAULT CAST(1 AS bit),
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Staff] PRIMARY KEY ([StaffID]),
        CONSTRAINT [FK_Staff_User] FOREIGN KEY ([UserID]) REFERENCES [AppUser] ([UserID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [ParentAddress] (
        [AddressID] int NOT NULL IDENTITY,
        [ParentID] int NOT NULL,
        [AddressType] nvarchar(20) NOT NULL,
        [Line1] nvarchar(200) NOT NULL,
        [Line2] nvarchar(200) NULL,
        [Suburb] nvarchar(100) NULL,
        [City] nvarchar(100) NOT NULL,
        [Province] nvarchar(50) NOT NULL,
        [PostalCode] nvarchar(10) NOT NULL,
        [Country] nvarchar(50) NOT NULL CONSTRAINT [DF_ParentAddress_Country] DEFAULT N'South Africa',
        [IsPrimary] bit NOT NULL,
        [ModifiedAt] datetime2 NULL,
        CONSTRAINT [PK_ParentAddress] PRIMARY KEY ([AddressID]),
        CONSTRAINT [FK_ParentAddress_Parent] FOREIGN KEY ([ParentID]) REFERENCES [Parent] ([ParentID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [CalendarEvent] (
        [EventID] int NOT NULL IDENTITY,
        [EventDate] datetime2 NOT NULL,
        [Title] nvarchar(150) NOT NULL,
        [EventType] nvarchar(30) NOT NULL,
        [Subtitle] nvarchar(200) NULL,
        [Color] nvarchar(20) NULL,
        [IsPublic] bit NOT NULL DEFAULT CAST(1 AS bit),
        [Location] nvarchar(150) NULL,
        [CreatedByStaffID] int NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT ((sysutcdatetime())),
        CONSTRAINT [PK_CalendarEvent] PRIMARY KEY ([EventID]),
        CONSTRAINT [FK_CalendarEvent_Staff] FOREIGN KEY ([CreatedByStaffID]) REFERENCES [Staff] ([StaffID]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [Grade] (
        [GradeID] int NOT NULL IDENTITY,
        [GradeLevel] nvarchar(20) NOT NULL,
        [ClassSymbol] nvarchar(20) NOT NULL,
        [ClassTeacherStaffID] int NULL,
        CONSTRAINT [PK_Grade] PRIMARY KEY ([GradeID]),
        CONSTRAINT [FK_Grade_ClassTeacher] FOREIGN KEY ([ClassTeacherStaffID]) REFERENCES [Staff] ([StaffID]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [Notice] (
        [NoticeID] int NOT NULL IDENTITY,
        [NoticeName] nvarchar(150) NOT NULL,
        [NoticeType] nvarchar(30) NOT NULL,
        [Description] nvarchar(2000) NULL,
        [StaffID] int NULL,
        [DatePosted] datetime2 NOT NULL CONSTRAINT [DF_Notice_DatePosted] DEFAULT ((sysutcdatetime())),
        [UpdatedAt] datetime2 NULL,
        [IsPinned] bit NOT NULL,
        CONSTRAINT [PK_Notice] PRIMARY KEY ([NoticeID]),
        CONSTRAINT [FK_Notice_Staff] FOREIGN KEY ([StaffID]) REFERENCES [Staff] ([StaffID]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [Assessment] (
        [AssessmentID] int NOT NULL IDENTITY,
        [AssessmentName] nvarchar(100) NOT NULL,
        [AssessmentTypeID] tinyint NOT NULL,
        [AssessmentStatusID] tinyint NOT NULL CONSTRAINT [DF_Assessment_Status] DEFAULT CAST(1 AS tinyint),
        [AssessmentDate] date NOT NULL,
        [DueDate] date NULL,
        [TotalMarks] decimal(5,2) NOT NULL CONSTRAINT [DF_Assessment_TotalMarks] DEFAULT 100.0,
        [GradeID] int NOT NULL,
        [SubjectID] int NOT NULL,
        [CreatedByStaffID] int NULL,
        [CreatedAt] datetime2 NOT NULL CONSTRAINT [DF_Assessment_CreatedAt] DEFAULT ((sysutcdatetime())),
        [ModifiedAt] datetime2 NULL,
        CONSTRAINT [PK_Assessment] PRIMARY KEY ([AssessmentID]),
        CONSTRAINT [FK_Assessment_Grade] FOREIGN KEY ([GradeID]) REFERENCES [Grade] ([GradeID]),
        CONSTRAINT [FK_Assessment_Staff] FOREIGN KEY ([CreatedByStaffID]) REFERENCES [Staff] ([StaffID]) ON DELETE SET NULL,
        CONSTRAINT [FK_Assessment_Status] FOREIGN KEY ([AssessmentStatusID]) REFERENCES [AssessmentStatus] ([AssessmentStatusID]),
        CONSTRAINT [FK_Assessment_Subject] FOREIGN KEY ([SubjectID]) REFERENCES [Subject] ([SubjectID]),
        CONSTRAINT [FK_Assessment_Type] FOREIGN KEY ([AssessmentTypeID]) REFERENCES [AssessmentType] ([AssessmentTypeID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [GradeSubject] (
        [GradeID] int NOT NULL,
        [SubjectID] int NOT NULL,
        CONSTRAINT [PK_GradeSubject] PRIMARY KEY ([GradeID], [SubjectID]),
        CONSTRAINT [FK_GradeSubject_Grade] FOREIGN KEY ([GradeID]) REFERENCES [Grade] ([GradeID]) ON DELETE CASCADE,
        CONSTRAINT [FK_GradeSubject_Subject] FOREIGN KEY ([SubjectID]) REFERENCES [Subject] ([SubjectID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [Homework] (
        [HomeworkID] int NOT NULL IDENTITY,
        [Title] nvarchar(200) NOT NULL,
        [Description] nvarchar(2000) NULL,
        [DueDate] date NOT NULL,
        [GradeID] int NOT NULL,
        [SubjectID] int NOT NULL,
        [AssignedByStaffID] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL CONSTRAINT [DF_Homework_CreatedAt] DEFAULT ((sysutcdatetime())),
        [ModifiedAt] datetime2 NULL,
        CONSTRAINT [PK_Homework] PRIMARY KEY ([HomeworkID]),
        CONSTRAINT [FK_Homework_Grade] FOREIGN KEY ([GradeID]) REFERENCES [Grade] ([GradeID]) ON DELETE CASCADE,
        CONSTRAINT [FK_Homework_Staff] FOREIGN KEY ([AssignedByStaffID]) REFERENCES [Staff] ([StaffID]),
        CONSTRAINT [FK_Homework_Subject] FOREIGN KEY ([SubjectID]) REFERENCES [Subject] ([SubjectID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [Media] (
        [MediaID] int NOT NULL IDENTITY,
        [FileURL] nvarchar(500) NOT NULL,
        [MediaType] nvarchar(30) NOT NULL,
        [Description] nvarchar(300) NULL,
        [GradeID] int NULL,
        [UploadedByStaffID] int NULL,
        [EventDate] date NULL,
        [UploadedAt] datetime2 NOT NULL CONSTRAINT [DF_Media_UploadedAt] DEFAULT ((sysutcdatetime())),
        CONSTRAINT [PK_Media] PRIMARY KEY ([MediaID]),
        CONSTRAINT [FK_Media_Grade] FOREIGN KEY ([GradeID]) REFERENCES [Grade] ([GradeID]) ON DELETE SET NULL,
        CONSTRAINT [FK_Media_Staff] FOREIGN KEY ([UploadedByStaffID]) REFERENCES [Staff] ([StaffID]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [StaffSubject] (
        [StaffSubjectID] int NOT NULL IDENTITY,
        [StaffID] int NOT NULL,
        [SubjectID] int NOT NULL,
        [GradeID] int NULL,
        [IsHOD] bit NOT NULL,
        [GroupName] nvarchar(50) NULL,
        CONSTRAINT [PK_StaffSubject] PRIMARY KEY ([StaffSubjectID]),
        CONSTRAINT [FK_StaffSubject_Grade] FOREIGN KEY ([GradeID]) REFERENCES [Grade] ([GradeID]),
        CONSTRAINT [FK_StaffSubject_Staff] FOREIGN KEY ([StaffID]) REFERENCES [Staff] ([StaffID]),
        CONSTRAINT [FK_StaffSubject_Subject] FOREIGN KEY ([SubjectID]) REFERENCES [Subject] ([SubjectID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [Student] (
        [StudentID] int NOT NULL IDENTITY,
        [UserID] int NOT NULL,
        [GradeID] int NOT NULL,
        [DOB] date NOT NULL,
        [EnrolmentDate] date NOT NULL,
        [CreatedAt] datetime2 NOT NULL CONSTRAINT [DF_Student_CreatedAt] DEFAULT ((sysutcdatetime())),
        [ModifiedAt] datetime2 NULL,
        [IsActive] bit NOT NULL CONSTRAINT [DF_Student_IsActive] DEFAULT CAST(1 AS bit),
        [DeletedAt] datetime2 NULL,
        [MedicalAlert] nvarchar(500) NULL,
        [EmergencyName] nvarchar(150) NULL,
        [EmergencyPhone] nvarchar(20) NULL,
        [WellnessFlag] bit NOT NULL,
        [IDNumber] nvarchar(13) NULL,
        [Gender] nvarchar(30) NULL,
        [Ethnicity] nvarchar(60) NULL,
        [HomeLanguage] nvarchar(60) NULL,
        CONSTRAINT [PK_Student] PRIMARY KEY ([StudentID]),
        CONSTRAINT [FK_Student_Grade] FOREIGN KEY ([GradeID]) REFERENCES [Grade] ([GradeID]),
        CONSTRAINT [FK_Student_User] FOREIGN KEY ([UserID]) REFERENCES [AppUser] ([UserID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [Timetable] (
        [TimetableID] int NOT NULL IDENTITY,
        [GradeID] int NOT NULL,
        [SubjectID] int NOT NULL,
        [StaffID] int NOT NULL,
        [LocationID] int NULL,
        [DayOfWeek] tinyint NOT NULL,
        [Period] tinyint NOT NULL,
        [StartTime] time NOT NULL,
        [EndTime] time NOT NULL,
        [GroupName] nvarchar(50) NULL,
        CONSTRAINT [PK_Timetable] PRIMARY KEY ([TimetableID]),
        CONSTRAINT [FK_Timetable_Grade] FOREIGN KEY ([GradeID]) REFERENCES [Grade] ([GradeID]) ON DELETE CASCADE,
        CONSTRAINT [FK_Timetable_Location] FOREIGN KEY ([LocationID]) REFERENCES [Location] ([LocationID]) ON DELETE SET NULL,
        CONSTRAINT [FK_Timetable_Staff] FOREIGN KEY ([StaffID]) REFERENCES [Staff] ([StaffID]),
        CONSTRAINT [FK_Timetable_Subject] FOREIGN KEY ([SubjectID]) REFERENCES [Subject] ([SubjectID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [AssessmentResult] (
        [ResultID] int NOT NULL IDENTITY,
        [AssessmentID] int NOT NULL,
        [StudentID] int NOT NULL,
        [Mark] decimal(5,2) NULL,
        [RecordedAt] datetime2 NOT NULL CONSTRAINT [DF_Result_RecordedAt] DEFAULT ((sysutcdatetime())),
        CONSTRAINT [PK_AssessmentResult] PRIMARY KEY ([ResultID]),
        CONSTRAINT [FK_Result_Assessment] FOREIGN KEY ([AssessmentID]) REFERENCES [Assessment] ([AssessmentID]) ON DELETE CASCADE,
        CONSTRAINT [FK_Result_Student] FOREIGN KEY ([StudentID]) REFERENCES [Student] ([StudentID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [AttendanceRecord] (
        [AttendanceID] int NOT NULL IDENTITY,
        [StudentID] int NOT NULL,
        [AttendanceDate] date NOT NULL,
        [StatusID] tinyint NOT NULL,
        [Remarks] nvarchar(500) NULL,
        [RecordedByStaffID] int NULL,
        CONSTRAINT [PK_Attendance] PRIMARY KEY ([AttendanceID]),
        CONSTRAINT [FK_Attendance_Staff] FOREIGN KEY ([RecordedByStaffID]) REFERENCES [Staff] ([StaffID]) ON DELETE SET NULL,
        CONSTRAINT [FK_Attendance_Status] FOREIGN KEY ([StatusID]) REFERENCES [AttendanceStatus] ([StatusID]),
        CONSTRAINT [FK_Attendance_Student] FOREIGN KEY ([StudentID]) REFERENCES [Student] ([StudentID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [Incident] (
        [IncidentID] int NOT NULL IDENTITY,
        [StudentID] int NOT NULL,
        [CategoryID] tinyint NOT NULL,
        [Description] nvarchar(2000) NOT NULL,
        [Severity] tinyint NOT NULL,
        [ReportedByStaffID] int NULL,
        [OccurredAt] datetime2 NOT NULL,
        [Status] nvarchar(30) NOT NULL DEFAULT N'Open',
        [Resolution] nvarchar(2000) NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT ((sysutcdatetime())),
        CONSTRAINT [PK_Incident] PRIMARY KEY ([IncidentID]),
        CONSTRAINT [FK_Incident_Category] FOREIGN KEY ([CategoryID]) REFERENCES [WellnessCategory] ([CategoryID]),
        CONSTRAINT [FK_Incident_Staff] FOREIGN KEY ([ReportedByStaffID]) REFERENCES [Staff] ([StaffID]) ON DELETE SET NULL,
        CONSTRAINT [FK_Incident_Student] FOREIGN KEY ([StudentID]) REFERENCES [Student] ([StudentID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [Invoice] (
        [InvoiceID] int NOT NULL IDENTITY,
        [InvoiceNumber] nvarchar(30) NOT NULL,
        [StudentID] int NOT NULL,
        [FeeTypeID] tinyint NOT NULL,
        [Description] nvarchar(200) NULL,
        [Amount] decimal(10,2) NOT NULL,
        [AmountPaid] decimal(10,2) NOT NULL,
        [IssueDate] date NOT NULL,
        [DueDate] date NOT NULL,
        [AcademicYear] smallint NOT NULL,
        [Term] nvarchar(20) NULL,
        [StatusID] tinyint NOT NULL CONSTRAINT [DF_Invoice_Status] DEFAULT CAST(1 AS tinyint),
        [Notes] nvarchar(500) NULL,
        [CreatedAt] datetime2 NOT NULL CONSTRAINT [DF_Invoice_CreatedAt] DEFAULT ((sysutcdatetime())),
        [ModifiedAt] datetime2 NULL,
        CONSTRAINT [PK_Invoice] PRIMARY KEY ([InvoiceID]),
        CONSTRAINT [FK_Invoice_FeeType] FOREIGN KEY ([FeeTypeID]) REFERENCES [FeeType] ([FeeTypeID]),
        CONSTRAINT [FK_Invoice_Status] FOREIGN KEY ([StatusID]) REFERENCES [PaymentStatus] ([StatusID]),
        CONSTRAINT [FK_Invoice_Student] FOREIGN KEY ([StudentID]) REFERENCES [Student] ([StudentID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [ParentStudent] (
        [ParentID] int NOT NULL,
        [StudentID] int NOT NULL,
        CONSTRAINT [PK_ParentStudent] PRIMARY KEY ([ParentID], [StudentID]),
        CONSTRAINT [FK_ParentStudent_Parent] FOREIGN KEY ([ParentID]) REFERENCES [Parent] ([ParentID]) ON DELETE CASCADE,
        CONSTRAINT [FK_ParentStudent_Student] FOREIGN KEY ([StudentID]) REFERENCES [Student] ([StudentID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [ReportCard] (
        [ReportCardID] int NOT NULL IDENTITY,
        [StudentID] int NOT NULL,
        [Term] nvarchar(20) NOT NULL,
        [AcademicYear] smallint NOT NULL,
        [StatusID] tinyint NOT NULL DEFAULT CAST(1 AS tinyint),
        [OverallAverage] decimal(5,2) NULL,
        [OverallPosition] int NULL,
        [ClassSize] int NULL,
        [TeacherComment] nvarchar(1000) NULL,
        [PrincipalComment] nvarchar(1000) NULL,
        [PublishedAt] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT ((sysutcdatetime())),
        [ModifiedAt] datetime2 NULL,
        CONSTRAINT [PK_ReportCard] PRIMARY KEY ([ReportCardID]),
        CONSTRAINT [FK_ReportCard_Status] FOREIGN KEY ([StatusID]) REFERENCES [ReportCardStatus] ([StatusID]),
        CONSTRAINT [FK_ReportCard_Student] FOREIGN KEY ([StudentID]) REFERENCES [Student] ([StudentID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [StudentAddress] (
        [StudentID] int NOT NULL,
        [AddressID] int NOT NULL,
        [IsPrimary] bit NOT NULL CONSTRAINT [DF_StudentAddress_IsPrimary] DEFAULT CAST(0 AS bit),
        CONSTRAINT [PK_StudentAddress] PRIMARY KEY ([StudentID], [AddressID]),
        CONSTRAINT [FK_StudentAddress_ParentAddress] FOREIGN KEY ([AddressID]) REFERENCES [ParentAddress] ([AddressID]) ON DELETE CASCADE,
        CONSTRAINT [FK_StudentAddress_Student] FOREIGN KEY ([StudentID]) REFERENCES [Student] ([StudentID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [StudentConsent] (
        [ConsentID] int NOT NULL IDENTITY,
        [StudentID] int NOT NULL,
        [ConsentTypeID] tinyint NOT NULL,
        [ConsentVersion] int NOT NULL CONSTRAINT [DF_StudentConsent_Version] DEFAULT 1,
        [SignedAt] datetime2 NOT NULL CONSTRAINT [DF_StudentConsent_SignedAt] DEFAULT ((sysutcdatetime())),
        [SignedByParentID] int NULL,
        [IpAddress] nvarchar(45) NULL,
        [Notes] nvarchar(500) NULL,
        [RevokedAt] datetime2 NULL,
        [RevokedReason] nvarchar(500) NULL,
        [SignedYear] AS (datepart(year,[SignedAt])) PERSISTED,
        CONSTRAINT [PK_StudentConsent] PRIMARY KEY ([ConsentID]),
        CONSTRAINT [FK_StudentConsent_Parent] FOREIGN KEY ([SignedByParentID]) REFERENCES [Parent] ([ParentID]),
        CONSTRAINT [FK_StudentConsent_Student] FOREIGN KEY ([StudentID]) REFERENCES [Student] ([StudentID]) ON DELETE CASCADE,
        CONSTRAINT [FK_StudentConsent_Type] FOREIGN KEY ([ConsentTypeID]) REFERENCES [ConsentType] ([ConsentTypeID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [StudentSubject] (
        [StudentID] int NOT NULL,
        [SubjectID] int NOT NULL,
        [EnrolledOn] datetime2 NOT NULL CONSTRAINT [DF_StudentSubject_EnrolledOn] DEFAULT ((sysutcdatetime())),
        [GroupName] nvarchar(50) NULL,
        CONSTRAINT [PK_StudentSubject] PRIMARY KEY ([StudentID], [SubjectID]),
        CONSTRAINT [FK_StudentSubject_Student] FOREIGN KEY ([StudentID]) REFERENCES [Student] ([StudentID]) ON DELETE CASCADE,
        CONSTRAINT [FK_StudentSubject_Subject] FOREIGN KEY ([SubjectID]) REFERENCES [Subject] ([SubjectID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [SupportNote] (
        [SupportNoteID] int NOT NULL IDENTITY,
        [StudentID] int NOT NULL,
        [AuthorStaffID] int NOT NULL,
        [CategoryID] tinyint NULL,
        [NoteText] nvarchar(2000) NOT NULL,
        [Visibility] nvarchar(30) NOT NULL CONSTRAINT [DF_SupportNote_Visibility] DEFAULT N'Staff',
        [CreatedAt] datetime2 NOT NULL CONSTRAINT [DF_SupportNote_CreatedAt] DEFAULT ((sysutcdatetime())),
        [ModifiedAt] datetime2 NULL,
        CONSTRAINT [PK_SupportNote] PRIMARY KEY ([SupportNoteID]),
        CONSTRAINT [FK_SupportNote_Category] FOREIGN KEY ([CategoryID]) REFERENCES [WellnessCategory] ([CategoryID]),
        CONSTRAINT [FK_SupportNote_Staff] FOREIGN KEY ([AuthorStaffID]) REFERENCES [Staff] ([StaffID]),
        CONSTRAINT [FK_SupportNote_Student] FOREIGN KEY ([StudentID]) REFERENCES [Student] ([StudentID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [TeacherComment] (
        [CommentID] int NOT NULL IDENTITY,
        [StudentID] int NOT NULL,
        [StaffID] int NOT NULL,
        [CommentText] nvarchar(1000) NOT NULL,
        [CommentDate] date NOT NULL,
        [CreatedAt] datetime2 NOT NULL CONSTRAINT [DF_Comment_CreatedAt] DEFAULT ((sysutcdatetime())),
        [ModifiedAt] datetime2 NULL,
        CONSTRAINT [PK_TeacherComment] PRIMARY KEY ([CommentID]),
        CONSTRAINT [FK_Comment_Staff] FOREIGN KEY ([StaffID]) REFERENCES [Staff] ([StaffID]),
        CONSTRAINT [FK_Comment_Student] FOREIGN KEY ([StudentID]) REFERENCES [Student] ([StudentID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [WellnessCheckin] (
        [CheckinID] int NOT NULL IDENTITY,
        [StudentID] int NOT NULL,
        [CategoryID] tinyint NOT NULL,
        [MoodScore] tinyint NOT NULL,
        [Notes] nvarchar(1000) NULL,
        [RecordedByStaffID] int NULL,
        [RecordedAt] datetime2 NOT NULL CONSTRAINT [DF_WellnessCheckin_RecordedAt] DEFAULT ((sysutcdatetime())),
        [IsPrivate] bit NOT NULL,
        CONSTRAINT [PK_WellnessCheckin] PRIMARY KEY ([CheckinID]),
        CONSTRAINT [FK_WellnessCheckin_Category] FOREIGN KEY ([CategoryID]) REFERENCES [WellnessCategory] ([CategoryID]),
        CONSTRAINT [FK_WellnessCheckin_Staff] FOREIGN KEY ([RecordedByStaffID]) REFERENCES [Staff] ([StaffID]) ON DELETE SET NULL,
        CONSTRAINT [FK_WellnessCheckin_Student] FOREIGN KEY ([StudentID]) REFERENCES [Student] ([StudentID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [Payment] (
        [PaymentID] int NOT NULL IDENTITY,
        [PaymentReference] nvarchar(50) NOT NULL,
        [InvoiceID] int NOT NULL,
        [Amount] decimal(10,2) NOT NULL,
        [PaidOn] datetime2 NOT NULL,
        [MethodID] tinyint NOT NULL,
        [StatusID] tinyint NOT NULL CONSTRAINT [DF_Payment_Status] DEFAULT CAST(2 AS tinyint),
        [ExternalReference] nvarchar(100) NULL,
        [ReceivedByStaffID] int NULL,
        [Notes] nvarchar(500) NULL,
        [CreatedAt] datetime2 NOT NULL CONSTRAINT [DF_Payment_CreatedAt] DEFAULT ((sysutcdatetime())),
        CONSTRAINT [PK_Payment] PRIMARY KEY ([PaymentID]),
        CONSTRAINT [FK_Payment_Invoice] FOREIGN KEY ([InvoiceID]) REFERENCES [Invoice] ([InvoiceID]),
        CONSTRAINT [FK_Payment_Method] FOREIGN KEY ([MethodID]) REFERENCES [PaymentMethod] ([MethodID]),
        CONSTRAINT [FK_Payment_Staff] FOREIGN KEY ([ReceivedByStaffID]) REFERENCES [Staff] ([StaffID]) ON DELETE SET NULL,
        CONSTRAINT [FK_Payment_Status] FOREIGN KEY ([StatusID]) REFERENCES [PaymentStatus] ([StatusID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [ReportCardSubject] (
        [ReportCardSubjectID] int NOT NULL IDENTITY,
        [ReportCardID] int NOT NULL,
        [SubjectID] int NOT NULL,
        [Mark] decimal(5,2) NULL,
        [Percentage] decimal(5,2) NULL,
        [Letter] nvarchar(3) NULL,
        [Status] nvarchar(30) NOT NULL CONSTRAINT [DF_RCS_Status] DEFAULT N'Pending',
        [TeacherComment] nvarchar(500) NULL,
        CONSTRAINT [PK_ReportCardSubject] PRIMARY KEY ([ReportCardSubjectID]),
        CONSTRAINT [FK_ReportCardSubject_ReportCard] FOREIGN KEY ([ReportCardID]) REFERENCES [ReportCard] ([ReportCardID]) ON DELETE CASCADE,
        CONSTRAINT [FK_ReportCardSubject_Subject] FOREIGN KEY ([SubjectID]) REFERENCES [Subject] ([SubjectID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE TABLE [ProofOfPayment] (
        [ProofID] int NOT NULL IDENTITY,
        [PaymentID] int NOT NULL,
        [FileName] nvarchar(255) NOT NULL,
        [FilePath] nvarchar(500) NOT NULL,
        [ContentType] nvarchar(100) NOT NULL,
        [UploadedAt] datetime2 NOT NULL CONSTRAINT [DF_ProofOfPayment_UploadedAt] DEFAULT ((sysutcdatetime())),
        [IsVerified] bit NOT NULL,
        CONSTRAINT [PK_ProofOfPayment] PRIMARY KEY ([ProofID]),
        CONSTRAINT [FK_ProofOfPayment_Payment] FOREIGN KEY ([PaymentID]) REFERENCES [Payment] ([PaymentID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_AppUser_FullName] ON [AppUser] ([FullName]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_AppUser_Role_Active] ON [AppUser] ([UserRole], [IsActive]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_AppUser_Email] ON [AppUser] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_AppUser_Username] ON [AppUser] ([Username]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Assessment_CreatedByStaff] ON [Assessment] ([CreatedByStaffID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Assessment_Date] ON [Assessment] ([AssessmentDate] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Assessment_GradeID] ON [Assessment] ([GradeID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Assessment_GradeSubject_Status] ON [Assessment] ([GradeID], [SubjectID], [AssessmentStatusID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Assessment_StatusID] ON [Assessment] ([AssessmentStatusID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Assessment_SubjectID] ON [Assessment] ([SubjectID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Assessment_TypeID] ON [Assessment] ([AssessmentTypeID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_AssessmentResult_Student] ON [AssessmentResult] ([StudentID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Result_AssessmentStudent] ON [AssessmentResult] ([AssessmentID], [StudentID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_AssessmentStatus_Code] ON [AssessmentStatus] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_AssessmentType_Code] ON [AssessmentType] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Attendance_Date] ON [AttendanceRecord] ([AttendanceDate] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Attendance_Status] ON [AttendanceRecord] ([StatusID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Attendance_Student_Date] ON [AttendanceRecord] ([StudentID], [AttendanceDate] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_AttendanceRecord_RecordedByStaffID] ON [AttendanceRecord] ([RecordedByStaffID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Attendance_StudentDate] ON [AttendanceRecord] ([StudentID], [AttendanceDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_AttendanceStatus_Code] ON [AttendanceStatus] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_AuditLog_ChangedAt] ON [AuditLog] ([ChangedAt] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_AuditLog_ChangedBy] ON [AuditLog] ([ChangedBy]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_AuditLog_Table_Row] ON [AuditLog] ([TableName], [RowID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_CalendarEvent_CreatedByStaffID] ON [CalendarEvent] ([CreatedByStaffID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_ConsentType_Code] ON [ConsentType] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_FeeType_Code] ON [FeeType] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Grade_ClassTeacherStaffID] ON [Grade] ([ClassTeacherStaffID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Grade_LevelSymbol] ON [Grade] ([GradeLevel], [ClassSymbol]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_GradeSubject_Subject] ON [GradeSubject] ([SubjectID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Homework_DueDate] ON [Homework] ([DueDate] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Homework_GradeID] ON [Homework] ([GradeID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Homework_Staff] ON [Homework] ([AssignedByStaffID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Homework_SubjectID] ON [Homework] ([SubjectID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Incident_CategoryID] ON [Incident] ([CategoryID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Incident_ReportedByStaffID] ON [Incident] ([ReportedByStaffID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Incident_Severity] ON [Incident] ([Severity] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Incident_Status] ON [Incident] ([Status]) WHERE ([Status]<>''Resolved'')');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Incident_Student] ON [Incident] ([StudentID], [OccurredAt] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Invoice_DueDate] ON [Invoice] ([DueDate]) WHERE ([StatusID] IN ((1), (3), (4)))');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Invoice_FeeTypeID] ON [Invoice] ([FeeTypeID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Invoice_Status] ON [Invoice] ([StatusID]) WHERE ([StatusID]<>(5))');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Invoice_Student] ON [Invoice] ([StudentID], [IssueDate] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Invoice_YearTerm] ON [Invoice] ([AcademicYear] DESC, [Term]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Invoice_Number] ON [Invoice] ([InvoiceNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Media_EventDate] ON [Media] ([EventDate] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Media_GradeID] ON [Media] ([GradeID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Media_StaffID] ON [Media] ([UploadedByStaffID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Notice_DatePosted] ON [Notice] ([DatePosted] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Notice_IsPinned] ON [Notice] ([IsPinned]) WHERE ([IsPinned]=(1))');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Notice_StaffID] ON [Notice] ([StaffID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Parent_IsActive] ON [Parent] ([IsActive]) WHERE ([IsActive]=(1))');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UQ_Parent_IDNumber] ON [Parent] ([IDNumber]) WHERE ([IDNumber] IS NOT NULL)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Parent_UserID] ON [Parent] ([UserID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_ParentAddress_ParentID] ON [ParentAddress] ([ParentID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UQ_ParentAddress_OnePrimary] ON [ParentAddress] ([ParentID]) WHERE ([IsPrimary]=(1))');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_ParentStudent_Student] ON [ParentStudent] ([StudentID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Payment_Date] ON [Payment] ([PaidOn] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Payment_Invoice] ON [Payment] ([InvoiceID], [PaidOn] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Payment_Method] ON [Payment] ([MethodID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Payment_ReceivedByStaffID] ON [Payment] ([ReceivedByStaffID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Payment_StatusID] ON [Payment] ([StatusID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Payment_Reference] ON [Payment] ([PaymentReference]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_PaymentMethod_Code] ON [PaymentMethod] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_PaymentStatus_Code] ON [PaymentStatus] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_ProofOfPayment_PaymentID] ON [ProofOfPayment] ([PaymentID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_ReportCard_StatusID] ON [ReportCard] ([StatusID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_ReportCard_StudentTerm] ON [ReportCard] ([StudentID], [AcademicYear], [Term]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_ReportCardStatus_Code] ON [ReportCardStatus] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_ReportCardSubject_ReportCard] ON [ReportCardSubject] ([ReportCardID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_ReportCardSubject_Subject] ON [ReportCardSubject] ([SubjectID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_ReportCardSubject] ON [ReportCardSubject] ([ReportCardID], [SubjectID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Staff_IsActive] ON [Staff] ([IsActive]) WHERE ([IsActive]=(1))');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Staff_UserID] ON [Staff] ([UserID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_StaffSubject_Grade] ON [StaffSubject] ([GradeID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_StaffSubject_Subject] ON [StaffSubject] ([SubjectID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UQ_StaffSubject_OneHODPerSubject] ON [StaffSubject] ([SubjectID]) WHERE ([IsHOD]=(1))');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UQ_StaffSubject_UniqueAllGrades] ON [StaffSubject] ([StaffID], [SubjectID]) WHERE ([GradeID] IS NULL)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UQ_StaffSubject_UniqueGrade] ON [StaffSubject] ([StaffID], [SubjectID], [GradeID]) WHERE ([GradeID] IS NOT NULL)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Student_GradeID] ON [Student] ([GradeID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Student_IsActive] ON [Student] ([IsActive]) WHERE ([IsActive]=(1))');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Student_WellnessFlag] ON [Student] ([WellnessFlag]) WHERE ([WellnessFlag]=(1))');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UQ_Student_IDNumber] ON [Student] ([IDNumber]) WHERE ([IDNumber] IS NOT NULL)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Student_UserID] ON [Student] ([UserID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_StudentAddress_AddressID] ON [StudentAddress] ([AddressID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UQ_StudentAddress_OnePrimary] ON [StudentAddress] ([StudentID]) WHERE ([IsPrimary]=(1))');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_StudentConsent_Current] ON [StudentConsent] ([ConsentTypeID], [StudentID], [SignedAt] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_StudentConsent_IpAddress] ON [StudentConsent] ([IpAddress]) WHERE ([IpAddress] IS NOT NULL)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_StudentConsent_SignedByParentID] ON [StudentConsent] ([SignedByParentID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UQ_StudentConsent_CurrentYear] ON [StudentConsent] ([StudentID], [ConsentTypeID], [SignedYear]) WHERE ([RevokedAt] IS NULL)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_StudentSubject_EnrolledOn] ON [StudentSubject] ([EnrolledOn]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_StudentSubject_Subject] ON [StudentSubject] ([SubjectID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Subject_SubjectType] ON [Subject] ([SubjectType]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_SupportNote_AuthorStaffID] ON [SupportNote] ([AuthorStaffID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_SupportNote_CategoryID] ON [SupportNote] ([CategoryID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_SupportNote_Student] ON [SupportNote] ([StudentID], [CreatedAt] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_SupportNote_Visibility] ON [SupportNote] ([Visibility], [CreatedAt] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Comment_Staff] ON [TeacherComment] ([StaffID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Comment_Student] ON [TeacherComment] ([StudentID], [CommentDate] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Timetable_DayPeriod] ON [Timetable] ([DayOfWeek], [Period]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Timetable_LocationID] ON [Timetable] ([LocationID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Timetable_StaffID] ON [Timetable] ([StaffID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_Timetable_SubjectID] ON [Timetable] ([SubjectID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Timetable_GradeSlot] ON [Timetable] ([GradeID], [DayOfWeek], [Period]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UQ_Timetable_LocationSlot] ON [Timetable] ([LocationID], [DayOfWeek], [Period]) WHERE ([LocationID] IS NOT NULL)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_Timetable_StaffSlot] ON [Timetable] ([StaffID], [DayOfWeek], [Period]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE UNIQUE INDEX [UQ_WellnessCategory_Code] ON [WellnessCategory] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_WellnessCheckin_Category] ON [WellnessCheckin] ([CategoryID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_WellnessCheckin_Recent] ON [WellnessCheckin] ([RecordedAt] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_WellnessCheckin_RecordedByStaffID] ON [WellnessCheckin] ([RecordedByStaffID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    CREATE INDEX [IX_WellnessCheckin_Student] ON [WellnessCheckin] ([StudentID], [RecordedAt] DESC);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074143_DBMigration'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261102074143_DBMigration', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261102074418_FixStudentAndGroupNames'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261102074418_FixStudentAndGroupNames', N'10.0.14');
END;

COMMIT;
GO


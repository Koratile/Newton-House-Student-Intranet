/* ============================================================
   NewtonHouse — Student Wellness add-on
   Additive only: creates new tables, adds columns to Student,
   creates views. Does NOT touch existing tables except Student.
   Safe to re-run (idempotent via IF NOT EXISTS checks).
   ============================================================ */

USE NewtonHouse;
GO
/* ============================================================
   STUDENT WELLNESS
   ============================================================ */
USE NewtonHouse
-- Wellness check-in types (Wellbeing, Academic stress, Bullying, etc.)
CREATE TABLE WellnessCategory (
    CategoryID   tinyint      NOT NULL,
    Code         nvarchar(30) NOT NULL,
    DisplayName  nvarchar(60) NOT NULL,
    SortOrder    smallint     NOT NULL DEFAULT (0),
    CONSTRAINT PK_WellnessCategory PRIMARY KEY (CategoryID),
    CONSTRAINT UQ_WellnessCategory_Code UNIQUE (Code)
);
INSERT INTO WellnessCategory (CategoryID, Code, DisplayName, SortOrder) VALUES
    (1,'Wellbeing',      'General wellbeing',         1),
    (2,'Academic',       'Academic stress',            2),
    (3,'Social',         'Social / peer relationships', 3),
    (4,'Bullying',       'Bullying concern',           4),
    (5,'Medical',        'Medical / physical health',  5),
    (6,'Attendance',     'Attendance concern',         6);

-- Periodic wellness check-ins
CREATE TABLE WellnessCheckin (
    CheckinID    int           IDENTITY(1,1) NOT NULL,
    StudentID    int           NOT NULL,
    CategoryID   tinyint       NOT NULL,
    MoodScore    tinyint       NOT NULL,              -- 1 = struggling, 5 = thriving
    Notes        nvarchar(1000) NULL,
    RecordedByStaffID int      NULL,
    RecordedAt   datetime2     NOT NULL DEFAULT (SYSUTCDATETIME()),
    IsPrivate    bit           NOT NULL DEFAULT (0),  -- visible only to counsellors/HOD
    CONSTRAINT PK_WellnessCheckin PRIMARY KEY (CheckinID),
    CONSTRAINT FK_WellnessCheckin_Student  FOREIGN KEY (StudentID)    REFERENCES Student (StudentID) ON DELETE CASCADE,
    CONSTRAINT FK_WellnessCheckin_Category FOREIGN KEY (CategoryID)   REFERENCES WellnessCategory (CategoryID),
    CONSTRAINT FK_WellnessCheckin_Staff    FOREIGN KEY (RecordedByStaffID) REFERENCES Staff (StaffID) ON DELETE SET NULL,
    CONSTRAINT CK_WellnessCheckin_Mood CHECK (MoodScore BETWEEN 1 AND 5)
);
CREATE INDEX IX_WellnessCheckin_Student ON WellnessCheckin (StudentID, RecordedAt DESC);
CREATE INDEX IX_WellnessCheckin_Category ON WellnessCheckin (CategoryID);

-- Private support notes (counsellor, HOD, principal)
CREATE TABLE SupportNote (
    SupportNoteID   int           IDENTITY(1,1) NOT NULL,
    StudentID       int           NOT NULL,
    AuthorStaffID   int           NOT NULL,
    CategoryID      tinyint       NULL,
    NoteText        nvarchar(2000) NOT NULL,
    Visibility      nvarchar(30)  NOT NULL DEFAULT ('Staff'),  -- 'Staff','HOD','Counsellor','Private'
    CreatedAt       datetime2     NOT NULL DEFAULT (SYSUTCDATETIME()),
    ModifiedAt      datetime2     NULL,
    CONSTRAINT PK_SupportNote PRIMARY KEY (SupportNoteID),
    CONSTRAINT FK_SupportNote_Student FOREIGN KEY (StudentID)     REFERENCES Student (StudentID) ON DELETE CASCADE,
    CONSTRAINT FK_SupportNote_Staff   FOREIGN KEY (AuthorStaffID) REFERENCES Staff (StaffID),
    CONSTRAINT FK_SupportNote_Category FOREIGN KEY (CategoryID)   REFERENCES WellnessCategory (CategoryID),
    CONSTRAINT CK_SupportNote_Visibility CHECK (Visibility IN ('Staff','HOD','Counsellor','Private'))
);
CREATE INDEX IX_SupportNote_Student ON SupportNote (StudentID, CreatedAt DESC);
CREATE INDEX IX_SupportNote_Visibility ON SupportNote (Visibility);

-- Behaviour incidents
CREATE TABLE Incident (
    IncidentID       int           IDENTITY(1,1) NOT NULL,
    StudentID        int           NOT NULL,
    CategoryID       tinyint       NOT NULL,
    Description      nvarchar(2000) NOT NULL,
    Severity         tinyint       NOT NULL,       -- 1 = minor, 5 = severe
    ReportedByStaffID int          NULL,
    OccurredAt       datetime2     NOT NULL,
    Status           nvarchar(30)  NOT NULL DEFAULT ('Open'),  -- Open, Investigating, Resolved
    Resolution       nvarchar(2000) NULL,
    CreatedAt        datetime2     NOT NULL DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_Incident PRIMARY KEY (IncidentID),
    CONSTRAINT FK_Incident_Student FOREIGN KEY (StudentID)         REFERENCES Student (StudentID) ON DELETE CASCADE,
    CONSTRAINT FK_Incident_Category FOREIGN KEY (CategoryID)       REFERENCES WellnessCategory (CategoryID),
    CONSTRAINT FK_Incident_Staff    FOREIGN KEY (ReportedByStaffID) REFERENCES Staff (StaffID) ON DELETE SET NULL,
    CONSTRAINT CK_Incident_Severity CHECK (Severity BETWEEN 1 AND 5),
    CONSTRAINT CK_Incident_Status   CHECK (Status IN ('Open','Investigating','Resolved'))
);
CREATE INDEX IX_Incident_Student ON Incident (StudentID, OccurredAt DESC);
CREATE INDEX IX_Incident_Status  ON Incident (Status) WHERE Status <> 'Resolved';
CREATE INDEX IX_Incident_Severity ON Incident (Severity DESC);

-- Emergency contact / medical alert on Student
ALTER TABLE Student ADD
    MedicalAlert    nvarchar(500) NULL,       -- allergies, chronic conditions, "see Medical consent"
    EmergencyName   nvarchar(150) NULL,
    EmergencyPhone  nvarchar(20)  NULL,
    WellnessFlag    bit           NOT NULL DEFAULT (0);   -- quick "watch list" flag
CREATE INDEX IX_Student_WellnessFlag ON Student (WellnessFlag) WHERE WellnessFlag = 1;
/* ============================================================
   1. WELLNESS CATEGORY (lookup)
   ============================================================ */

IF OBJECT_ID('dbo.WellnessCategory', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.WellnessCategory (
        CategoryID   tinyint      NOT NULL,
        Code         nvarchar(30) NOT NULL,
        DisplayName  nvarchar(60) NOT NULL,
        SortOrder    smallint     NOT NULL CONSTRAINT DF_WellnessCategory_SortOrder DEFAULT (0),
        CONSTRAINT PK_WellnessCategory PRIMARY KEY CLUSTERED (CategoryID),
        CONSTRAINT UQ_WellnessCategory_Code UNIQUE (Code)
    );

    INSERT INTO dbo.WellnessCategory (CategoryID, Code, DisplayName, SortOrder) VALUES
        (1,'Wellbeing',  'General wellbeing',            1),
        (2,'Academic',   'Academic stress',              2),
        (3,'Social',     'Social / peer relationships',  3),
        (4,'Bullying',   'Bullying concern',             4),
        (5,'Medical',    'Medical / physical health',    5),
        (6,'Attendance', 'Attendance concern',           6),
        (7,'Behaviour',  'Behaviour / discipline',       7);

    PRINT 'Created WellnessCategory + 7 seed rows.';
END
ELSE
    PRINT 'WellnessCategory already exists — skipped.';
GO

/* ============================================================
   2. WELLNESS CHECK-IN (periodic reports)
   ============================================================ */

IF OBJECT_ID('dbo.WellnessCheckin', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.WellnessCheckin (
        CheckinID         int            IDENTITY(1,1) NOT NULL,
        StudentID         int            NOT NULL,
        CategoryID        tinyint        NOT NULL,
        MoodScore         tinyint        NOT NULL,       -- 1 = struggling … 5 = thriving
        Notes             nvarchar(1000) NULL,
        RecordedByStaffID int            NULL,
        RecordedAt        datetime2      NOT NULL CONSTRAINT DF_WellnessCheckin_RecordedAt DEFAULT (SYSUTCDATETIME()),
        IsPrivate         bit            NOT NULL CONSTRAINT DF_WellnessCheckin_IsPrivate DEFAULT (0),
        CONSTRAINT PK_WellnessCheckin PRIMARY KEY CLUSTERED (CheckinID),
        CONSTRAINT FK_WellnessCheckin_Student  FOREIGN KEY (StudentID)         REFERENCES dbo.Student (StudentID)         ON DELETE CASCADE,
        CONSTRAINT FK_WellnessCheckin_Category FOREIGN KEY (CategoryID)        REFERENCES dbo.WellnessCategory (CategoryID),
        CONSTRAINT FK_WellnessCheckin_Staff    FOREIGN KEY (RecordedByStaffID) REFERENCES dbo.Staff (StaffID)             ON DELETE SET NULL,
        CONSTRAINT CK_WellnessCheckin_Mood     CHECK (MoodScore BETWEEN 1 AND 5)
    );

    CREATE INDEX IX_WellnessCheckin_Student  ON dbo.WellnessCheckin (StudentID, RecordedAt DESC);
    CREATE INDEX IX_WellnessCheckin_Category ON dbo.WellnessCheckin (CategoryID);
    CREATE INDEX IX_WellnessCheckin_Recent   ON dbo.WellnessCheckin (RecordedAt DESC) INCLUDE (MoodScore, CategoryID);

    PRINT 'Created WellnessCheckin + indexes.';
END
ELSE
    PRINT 'WellnessCheckin already exists — skipped.';
GO

/* ============================================================
   3. SUPPORT NOTE (private staff notes)
   ============================================================ */

IF OBJECT_ID('dbo.SupportNote', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SupportNote (
        SupportNoteID int            IDENTITY(1,1) NOT NULL,
        StudentID     int            NOT NULL,
        AuthorStaffID int            NOT NULL,
        CategoryID    tinyint        NULL,
        NoteText      nvarchar(2000) NOT NULL,
        Visibility    nvarchar(30)   NOT NULL CONSTRAINT DF_SupportNote_Visibility DEFAULT ('Staff'),
        CreatedAt     datetime2      NOT NULL CONSTRAINT DF_SupportNote_CreatedAt DEFAULT (SYSUTCDATETIME()),
        ModifiedAt    datetime2      NULL,
        CONSTRAINT PK_SupportNote PRIMARY KEY CLUSTERED (SupportNoteID),
        CONSTRAINT FK_SupportNote_Student  FOREIGN KEY (StudentID)     REFERENCES dbo.Student (StudentID) ON DELETE CASCADE,
        CONSTRAINT FK_SupportNote_Staff    FOREIGN KEY (AuthorStaffID) REFERENCES dbo.Staff (StaffID),
        CONSTRAINT FK_SupportNote_Category FOREIGN KEY (CategoryID)    REFERENCES dbo.WellnessCategory (CategoryID),
        CONSTRAINT CK_SupportNote_Visibility CHECK (Visibility IN ('Staff','HOD','Counsellor','Private'))
    );

    CREATE INDEX IX_SupportNote_Student    ON dbo.SupportNote (StudentID, CreatedAt DESC);
    CREATE INDEX IX_SupportNote_Visibility ON dbo.SupportNote (Visibility, CreatedAt DESC);

    PRINT 'Created SupportNote + indexes.';
END
ELSE
    PRINT 'SupportNote already exists — skipped.';
GO

/* ============================================================
   4. INCIDENT (behaviour / discipline)
   ============================================================ */

IF OBJECT_ID('dbo.Incident', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Incident (
        IncidentID         int            IDENTITY(1,1) NOT NULL,
        StudentID          int            NOT NULL,
        CategoryID         tinyint        NOT NULL,
        Description        nvarchar(2000) NOT NULL,
        Severity           tinyint        NOT NULL,      -- 1 minor … 5 severe
        ReportedByStaffID  int            NULL,
        OccurredAt         datetime2      NOT NULL,
        Status             nvarchar(30)   NOT NULL CONSTRAINT DF_Incident_Status DEFAULT ('Open'),
        Resolution         nvarchar(2000) NULL,
        CreatedAt          datetime2      NOT NULL CONSTRAINT DF_Incident_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_Incident PRIMARY KEY CLUSTERED (IncidentID),
        CONSTRAINT FK_Incident_Student  FOREIGN KEY (StudentID)         REFERENCES dbo.Student (StudentID) ON DELETE CASCADE,
        CONSTRAINT FK_Incident_Category FOREIGN KEY (CategoryID)        REFERENCES dbo.WellnessCategory (CategoryID),
        CONSTRAINT FK_Incident_Staff    FOREIGN KEY (ReportedByStaffID) REFERENCES dbo.Staff (StaffID) ON DELETE SET NULL,
        CONSTRAINT CK_Incident_Severity CHECK (Severity BETWEEN 1 AND 5),
        CONSTRAINT CK_Incident_Status   CHECK (Status IN ('Open','Investigating','Resolved'))
    );

    CREATE INDEX IX_Incident_Student  ON dbo.Incident (StudentID, OccurredAt DESC);
    CREATE INDEX IX_Incident_Status   ON dbo.Incident (Status) WHERE Status <> 'Resolved';
    CREATE INDEX IX_Incident_Severity ON dbo.Incident (Severity DESC);

    PRINT 'Created Incident + indexes.';
END
ELSE
    PRINT 'Incident already exists — skipped.';
GO

/* ============================================================
   5. STUDENT — wellness columns
   ============================================================ */

IF COL_LENGTH('dbo.Student', 'MedicalAlert') IS NULL
BEGIN
    ALTER TABLE dbo.Student
        ADD MedicalAlert   nvarchar(500) NULL,
            EmergencyName  nvarchar(150) NULL,
            EmergencyPhone nvarchar(20)  NULL,
            WellnessFlag   bit NOT NULL CONSTRAINT DF_Student_WellnessFlag DEFAULT (0);

    PRINT 'Added wellness columns to Student.';
END
ELSE
    PRINT 'Student wellness columns already exist — skipped.';
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Student_WellnessFlag' AND object_id = OBJECT_ID('dbo.Student'))
BEGIN
    CREATE INDEX IX_Student_WellnessFlag ON dbo.Student (WellnessFlag) WHERE WellnessFlag = 1;
    PRINT 'Created filtered index IX_Student_WellnessFlag.';
END
GO

/* ============================================================
   6. AUDIT TRIGGERS (POPIA trace on sensitive tables)
   ============================================================ */

-- WellnessCheckin audit
IF OBJECT_ID('dbo.trg_WellnessCheckin_Audit', 'TR') IS NULL
BEGIN
    EXEC('
    CREATE TRIGGER dbo.trg_WellnessCheckin_Audit
    ON dbo.WellnessCheckin
    AFTER INSERT, UPDATE, DELETE
    AS
    BEGIN
        SET NOCOUNT ON;
        INSERT INTO dbo.AuditLog (TableName, RowID, Action, ChangedAt, OldValues, NewValues)
        SELECT ''WellnessCheckin'',
               COALESCE(i.CheckinID, d.CheckinID),
               CASE WHEN d.CheckinID IS NULL THEN ''INSERT''
                    WHEN i.CheckinID IS NULL THEN ''DELETE''
                    ELSE ''UPDATE'' END,
               SYSUTCDATETIME(),
               (SELECT d.CheckinID, d.StudentID, d.CategoryID, d.MoodScore, d.IsPrivate FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
               (SELECT i.CheckinID, i.StudentID, i.CategoryID, i.MoodScore, i.IsPrivate FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
        FROM inserted i
        FULL OUTER JOIN deleted d ON i.CheckinID = d.CheckinID;
    END;');
    PRINT 'Created trg_WellnessCheckin_Audit.';
END
GO

-- SupportNote audit
IF OBJECT_ID('dbo.trg_SupportNote_Audit', 'TR') IS NULL
BEGIN
    EXEC('
    CREATE TRIGGER dbo.trg_SupportNote_Audit
    ON dbo.SupportNote
    AFTER INSERT, UPDATE, DELETE
    AS
    BEGIN
        SET NOCOUNT ON;
        INSERT INTO dbo.AuditLog (TableName, RowID, Action, ChangedAt, OldValues, NewValues)
        SELECT ''SupportNote'',
               COALESCE(i.SupportNoteID, d.SupportNoteID),
               CASE WHEN d.SupportNoteID IS NULL THEN ''INSERT''
                    WHEN i.SupportNoteID IS NULL THEN ''DELETE''
                    ELSE ''UPDATE'' END,
               SYSUTCDATETIME(),
               (SELECT d.SupportNoteID, d.StudentID, d.AuthorStaffID, d.Visibility FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
               (SELECT i.SupportNoteID, i.StudentID, i.AuthorStaffID, i.Visibility FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
        FROM inserted i
        FULL OUTER JOIN deleted d ON i.SupportNoteID = d.SupportNoteID;
    END;');
    PRINT 'Created trg_SupportNote_Audit.';
END
GO

-- Incident audit
IF OBJECT_ID('dbo.trg_Incident_Audit', 'TR') IS NULL
BEGIN
    EXEC('
    CREATE TRIGGER dbo.trg_Incident_Audit
    ON dbo.Incident
    AFTER INSERT, UPDATE, DELETE
    AS
    BEGIN
        SET NOCOUNT ON;
        INSERT INTO dbo.AuditLog (TableName, RowID, Action, ChangedAt, OldValues, NewValues)
        SELECT ''Incident'',
               COALESCE(i.IncidentID, d.IncidentID),
               CASE WHEN d.IncidentID IS NULL THEN ''INSERT''
                    WHEN i.IncidentID IS NULL THEN ''DELETE''
                    ELSE ''UPDATE'' END,
               SYSUTCDATETIME(),
               (SELECT d.IncidentID, d.StudentID, d.Severity, d.Status FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
               (SELECT i.IncidentID, i.StudentID, i.Severity, i.Status FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
        FROM inserted i
        FULL OUTER JOIN deleted d ON i.IncidentID = d.IncidentID;
    END;');
    PRINT 'Created trg_Incident_Audit.';
END
GO

/* ============================================================
   7. VIEWS
   ============================================================ */

CREATE OR ALTER VIEW dbo.vw_StudentWellnessSummary AS
SELECT
    s.StudentID,
    u.FullName                                                    AS StudentName,
    s.WellnessFlag,
    CAST(CASE WHEN s.MedicalAlert IS NOT NULL THEN 1 ELSE 0 END AS bit) AS HasMedicalAlert,
    (SELECT COUNT(*) FROM dbo.Incident i
        WHERE i.StudentID = s.StudentID AND i.Status <> 'Resolved')  AS OpenIncidents,
    (SELECT TOP 1 wc.MoodScore FROM dbo.WellnessCheckin wc
        WHERE wc.StudentID = s.StudentID
          AND wc.IsPrivate = 0
        ORDER BY wc.RecordedAt DESC)                              AS LatestMoodScore,
    (SELECT MAX(wc.RecordedAt) FROM dbo.WellnessCheckin wc
        WHERE wc.StudentID = s.StudentID)                         AS LastCheckinAt
FROM dbo.Student s
INNER JOIN dbo.AppUser u ON s.UserID = u.UserID
WHERE s.IsActive = 1;
GO

PRINT 'Created vw_StudentWellnessSummary.';
GO

/* ============================================================
   8. SEED — one example per category, one incident, one note
   ============================================================ */

-- Only seed if the student exists and no wellness data exists yet
IF EXISTS (SELECT 1 FROM dbo.Student)
   AND NOT EXISTS (SELECT 1 FROM dbo.WellnessCheckin)
BEGIN
    DECLARE @firstStudent int = (SELECT TOP 1 StudentID FROM dbo.Student ORDER BY StudentID);

    INSERT INTO dbo.WellnessCheckin (StudentID, CategoryID, MoodScore, Notes, IsPrivate)
    VALUES
        (@firstStudent, 1, 4, 'Settling in well after term break.', 0),
        (@firstStudent, 2, 3, 'Struggling with the upcoming maths exam.', 0),
        (@firstStudent, 3, 4, 'Positive peer interactions this week.', 0);

    INSERT INTO dbo.Incident (StudentID, CategoryID, Description, Severity, OccurredAt, Status)
    VALUES (@firstStudent, 7, 'Late to class three times this week.', 2, SYSUTCDATETIME(), 'Open');

    INSERT INTO dbo.SupportNote (StudentID, AuthorStaffID, CategoryID, NoteText, Visibility)
    SELECT TOP 1 @firstStudent, s.StaffID, 2,
        'Watch academic load this term — recommend check-in with class teacher.', 'Staff'
    FROM dbo.Staff s
    WHERE s.JobRole = 'Teacher'
      AND EXISTS (SELECT 1 FROM dbo.Staff);

    PRINT 'Seeded example wellness data for one student.';
END
ELSE
    PRINT 'Skipped wellness seed (no students or already seeded).';
GO

/* ============================================================
   9. VERIFICATION
   ============================================================ */

DECLARE @wc  int = (SELECT COUNT(*) FROM dbo.WellnessCategory);
DECLARE @ci  int = (SELECT COUNT(*) FROM dbo.WellnessCheckin);
DECLARE @sn  int = (SELECT COUNT(*) FROM dbo.SupportNote);
DECLARE @inc int = (SELECT COUNT(*) FROM dbo.Incident);
DECLARE @vw  int = (SELECT COUNT(*) FROM dbo.vw_StudentWellnessSummary);

PRINT '';
PRINT '=== Student Wellness schema applied ===';
PRINT 'WellnessCategory rows: ' + CAST(@wc  AS varchar(10));
PRINT 'WellnessCheckin rows:  ' + CAST(@ci  AS varchar(10));
PRINT 'SupportNote rows:      ' + CAST(@sn  AS varchar(10));
PRINT 'Incident rows:         ' + CAST(@inc AS varchar(10));
PRINT 'Wellness summary rows: ' + CAST(@vw  AS varchar(10));
GO

/* ============================================================
   NewtonHouse — Payments / Fees add-on
   Additive only. Safe to re-run (idempotent).
   ============================================================ */

USE NewtonHouse;
GO

/* ============================================================
   1. PAYMENT STATUS (lookup)
   ============================================================ */

IF OBJECT_ID('dbo.PaymentStatus', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PaymentStatus (
        StatusID    tinyint      NOT NULL,
        Code        nvarchar(20) NOT NULL,
        DisplayName nvarchar(40) NOT NULL,
        SortOrder   smallint     NOT NULL CONSTRAINT DF_PaymentStatus_SortOrder DEFAULT (0),
        CONSTRAINT PK_PaymentStatus PRIMARY KEY CLUSTERED (StatusID),
        CONSTRAINT UQ_PaymentStatus_Code UNIQUE (Code)
    );

    INSERT INTO dbo.PaymentStatus (StatusID, Code, DisplayName, SortOrder) VALUES
        (1,'Pending',   'Pending',   1),
        (2,'Paid',      'Paid',      2),
        (3,'Partial',   'Partial',   3),
        (4,'Overdue',   'Overdue',   4),
        (5,'Cancelled', 'Cancelled', 5),
        (6,'Refunded',  'Refunded',  6);

    PRINT 'Created PaymentStatus.';
END
GO

/* ============================================================
   2. PAYMENT METHOD (lookup)
   ============================================================ */

IF OBJECT_ID('dbo.PaymentMethod', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PaymentMethod (
        MethodID    tinyint      NOT NULL,
        Code        nvarchar(30) NOT NULL,
        DisplayName nvarchar(60) NOT NULL,
        SortOrder   smallint     NOT NULL CONSTRAINT DF_PaymentMethod_SortOrder DEFAULT (0),
        CONSTRAINT PK_PaymentMethod PRIMARY KEY CLUSTERED (MethodID),
        CONSTRAINT UQ_PaymentMethod_Code UNIQUE (Code)
    );

    INSERT INTO dbo.PaymentMethod (MethodID, Code, DisplayName, SortOrder) VALUES
        (1,'EFT',          'EFT / Bank transfer', 1),
        (2,'Card',         'Card',                2),
        (3,'Cash',         'Cash',                3),
        (4,'DebitOrder',   'Debit order',         4),
        (5,'SnapScan',     'SnapScan',            5),
        (6,'Other',        'Other',               6);

    PRINT 'Created PaymentMethod.';
END
GO

/* ============================================================
   3. FEE TYPE (lookup — what the payment is for)
   ============================================================ */

IF OBJECT_ID('dbo.FeeType', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.FeeType (
        FeeTypeID   tinyint      NOT NULL,
        Code        nvarchar(30) NOT NULL,
        DisplayName nvarchar(60) NOT NULL,
        IsRecurring bit          NOT NULL CONSTRAINT DF_FeeType_IsRecurring DEFAULT (0),
        SortOrder   smallint     NOT NULL CONSTRAINT DF_FeeType_SortOrder DEFAULT (0),
        CONSTRAINT PK_FeeType PRIMARY KEY CLUSTERED (FeeTypeID),
        CONSTRAINT UQ_FeeType_Code UNIQUE (Code)
    );

    INSERT INTO dbo.FeeType (FeeTypeID, Code, DisplayName, IsRecurring, SortOrder) VALUES
        (1,'Tuition',      'Tuition',                 1, 1),
        (2,'Registration', 'Registration',            0, 2),
        (3,'Uniform',      'Uniform',                 0, 3),
        (4,'Textbook',     'Textbooks & stationery',  0, 4),
        (5,'Trip',         'Trip / excursion',        0, 5),
        (6,'Sports',       'Sports & activities',     0, 6),
        (7,'Aftercare',    'Aftercare',               1, 7),
        (8,'Other',        'Other',                   0, 8);

    PRINT 'Created FeeType.';
END
GO

/* ============================================================
   4. INVOICE (what a student owes for a period)
   ============================================================ */

IF OBJECT_ID('dbo.Invoice', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Invoice (
        InvoiceID        int            IDENTITY(1,1) NOT NULL,
        InvoiceNumber    nvarchar(30)   NOT NULL,          -- e.g. INV-2026-0001
        StudentID        int            NOT NULL,
        FeeTypeID        tinyint        NOT NULL,
        Description      nvarchar(200)  NULL,
        Amount           decimal(10,2)  NOT NULL,
        AmountPaid       decimal(10,2)  NOT NULL CONSTRAINT DF_Invoice_AmountPaid DEFAULT (0),
        IssueDate        date           NOT NULL,
        DueDate          date           NOT NULL,
        AcademicYear     smallint       NOT NULL,
        Term             nvarchar(20)   NULL,
        StatusID         tinyint        NOT NULL CONSTRAINT DF_Invoice_Status DEFAULT (1),  -- Pending
        Notes            nvarchar(500)  NULL,
        CreatedAt        datetime2      NOT NULL CONSTRAINT DF_Invoice_CreatedAt DEFAULT (SYSUTCDATETIME()),
        ModifiedAt       datetime2      NULL,
        CONSTRAINT PK_Invoice PRIMARY KEY CLUSTERED (InvoiceID),
        CONSTRAINT UQ_Invoice_Number UNIQUE (InvoiceNumber),
        CONSTRAINT FK_Invoice_Student FOREIGN KEY (StudentID) REFERENCES dbo.Student (StudentID),
        CONSTRAINT FK_Invoice_FeeType FOREIGN KEY (FeeTypeID) REFERENCES dbo.FeeType (FeeTypeID),
        CONSTRAINT FK_Invoice_Status  FOREIGN KEY (StatusID)  REFERENCES dbo.PaymentStatus (StatusID),
        CONSTRAINT CK_Invoice_Amount   CHECK (Amount > 0),
        CONSTRAINT CK_Invoice_Paid     CHECK (AmountPaid >= 0 AND AmountPaid <= Amount),
        CONSTRAINT CK_Invoice_Due      CHECK (DueDate >= IssueDate)
    );

    CREATE INDEX IX_Invoice_Student    ON dbo.Invoice (StudentID, IssueDate DESC);
    CREATE INDEX IX_Invoice_Status     ON dbo.Invoice (StatusID) WHERE StatusID <> 5;
    CREATE INDEX IX_Invoice_DueDate    ON dbo.Invoice (DueDate)  WHERE StatusID IN (1,3,4);
    CREATE INDEX IX_Invoice_YearTerm   ON dbo.Invoice (AcademicYear DESC, Term);

    PRINT 'Created Invoice + indexes.';
END
GO

/* ============================================================
   5. PAYMENT (money actually received)
   ============================================================ */

IF OBJECT_ID('dbo.Payment', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Payment (
        PaymentID       int            IDENTITY(1,1) NOT NULL,
        PaymentReference nvarchar(50)  NOT NULL,           -- e.g. PAY-2026-0001
        InvoiceID       int            NOT NULL,
        Amount          decimal(10,2)  NOT NULL,
        PaidOn          datetime2      NOT NULL,
        MethodID        tinyint        NOT NULL,
        StatusID        tinyint        NOT NULL CONSTRAINT DF_Payment_Status DEFAULT (2),  -- Paid
        ExternalReference nvarchar(100) NULL,              -- bank ref, card auth code
        ReceivedByStaffID int          NULL,
        Notes           nvarchar(500)  NULL,
        CreatedAt       datetime2      NOT NULL CONSTRAINT DF_Payment_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_Payment PRIMARY KEY CLUSTERED (PaymentID),
        CONSTRAINT UQ_Payment_Reference UNIQUE (PaymentReference),
        CONSTRAINT FK_Payment_Invoice  FOREIGN KEY (InvoiceID)         REFERENCES dbo.Invoice (InvoiceID),
        CONSTRAINT FK_Payment_Method   FOREIGN KEY (MethodID)          REFERENCES dbo.PaymentMethod (MethodID),
        CONSTRAINT FK_Payment_Status   FOREIGN KEY (StatusID)          REFERENCES dbo.PaymentStatus (StatusID),
        CONSTRAINT FK_Payment_Staff    FOREIGN KEY (ReceivedByStaffID) REFERENCES dbo.Staff (StaffID) ON DELETE SET NULL,
        CONSTRAINT CK_Payment_Amount CHECK (Amount > 0)
    );

    CREATE INDEX IX_Payment_Invoice ON dbo.Payment (InvoiceID, PaidOn DESC);
    CREATE INDEX IX_Payment_Date    ON dbo.Payment (PaidOn DESC);
    CREATE INDEX IX_Payment_Method  ON dbo.Payment (MethodID);

    PRINT 'Created Payment + indexes.';
END
GO

/* ============================================================
   6. TRIGGER — keep Invoice.AmountPaid & Status in sync
   ============================================================ */

IF OBJECT_ID('dbo.trg_Payment_UpdateInvoice', 'TR') IS NULL
BEGIN
    EXEC('
    CREATE TRIGGER dbo.trg_Payment_UpdateInvoice
    ON dbo.Payment
    AFTER INSERT, UPDATE, DELETE
    AS
    BEGIN
        SET NOCOUNT ON;

        ;WITH TouchedInvoices AS (
            SELECT InvoiceID FROM inserted
            UNION
            SELECT InvoiceID FROM deleted
        )
        UPDATE i
        SET AmountPaid = ISNULL((
                SELECT SUM(p.Amount)
                FROM dbo.Payment p
                WHERE p.InvoiceID = i.InvoiceID
                  AND p.StatusID = 2   -- Paid
            ), 0),
            StatusID = CASE
                WHEN ISNULL((
                        SELECT SUM(p.Amount) FROM dbo.Payment p
                        WHERE p.InvoiceID = i.InvoiceID AND p.StatusID = 2
                     ), 0) >= i.Amount       THEN 2   -- Paid
                WHEN ISNULL((
                        SELECT SUM(p.Amount) FROM dbo.Payment p
                        WHERE p.InvoiceID = i.InvoiceID AND p.StatusID = 2
                     ), 0) > 0               THEN 3   -- Partial
                WHEN i.DueDate < CAST(SYSUTCDATETIME() AS date) THEN 4  -- Overdue
                ELSE 1                                 -- Pending
            END,
            ModifiedAt = SYSUTCDATETIME()
        FROM dbo.Invoice i
        INNER JOIN TouchedInvoices t ON i.InvoiceID = t.InvoiceID;
    END;');
    PRINT 'Created trg_Payment_UpdateInvoice.';
END
GO

/* ============================================================
   7. AUDIT TRIGGERS
   ============================================================ */

IF OBJECT_ID('dbo.trg_Invoice_Audit', 'TR') IS NULL
BEGIN
    EXEC('
    CREATE TRIGGER dbo.trg_Invoice_Audit
    ON dbo.Invoice
    AFTER INSERT, UPDATE, DELETE
    AS
    BEGIN
        SET NOCOUNT ON;
        INSERT INTO dbo.AuditLog (TableName, RowID, Action, ChangedAt, OldValues, NewValues)
        SELECT ''Invoice'',
               COALESCE(i.InvoiceID, d.InvoiceID),
               CASE WHEN d.InvoiceID IS NULL THEN ''INSERT''
                    WHEN i.InvoiceID IS NULL THEN ''DELETE''
                    ELSE ''UPDATE'' END,
               SYSUTCDATETIME(),
               (SELECT d.InvoiceID, d.StudentID, d.Amount, d.AmountPaid, d.StatusID FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
               (SELECT i.InvoiceID, i.StudentID, i.Amount, i.AmountPaid, i.StatusID FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
        FROM inserted i
        FULL OUTER JOIN deleted d ON i.InvoiceID = d.InvoiceID;
    END;');
END
GO

IF OBJECT_ID('dbo.trg_Payment_Audit', 'TR') IS NULL
BEGIN
    EXEC('
    CREATE TRIGGER dbo.trg_Payment_Audit
    ON dbo.Payment
    AFTER INSERT, UPDATE, DELETE
    AS
    BEGIN
        SET NOCOUNT ON;
        INSERT INTO dbo.AuditLog (TableName, RowID, Action, ChangedAt, OldValues, NewValues)
        SELECT ''Payment'',
               COALESCE(i.PaymentID, d.PaymentID),
               CASE WHEN d.PaymentID IS NULL THEN ''INSERT''
                    WHEN i.PaymentID IS NULL THEN ''DELETE''
                    ELSE ''UPDATE'' END,
               SYSUTCDATETIME(),
               (SELECT d.PaymentID, d.InvoiceID, d.Amount, d.MethodID, d.StatusID FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
               (SELECT i.PaymentID, i.InvoiceID, i.Amount, i.MethodID, i.StatusID FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
        FROM inserted i
        FULL OUTER JOIN deleted d ON i.PaymentID = d.PaymentID;
    END;');
END
GO

/* ============================================================
   8. VIEWS
   ============================================================ */

CREATE OR ALTER VIEW dbo.vw_InvoiceSummary AS
SELECT
    i.InvoiceID,
    i.InvoiceNumber,
    i.StudentID,
    u.FullName                        AS StudentName,
    g.GradeLevel + ' ' + g.ClassSymbol AS GradeName,
    ft.DisplayName                    AS FeeTypeName,
    i.Amount,
    i.AmountPaid,
    i.Amount - i.AmountPaid           AS Balance,
    i.IssueDate,
    i.DueDate,
    i.AcademicYear,
    i.Term,
    ps.Code                           AS StatusCode,
    ps.DisplayName                    AS StatusName,
    CAST(CASE WHEN i.DueDate < CAST(SYSUTCDATETIME() AS date) AND i.StatusID IN (1,3,4)
              THEN 1 ELSE 0 END AS bit) AS IsOverdue
FROM dbo.Invoice i
INNER JOIN dbo.Student s  ON i.StudentID = s.StudentID
INNER JOIN dbo.AppUser u  ON s.UserID    = u.UserID
INNER JOIN dbo.Grade   g  ON s.GradeID   = g.GradeID
INNER JOIN dbo.FeeType ft ON i.FeeTypeID = ft.FeeTypeID
INNER JOIN dbo.PaymentStatus ps ON i.StatusID = ps.StatusID;
GO

CREATE OR ALTER VIEW dbo.vw_StudentBalance AS
SELECT
    s.StudentID,
    u.FullName                        AS StudentName,
    g.GradeLevel + ' ' + g.ClassSymbol AS GradeName,
    COUNT(i.InvoiceID)                AS InvoiceCount,
    SUM(i.Amount)                     AS TotalInvoiced,
    SUM(i.AmountPaid)                 AS TotalPaid,
    SUM(i.Amount - i.AmountPaid)      AS OutstandingBalance,
    SUM(CASE WHEN i.StatusID = 4 THEN 1 ELSE 0 END) AS OverdueCount
FROM dbo.Student s
INNER JOIN dbo.AppUser u  ON s.UserID  = u.UserID
INNER JOIN dbo.Grade   g  ON s.GradeID = g.GradeID
LEFT  JOIN dbo.Invoice i  ON s.StudentID = i.StudentID AND i.StatusID <> 5
WHERE s.IsActive = 1
GROUP BY s.StudentID, u.FullName, g.GradeLevel, g.ClassSymbol;
GO

CREATE OR ALTER VIEW dbo.vw_PaymentHistory AS
SELECT
    p.PaymentID,
    p.PaymentReference,
    i.InvoiceNumber,
    i.StudentID,
    u.FullName                        AS StudentName,
    p.Amount,
    p.PaidOn,
    pm.DisplayName                    AS MethodName,
    ps.Code                           AS StatusCode,
    p.ExternalReference,
    st.User.FullName                  AS ReceivedByName
FROM dbo.Payment p
INNER JOIN dbo.Invoice      i  ON p.InvoiceID         = i.InvoiceID
INNER JOIN dbo.Student      s  ON i.StudentID         = s.StudentID
INNER JOIN dbo.AppUser      u  ON s.UserID            = u.UserID
INNER JOIN dbo.PaymentMethod pm ON p.MethodID         = pm.MethodID
INNER JOIN dbo.PaymentStatus ps ON p.StatusID         = ps.StatusID
LEFT  JOIN dbo.Staff        st ON p.ReceivedByStaffID = st.StaffID;
GO

PRINT 'Created payment views.';
GO

/* ============================================================
   9. VERIFICATION
   ============================================================ */

PRINT '';
PRINT '=== Payments schema applied ===';
PRINT 'PaymentStatus:   ' + CAST((SELECT COUNT(*) FROM dbo.PaymentStatus)  AS varchar(10));
PRINT 'PaymentMethod:   ' + CAST((SELECT COUNT(*) FROM dbo.PaymentMethod)  AS varchar(10));
PRINT 'FeeType:         ' + CAST((SELECT COUNT(*) FROM dbo.FeeType)        AS varchar(10));
PRINT 'Invoice rows:    ' + CAST((SELECT COUNT(*) FROM dbo.Invoice)        AS varchar(10));
PRINT 'Payment rows:    ' + CAST((SELECT COUNT(*) FROM dbo.Payment)        AS varchar(10));
GO
USE NewtonHouse;
GO

/* ---------- ReportCardStatus lookup ---------- */

IF OBJECT_ID('dbo.ReportCardStatus', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ReportCardStatus (
        StatusID     tinyint      NOT NULL,
        Code         nvarchar(30) NOT NULL,
        DisplayName  nvarchar(60) NOT NULL,
        SortOrder    smallint     NOT NULL CONSTRAINT DF_RCS_SortOrder DEFAULT (0),
        CONSTRAINT PK_ReportCardStatus PRIMARY KEY CLUSTERED (StatusID),
        CONSTRAINT UQ_ReportCardStatus_Code UNIQUE (Code)
    );

    INSERT INTO dbo.ReportCardStatus (StatusID, Code, DisplayName, SortOrder) VALUES
        (1,'Draft','Draft',1),
        (2,'PendingReview','Pending Review',2),
        (3,'Approved','Approved',3),
        (4,'Published','Published',4),
        (5,'Archived','Archived',5),
        (6,'Withdrawn','Withdrawn',6);

    PRINT 'Created ReportCardStatus.';
END
ELSE
    PRINT 'ReportCardStatus already exists — skipped.';
GO

/* ---------- ReportCard ---------- */

IF OBJECT_ID('dbo.ReportCard', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ReportCard (
        ReportCardID     int           IDENTITY(1,1) NOT NULL,
        StudentID        int           NOT NULL,
        Term             nvarchar(20)  NOT NULL,
        AcademicYear     smallint      NOT NULL,
        StatusID         tinyint       NOT NULL CONSTRAINT DF_ReportCard_Status DEFAULT (1),
        OverallAverage   decimal(5,2)  NULL,
        OverallPosition  int           NULL,
        ClassSize        int           NULL,
        TeacherComment   nvarchar(1000) NULL,
        PrincipalComment nvarchar(1000) NULL,
        PublishedAt      datetime2     NULL,
        CreatedAt        datetime2     NOT NULL CONSTRAINT DF_ReportCard_CreatedAt DEFAULT (SYSUTCDATETIME()),
        ModifiedAt       datetime2     NULL,
        CONSTRAINT PK_ReportCard PRIMARY KEY CLUSTERED (ReportCardID),
        CONSTRAINT FK_ReportCard_Student FOREIGN KEY (StudentID) REFERENCES dbo.Student (StudentID) ON DELETE CASCADE,
        CONSTRAINT FK_ReportCard_Status  FOREIGN KEY (StatusID)  REFERENCES dbo.ReportCardStatus (StatusID),
        CONSTRAINT UQ_ReportCard_StudentTerm UNIQUE (StudentID, AcademicYear, Term),
        CONSTRAINT CK_ReportCard_Term CHECK (Term IN ('Term 1','Term 2','Term 3','Term 4')),
        CONSTRAINT CK_ReportCard_Year CHECK (AcademicYear BETWEEN 2000 AND 2100)
    );

    CREATE INDEX IX_ReportCard_Status ON dbo.ReportCard (StatusID);
    CREATE INDEX IX_ReportCard_Publish ON dbo.ReportCard (AcademicYear DESC, Term) WHERE StatusID = 4;

    PRINT 'Created ReportCard + indexes.';
END
ELSE
    PRINT 'ReportCard already exists — skipped.';
GO

/* ---------- ReportCardSubject ---------- */

IF OBJECT_ID('dbo.ReportCardSubject', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ReportCardSubject (
        ReportCardSubjectID int            IDENTITY(1,1) NOT NULL,
        ReportCardID        int            NOT NULL,
        SubjectID           int            NOT NULL,
        Mark                decimal(5,2)   NULL,
        Percentage          decimal(5,2)   NULL,
        Letter              nvarchar(3)    NULL,
        Status              nvarchar(30)   NOT NULL CONSTRAINT DF_RCS_Status DEFAULT ('Pending'),
        TeacherComment      nvarchar(500)  NULL,
        CONSTRAINT PK_ReportCardSubject PRIMARY KEY CLUSTERED (ReportCardSubjectID),
        CONSTRAINT FK_ReportCardSubject_ReportCard FOREIGN KEY (ReportCardID) REFERENCES dbo.ReportCard (ReportCardID) ON DELETE CASCADE,
        CONSTRAINT FK_ReportCardSubject_Subject    FOREIGN KEY (SubjectID)    REFERENCES dbo.Subject (SubjectID),
        CONSTRAINT UQ_ReportCardSubject UNIQUE (ReportCardID, SubjectID),
        CONSTRAINT CK_ReportCardSubject_Status CHECK (Status IN ('Pending','Complete','Exempt','Incomplete')),
        CONSTRAINT CK_ReportCardSubject_Letter CHECK (Letter IS NULL OR Letter IN ('A','B','C','D','E','F'))
    );

    CREATE INDEX IX_ReportCardSubject_ReportCard ON dbo.ReportCardSubject (ReportCardID);
    CREATE INDEX IX_ReportCardSubject_Subject    ON dbo.ReportCardSubject (SubjectID);

    PRINT 'Created ReportCardSubject + indexes.';
END
ELSE
    PRINT 'ReportCardSubject already exists — skipped.';
GO

/* ---------- View (the one the controller needs) ---------- */

CREATE OR ALTER VIEW dbo.vw_ReportCardSummary AS
SELECT
    rc.ReportCardID,
    rc.StudentID,
    u.FullName                          AS StudentName,
    g.GradeLevel + ' ' + g.ClassSymbol  AS GradeName,
    rc.AcademicYear,
    rc.Term,
    rc.StatusID,
    rs.Code                             AS StatusCode,
    rs.DisplayName                      AS StatusName,
    rc.OverallAverage,
    rc.OverallPosition,
    rc.ClassSize,
    rc.PublishedAt,
    (SELECT COUNT(*) FROM dbo.ReportCardSubject rcs
        WHERE rcs.ReportCardID = rc.ReportCardID) AS SubjectCount
FROM dbo.ReportCard rc
INNER JOIN dbo.Student        s  ON rc.StudentID = s.StudentID
INNER JOIN dbo.AppUser        u  ON s.UserID     = u.UserID
INNER JOIN dbo.Grade          g  ON s.GradeID    = g.GradeID
INNER JOIN dbo.ReportCardStatus rs ON rc.StatusID = rs.StatusID;
GO

PRINT 'Created vw_ReportCardSummary.';
GO

/* ---------- Verify ---------- */

SELECT 'ReportCardStatus'    AS TableName, COUNT(*) AS Rows FROM dbo.ReportCardStatus
UNION ALL SELECT 'ReportCard',        COUNT(*) FROM dbo.ReportCard
UNION ALL SELECT 'ReportCardSubject', COUNT(*) FROM dbo.ReportCardSubject
UNION ALL SELECT 'vw_ReportCardSummary', COUNT(*) FROM dbo.vw_ReportCardSummary;
GO

/* ============================================================
   NewtonHouse — complete final schema (all fixes applied)
   ============================================================ */

IF DB_ID('NewtonHouse') IS NOT NULL
BEGIN
    ALTER DATABASE NewtonHouse SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE NewtonHouse;
END
GO

CREATE DATABASE NewtonHouse;
GO

ALTER DATABASE NewtonHouse MODIFY FILE (NAME = NewtonHouse,     SIZE = 512MB, FILEGROWTH = 256MB);
ALTER DATABASE NewtonHouse MODIFY FILE (NAME = NewtonHouse_log, SIZE = 128MB, FILEGROWTH = 128MB);
GO

ALTER DATABASE NewtonHouse SET RECOVERY SIMPLE;
ALTER DATABASE NewtonHouse SET AUTO_SHRINK OFF;
ALTER DATABASE NewtonHouse SET AUTO_CLOSE OFF;
ALTER DATABASE NewtonHouse SET AUTO_UPDATE_STATISTICS ON;
ALTER DATABASE NewtonHouse SET AUTO_CREATE_STATISTICS ON;
ALTER DATABASE NewtonHouse SET PAGE_VERIFY CHECKSUM;
ALTER DATABASE NewtonHouse SET READ_COMMITTED_SNAPSHOT ON WITH ROLLBACK IMMEDIATE;
GO

USE NewtonHouse;
GO

/* ============================================================
   1. LOOKUP TABLES
   ============================================================ */

CREATE TABLE dbo.AttendanceStatus (
    StatusID     tinyint      NOT NULL,
    Code         nvarchar(20) NOT NULL,
    DisplayName  nvarchar(40) NOT NULL,
    IsPresent    bit          NOT NULL,
    SortOrder    smallint     NOT NULL CONSTRAINT DF_AttendanceStatus_SortOrder DEFAULT (0),
    CONSTRAINT PK_AttendanceStatus PRIMARY KEY CLUSTERED (StatusID),
    CONSTRAINT UQ_AttendanceStatus_Code UNIQUE (Code)
);
INSERT INTO dbo.AttendanceStatus (StatusID, Code, DisplayName, IsPresent, SortOrder) VALUES
    (1,'Present','Present',1,1),
    (2,'Absent', 'Absent', 0,2),
    (3,'Late',   'Late',   1,3),
    (4,'Excused','Excused (approved)',0,4);

CREATE TABLE dbo.AssessmentType (
    AssessmentTypeID tinyint      NOT NULL,
    Code             nvarchar(20) NOT NULL,
    DisplayName      nvarchar(40) NOT NULL,
    SortOrder        smallint     NOT NULL CONSTRAINT DF_AssessmentType_SortOrder DEFAULT (0),
    CONSTRAINT PK_AssessmentType PRIMARY KEY CLUSTERED (AssessmentTypeID),
    CONSTRAINT UQ_AssessmentType_Code UNIQUE (Code)
);
INSERT INTO dbo.AssessmentType (AssessmentTypeID, Code, DisplayName, SortOrder) VALUES
    (1,'Test','Test',1),(2,'Assignment','Assignment',2),
    (3,'Exam','Exam',3),(4,'Project','Project',4),(5,'Practical','Practical',5);

CREATE TABLE dbo.AssessmentStatus (
    AssessmentStatusID tinyint      NOT NULL,
    Code               nvarchar(20) NOT NULL,
    DisplayName        nvarchar(40) NOT NULL,
    SortOrder          smallint     NOT NULL CONSTRAINT DF_AssessmentStatus_SortOrder DEFAULT (0),
    CONSTRAINT PK_AssessmentStatus PRIMARY KEY CLUSTERED (AssessmentStatusID),
    CONSTRAINT UQ_AssessmentStatus_Code UNIQUE (Code)
);
INSERT INTO dbo.AssessmentStatus (AssessmentStatusID, Code, DisplayName, SortOrder) VALUES
    (1,'Draft','Draft',1),(2,'Published','Published',2),
    (3,'Closed','Closed',3),(4,'Marking','Marking',4);

/* ============================================================
   2. CONSENT TYPE
   ============================================================ */

CREATE TABLE dbo.ConsentType (
    ConsentTypeID  tinyint      NOT NULL,
    Code           nvarchar(30) NOT NULL,
    DisplayName    nvarchar(80) NOT NULL,
    IsRequired     bit          NOT NULL CONSTRAINT DF_ConsentType_IsRequired DEFAULT (1),
    Version        int          NOT NULL CONSTRAINT DF_ConsentType_Version DEFAULT (1),
    SortOrder      smallint     NOT NULL CONSTRAINT DF_ConsentType_SortOrder DEFAULT (0),
    CONSTRAINT PK_ConsentType PRIMARY KEY CLUSTERED (ConsentTypeID),
    CONSTRAINT UQ_ConsentType_Code UNIQUE (Code),
    CONSTRAINT CK_ConsentType_Version CHECK (Version >= 1)
);
INSERT INTO dbo.ConsentType (ConsentTypeID, Code, DisplayName, IsRequired, Version, SortOrder) VALUES
    (1,'Indemnity','Indemnity Form',  1, 1, 1),
    (2,'Media',    'Media Consent',   0, 1, 2),
    (3,'Medical',  'Medical Consent', 1, 1, 3),
    (4,'Trip',     'Trip Permission', 0, 1, 4);

/* ============================================================
   3. IDENTITY / BASE
   ============================================================ */

CREATE TABLE dbo.AppUser (
    UserID         int           IDENTITY(1,1) NOT NULL,
    Username       nvarchar(100) NOT NULL,
    PasswordHash   nvarchar(255) NOT NULL,
    Firstname      nvarchar(150) NOT NULL,
    Lastname       nvarchar(150) NOT NULL,
    FullName       AS (Firstname + N' ' + Lastname) PERSISTED,
    Email          nvarchar(150) NOT NULL,
    UserRole       nvarchar(30)  NOT NULL,
    IsActive       bit           NOT NULL CONSTRAINT DF_AppUser_IsActive DEFAULT (1),
    DeletedAt      datetime2     NULL,
    DateCreated    datetime2     NOT NULL CONSTRAINT DF_AppUser_DateCreated DEFAULT (SYSUTCDATETIME()),
    ModifiedAt     datetime2     NULL,
    CONSTRAINT PK_AppUser PRIMARY KEY CLUSTERED (UserID),
    CONSTRAINT UQ_AppUser_Email    UNIQUE (Email),
    CONSTRAINT UQ_AppUser_Username UNIQUE (Username),
    CONSTRAINT CK_AppUser_Role CHECK (UserRole IN
        ('Admin','Teacher','HeadOfDepartment','Student','Parent')),
    CONSTRAINT CK_AppUser_Deleted CHECK
        ((IsActive = 1 AND DeletedAt IS NULL) OR (IsActive = 0 AND DeletedAt IS NOT NULL))
);
CREATE INDEX IX_AppUser_FullName ON dbo.AppUser (FullName);
CREATE INDEX IX_AppUser_Role_Active ON dbo.AppUser (UserRole, IsActive) INCLUDE (FullName, Email);

CREATE TABLE dbo.Grade (
    GradeID              int           IDENTITY(1,1) NOT NULL,
    GradeLevel           nvarchar(20)  NOT NULL,
    ClassSymbol          nvarchar(20)  NOT NULL,
    ClassTeacherStaffID  int           NULL,
    CONSTRAINT PK_Grade PRIMARY KEY CLUSTERED (GradeID),
    CONSTRAINT UQ_Grade_LevelSymbol UNIQUE (GradeLevel, ClassSymbol)
);
CREATE INDEX IX_Grade_ClassTeacherStaffID ON dbo.Grade (ClassTeacherStaffID);

CREATE TABLE dbo.Subject (
    SubjectID     int            IDENTITY(1,1) NOT NULL,
    Description   nvarchar(500)  NOT NULL,
    SubjectType   nvarchar(30)   NOT NULL,
    CONSTRAINT PK_Subject PRIMARY KEY CLUSTERED (SubjectID),
    CONSTRAINT CK_Subject_Type CHECK (SubjectType IN ('Core','Elective','Optional','NSC'))
);
CREATE INDEX IX_Subject_SubjectType ON dbo.Subject (SubjectType);

CREATE TABLE dbo.Location (
    LocationID    int            IDENTITY(1,1) NOT NULL,
    LocationName  nvarchar(150)  NOT NULL,
    LocationType  nvarchar(30)   NULL,
    MapURL        nvarchar(500)  NULL,
    CONSTRAINT PK_Location PRIMARY KEY CLUSTERED (LocationID)
);

/* ============================================================
   4. PEOPLE
   ============================================================ */

CREATE TABLE dbo.Staff (
    StaffID        int           IDENTITY(1,1) NOT NULL,
    UserID         int           NOT NULL,
    JobRole        nvarchar(30)  NOT NULL,
    ContactNumber  nvarchar(20)  NULL,
    CreatedAt      datetime2     NOT NULL CONSTRAINT DF_Staff_CreatedAt DEFAULT (SYSUTCDATETIME()),
    ModifiedAt     datetime2     NULL,
    IsActive       bit           NOT NULL CONSTRAINT DF_Staff_IsActive DEFAULT (1),
    DeletedAt      datetime2     NULL,
    CONSTRAINT PK_Staff PRIMARY KEY CLUSTERED (StaffID),
    CONSTRAINT UQ_Staff_UserID UNIQUE (UserID),
    CONSTRAINT FK_Staff_User FOREIGN KEY (UserID) REFERENCES dbo.AppUser (UserID),
    CONSTRAINT CK_Staff_JobRole CHECK (JobRole IN
        ('Teacher','HeadOfDepartment','Principal','VicePrincipal','Administrator','Support'))
);
CREATE INDEX IX_Staff_JobRole  ON dbo.Staff (JobRole) INCLUDE (ContactNumber);
CREATE INDEX IX_Staff_IsActive ON dbo.Staff (IsActive) WHERE IsActive = 1;

CREATE TABLE dbo.Student (
    StudentID      int           IDENTITY(1,1) NOT NULL,
    UserID         int           NOT NULL,
    GradeID        int           NOT NULL,
    DOB            date          NOT NULL,
    EnrolmentDate  date          NOT NULL,
    CreatedAt      datetime2     NOT NULL CONSTRAINT DF_Student_CreatedAt DEFAULT (SYSUTCDATETIME()),
    ModifiedAt     datetime2     NULL,
    IsActive       bit           NOT NULL CONSTRAINT DF_Student_IsActive DEFAULT (1),
    DeletedAt      datetime2     NULL,
    CONSTRAINT PK_Student PRIMARY KEY CLUSTERED (StudentID),
    CONSTRAINT UQ_Student_UserID UNIQUE (UserID),
    CONSTRAINT FK_Student_User  FOREIGN KEY (UserID)  REFERENCES dbo.AppUser (UserID),
    CONSTRAINT FK_Student_Grade FOREIGN KEY (GradeID) REFERENCES dbo.Grade (GradeID),
    CONSTRAINT CK_Student_DOB   CHECK (DOB <= EnrolmentDate)
);
CREATE INDEX IX_Student_GradeID  ON dbo.Student (GradeID);
CREATE INDEX IX_Student_IsActive ON dbo.Student (IsActive) WHERE IsActive = 1;

CREATE TABLE dbo.Parent (
    ParentID       int           IDENTITY(1,1) NOT NULL,
    UserID         int           NOT NULL,
    Relationship   nvarchar(20)  NOT NULL,
    ContactNumber  nvarchar(20)  NULL,
    Address        nvarchar(250) NULL,
    CreatedAt      datetime2     NOT NULL CONSTRAINT DF_Parent_CreatedAt DEFAULT (SYSUTCDATETIME()),
    ModifiedAt     datetime2     NULL,
    IsActive       bit           NOT NULL CONSTRAINT DF_Parent_IsActive DEFAULT (1),
    DeletedAt      datetime2     NULL,
    CONSTRAINT PK_Parent PRIMARY KEY CLUSTERED (ParentID),
    CONSTRAINT UQ_Parent_UserID UNIQUE (UserID),
    CONSTRAINT FK_Parent_User FOREIGN KEY (UserID) REFERENCES dbo.AppUser (UserID),
    CONSTRAINT CK_Parent_Relationship CHECK (Relationship IN
        ('Mother','Father','Guardian','Other'))
);
CREATE INDEX IX_Parent_IsActive ON dbo.Parent (IsActive) WHERE IsActive = 1;

/* ============================================================
   5. CONSENT
   ============================================================ */

CREATE TABLE dbo.StudentConsent (
    ConsentID        int           IDENTITY(1,1) NOT NULL,
    StudentID        int           NOT NULL,
    ConsentTypeID    tinyint       NOT NULL,
    ConsentVersion   int           NOT NULL CONSTRAINT DF_StudentConsent_Version DEFAULT (1),
    SignedAt         datetime2     NOT NULL CONSTRAINT DF_StudentConsent_SignedAt DEFAULT (SYSUTCDATETIME()),
    SignedByParentID int           NULL,
    IpAddress        nvarchar(45)  NULL,
    Notes            nvarchar(500) NULL,
    RevokedAt        datetime2     NULL,
    RevokedReason    nvarchar(500) NULL,
    SignedYear AS (YEAR(SignedAt)) PERSISTED,
    CONSTRAINT PK_StudentConsent PRIMARY KEY CLUSTERED (ConsentID),
    CONSTRAINT FK_StudentConsent_Student FOREIGN KEY (StudentID)        REFERENCES dbo.Student     (StudentID) ON DELETE CASCADE,
    CONSTRAINT FK_StudentConsent_Type    FOREIGN KEY (ConsentTypeID)    REFERENCES dbo.ConsentType (ConsentTypeID),
    CONSTRAINT FK_StudentConsent_Parent  FOREIGN KEY (SignedByParentID) REFERENCES dbo.Parent      (ParentID),
    CONSTRAINT CK_StudentConsent_NotBoth CHECK
        (NOT (SignedAt IS NOT NULL AND RevokedAt IS NOT NULL)),
    CONSTRAINT CK_StudentConsent_RevokeReason CHECK
        ((RevokedAt IS NULL AND RevokedReason IS NULL)
      OR (RevokedAt IS NOT NULL AND RevokedReason IS NOT NULL))
);
CREATE UNIQUE INDEX UQ_StudentConsent_CurrentYear
    ON dbo.StudentConsent (StudentID, ConsentTypeID, SignedYear)
    WHERE RevokedAt IS NULL;
CREATE INDEX IX_StudentConsent_Current
    ON dbo.StudentConsent (ConsentTypeID, StudentID, SignedAt DESC);
CREATE INDEX IX_StudentConsent_IpAddress
    ON dbo.StudentConsent (IpAddress) WHERE IpAddress IS NOT NULL;
GO

/* ============================================================
   6. MANY-TO-MANY JOIN TABLES
   ============================================================ */

CREATE TABLE dbo.ParentStudent (
    ParentID   int  NOT NULL,
    StudentID  int  NOT NULL,
    CONSTRAINT PK_ParentStudent PRIMARY KEY CLUSTERED (ParentID, StudentID),
    CONSTRAINT FK_ParentStudent_Parent  FOREIGN KEY (ParentID)  REFERENCES dbo.Parent  (ParentID) ON DELETE CASCADE,
    CONSTRAINT FK_ParentStudent_Student FOREIGN KEY (StudentID) REFERENCES dbo.Student (StudentID) ON DELETE CASCADE
);
CREATE INDEX IX_ParentStudent_Student ON dbo.ParentStudent (StudentID);

CREATE TABLE dbo.GradeSubject (
    GradeID    int  NOT NULL,
    SubjectID  int  NOT NULL,
    CONSTRAINT PK_GradeSubject PRIMARY KEY CLUSTERED (GradeID, SubjectID),
    CONSTRAINT FK_GradeSubject_Grade   FOREIGN KEY (GradeID)   REFERENCES dbo.Grade   (GradeID) ON DELETE CASCADE,
    CONSTRAINT FK_GradeSubject_Subject FOREIGN KEY (SubjectID) REFERENCES dbo.Subject (SubjectID) ON DELETE CASCADE
);
CREATE INDEX IX_GradeSubject_Subject ON dbo.GradeSubject (SubjectID);

CREATE TABLE dbo.StudentSubject (
    StudentID   int       NOT NULL,
    SubjectID   int       NOT NULL,
    EnrolledOn  datetime2 NOT NULL CONSTRAINT DF_StudentSubject_EnrolledOn DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_StudentSubject PRIMARY KEY CLUSTERED (StudentID, SubjectID),
    CONSTRAINT FK_StudentSubject_Student FOREIGN KEY (StudentID) REFERENCES dbo.Student (StudentID) ON DELETE CASCADE,
    CONSTRAINT FK_StudentSubject_Subject FOREIGN KEY (SubjectID) REFERENCES dbo.Subject (SubjectID) ON DELETE NO ACTION
);
CREATE INDEX IX_StudentSubject_Subject    ON dbo.StudentSubject (SubjectID);
CREATE INDEX IX_StudentSubject_EnrolledOn ON dbo.StudentSubject (EnrolledOn);

CREATE TABLE dbo.StaffSubject (
    StaffSubjectID int  IDENTITY(1,1) NOT NULL,
    StaffID        int  NOT NULL,
    SubjectID      int  NOT NULL,
    GradeID        int  NULL,
    IsHOD          bit  NOT NULL CONSTRAINT DF_StaffSubject_IsHOD DEFAULT (0),
    CONSTRAINT PK_StaffSubject PRIMARY KEY CLUSTERED (StaffSubjectID),
    CONSTRAINT FK_StaffSubject_Staff   FOREIGN KEY (StaffID)   REFERENCES dbo.Staff   (StaffID),
    CONSTRAINT FK_StaffSubject_Subject FOREIGN KEY (SubjectID) REFERENCES dbo.Subject (SubjectID),
    CONSTRAINT FK_StaffSubject_Grade   FOREIGN KEY (GradeID)   REFERENCES dbo.Grade   (GradeID)
);
CREATE INDEX IX_StaffSubject_Subject ON dbo.StaffSubject (SubjectID);
CREATE INDEX IX_StaffSubject_Grade   ON dbo.StaffSubject (GradeID);
CREATE UNIQUE INDEX UQ_StaffSubject_UniqueGrade
    ON dbo.StaffSubject (StaffID, SubjectID, GradeID) WHERE GradeID IS NOT NULL;
CREATE UNIQUE INDEX UQ_StaffSubject_UniqueAllGrades
    ON dbo.StaffSubject (StaffID, SubjectID) WHERE GradeID IS NULL;
CREATE UNIQUE INDEX UQ_StaffSubject_OneHODPerSubject
    ON dbo.StaffSubject (SubjectID) WHERE IsHOD = 1;

/* ============================================================
   7. ACADEMIC
   ============================================================ */

CREATE TABLE dbo.Assessment (
    AssessmentID          int           IDENTITY(1,1) NOT NULL,
    AssessmentName        nvarchar(100) NOT NULL,
    AssessmentTypeID      tinyint       NOT NULL,
    AssessmentStatusID    tinyint       NOT NULL CONSTRAINT DF_Assessment_Status DEFAULT (1),
    AssessmentDate        date          NOT NULL,
    DueDate               date          NULL,
    TotalMarks            decimal(5,2)  NOT NULL CONSTRAINT DF_Assessment_TotalMarks DEFAULT (100),
    GradeID               int           NOT NULL,
    SubjectID             int           NOT NULL,
    CreatedByStaffID      int           NULL,
    CreatedAt             datetime2     NOT NULL CONSTRAINT DF_Assessment_CreatedAt DEFAULT (SYSUTCDATETIME()),
    ModifiedAt            datetime2     NULL,
    CONSTRAINT PK_Assessment PRIMARY KEY CLUSTERED (AssessmentID),
    CONSTRAINT FK_Assessment_Type    FOREIGN KEY (AssessmentTypeID)   REFERENCES dbo.AssessmentType   (AssessmentTypeID),
    CONSTRAINT FK_Assessment_Status  FOREIGN KEY (AssessmentStatusID) REFERENCES dbo.AssessmentStatus (AssessmentStatusID),
    CONSTRAINT FK_Assessment_Grade   FOREIGN KEY (GradeID)            REFERENCES dbo.Grade   (GradeID),
    CONSTRAINT FK_Assessment_Subject FOREIGN KEY (SubjectID)          REFERENCES dbo.Subject (SubjectID),
    CONSTRAINT FK_Assessment_Staff   FOREIGN KEY (CreatedByStaffID)   REFERENCES dbo.Staff   (StaffID) ON DELETE SET NULL,
    CONSTRAINT CK_Assessment_TotalMarks CHECK (TotalMarks BETWEEN 0 AND 1000),
    CONSTRAINT CK_Assessment_DueDate    CHECK (DueDate IS NULL OR DueDate >= AssessmentDate)
);
CREATE INDEX IX_Assessment_GradeID        ON dbo.Assessment (GradeID);
CREATE INDEX IX_Assessment_SubjectID      ON dbo.Assessment (SubjectID);
CREATE INDEX IX_Assessment_CreatedByStaff ON dbo.Assessment (CreatedByStaffID);
CREATE INDEX IX_Assessment_TypeID         ON dbo.Assessment (AssessmentTypeID);
CREATE INDEX IX_Assessment_StatusID       ON dbo.Assessment (AssessmentStatusID);
CREATE INDEX IX_Assessment_Date           ON dbo.Assessment (AssessmentDate DESC);
CREATE INDEX IX_Assessment_GradeSubject_Status
    ON dbo.Assessment (GradeID, SubjectID, AssessmentStatusID)
    INCLUDE (AssessmentName, AssessmentDate, DueDate, TotalMarks);

CREATE TABLE dbo.AssessmentResult (
    ResultID      int           IDENTITY(1,1) NOT NULL,
    AssessmentID  int           NOT NULL,
    StudentID     int           NOT NULL,
    Mark          decimal(5,2)  NULL,
    RecordedAt    datetime2     NOT NULL CONSTRAINT DF_Result_RecordedAt DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_AssessmentResult PRIMARY KEY CLUSTERED (ResultID),
    CONSTRAINT UQ_Result_AssessmentStudent UNIQUE (AssessmentID, StudentID),
    CONSTRAINT FK_Result_Assessment FOREIGN KEY (AssessmentID) REFERENCES dbo.Assessment (AssessmentID) ON DELETE CASCADE,
    CONSTRAINT FK_Result_Student    FOREIGN KEY (StudentID)    REFERENCES dbo.Student    (StudentID)    ON DELETE CASCADE,
    CONSTRAINT CK_Result_Mark CHECK (Mark IS NULL OR Mark >= 0)
);
CREATE INDEX IX_AssessmentResult_Student ON dbo.AssessmentResult (StudentID) INCLUDE (AssessmentID, Mark);

CREATE TABLE dbo.AttendanceRecord (
    AttendanceID       int           IDENTITY(1,1) NOT NULL,
    StudentID          int           NOT NULL,
    AttendanceDate     date          NOT NULL,
    StatusID           tinyint       NOT NULL,
    Remarks            nvarchar(500) NULL,
    RecordedByStaffID  int           NULL,
    CONSTRAINT PK_Attendance PRIMARY KEY CLUSTERED (AttendanceID),
    CONSTRAINT UQ_Attendance_StudentDate UNIQUE (StudentID, AttendanceDate),
    CONSTRAINT FK_Attendance_Status  FOREIGN KEY (StatusID)          REFERENCES dbo.AttendanceStatus (StatusID),
    CONSTRAINT FK_Attendance_Student FOREIGN KEY (StudentID)         REFERENCES dbo.Student (StudentID) ON DELETE CASCADE,
    CONSTRAINT FK_Attendance_Staff   FOREIGN KEY (RecordedByStaffID) REFERENCES dbo.Staff   (StaffID) ON DELETE SET NULL
);
CREATE INDEX IX_Attendance_Date   ON dbo.AttendanceRecord (AttendanceDate DESC);
CREATE INDEX IX_Attendance_Status ON dbo.AttendanceRecord (StatusID);
CREATE INDEX IX_Attendance_Student_Date
    ON dbo.AttendanceRecord (StudentID, AttendanceDate DESC) INCLUDE (StatusID);

CREATE TABLE dbo.Homework (
    HomeworkID          int           IDENTITY(1,1) NOT NULL,
    Title               nvarchar(200) NOT NULL,
    Description         nvarchar(2000) NULL,
    DueDate             date          NOT NULL,
    GradeID             int           NOT NULL,
    SubjectID           int           NOT NULL,
    AssignedByStaffID   int           NOT NULL,
    CreatedAt           datetime2     NOT NULL CONSTRAINT DF_Homework_CreatedAt DEFAULT (SYSUTCDATETIME()),
    ModifiedAt          datetime2     NULL,
    CONSTRAINT PK_Homework PRIMARY KEY CLUSTERED (HomeworkID),
    CONSTRAINT FK_Homework_Grade  FOREIGN KEY (GradeID)           REFERENCES dbo.Grade   (GradeID) ON DELETE CASCADE,
    CONSTRAINT FK_Homework_Subject FOREIGN KEY (SubjectID)         REFERENCES dbo.Subject (SubjectID) ON DELETE CASCADE,
    CONSTRAINT FK_Homework_Staff  FOREIGN KEY (AssignedByStaffID) REFERENCES dbo.Staff   (StaffID)
);
CREATE INDEX IX_Homework_GradeID   ON dbo.Homework (GradeID);
CREATE INDEX IX_Homework_SubjectID ON dbo.Homework (SubjectID);
CREATE INDEX IX_Homework_Staff     ON dbo.Homework (AssignedByStaffID);
CREATE INDEX IX_Homework_DueDate   ON dbo.Homework (DueDate DESC) INCLUDE (Title, GradeID, SubjectID);

CREATE TABLE dbo.TeacherComment (
    CommentID    int            IDENTITY(1,1) NOT NULL,
    StudentID    int            NOT NULL,
    StaffID      int            NOT NULL,
    CommentText  nvarchar(1000) NOT NULL,
    CommentDate  date           NOT NULL,
    CreatedAt    datetime2      NOT NULL CONSTRAINT DF_Comment_CreatedAt DEFAULT (SYSUTCDATETIME()),
    ModifiedAt   datetime2      NULL,
    CONSTRAINT PK_TeacherComment PRIMARY KEY CLUSTERED (CommentID),
    CONSTRAINT FK_Comment_Student FOREIGN KEY (StudentID) REFERENCES dbo.Student (StudentID) ON DELETE CASCADE,
    CONSTRAINT FK_Comment_Staff   FOREIGN KEY (StaffID)   REFERENCES dbo.Staff   (StaffID)
);
CREATE INDEX IX_Comment_Student ON dbo.TeacherComment (StudentID, CommentDate DESC);
CREATE INDEX IX_Comment_Staff   ON dbo.TeacherComment (StaffID);

CREATE TABLE dbo.Timetable (
    TimetableID  int        IDENTITY(1,1) NOT NULL,
    GradeID      int        NOT NULL,
    SubjectID    int        NOT NULL,
    StaffID      int        NOT NULL,
    LocationID   int        NULL,
    DayOfWeek    tinyint    NOT NULL,
    Period       tinyint    NOT NULL,
    StartTime    time       NOT NULL,
    EndTime      time       NOT NULL,
    CONSTRAINT PK_Timetable PRIMARY KEY CLUSTERED (TimetableID),
    CONSTRAINT UQ_Timetable_GradeSlot    UNIQUE (GradeID, DayOfWeek, Period),
    CONSTRAINT UQ_Timetable_StaffSlot    UNIQUE (StaffID, DayOfWeek, Period),
    CONSTRAINT FK_Timetable_Grade    FOREIGN KEY (GradeID)    REFERENCES dbo.Grade    (GradeID) ON DELETE CASCADE,
    CONSTRAINT FK_Timetable_Subject  FOREIGN KEY (SubjectID)  REFERENCES dbo.Subject  (SubjectID),
    CONSTRAINT FK_Timetable_Staff    FOREIGN KEY (StaffID)    REFERENCES dbo.Staff    (StaffID),
    CONSTRAINT FK_Timetable_Location FOREIGN KEY (LocationID) REFERENCES dbo.Location (LocationID) ON DELETE SET NULL,
    CONSTRAINT CK_Timetable_Day    CHECK (DayOfWeek BETWEEN 1 AND 7),
    CONSTRAINT CK_Timetable_Period CHECK (Period BETWEEN 1 AND 12),
    CONSTRAINT CK_Timetable_Times  CHECK (StartTime < EndTime)
);
CREATE UNIQUE INDEX UQ_Timetable_LocationSlot
    ON dbo.Timetable (LocationID, DayOfWeek, Period) WHERE LocationID IS NOT NULL;
CREATE INDEX IX_Timetable_SubjectID  ON dbo.Timetable (SubjectID);
CREATE INDEX IX_Timetable_StaffID    ON dbo.Timetable (StaffID);
CREATE INDEX IX_Timetable_LocationID ON dbo.Timetable (LocationID);
CREATE INDEX IX_Timetable_DayPeriod  ON dbo.Timetable (DayOfWeek, Period);

/* ============================================================
   8. NOTICES, MEDIA
   ============================================================ */

CREATE TABLE dbo.Notice (
    NoticeID     int            IDENTITY(1,1) NOT NULL,
    NoticeName   nvarchar(150)  NOT NULL,
    NoticeType   nvarchar(30)   NOT NULL,
    Description  nvarchar(2000) NULL,
    StaffID      int            NULL,
    DatePosted   datetime2      NOT NULL CONSTRAINT DF_Notice_DatePosted DEFAULT (SYSUTCDATETIME()),
    UpdatedAt    datetime2      NULL,
    IsPinned     bit            NOT NULL CONSTRAINT DF_Notice_IsPinned DEFAULT (0),
    CONSTRAINT PK_Notice PRIMARY KEY CLUSTERED (NoticeID),
    CONSTRAINT FK_Notice_Staff FOREIGN KEY (StaffID) REFERENCES dbo.Staff (StaffID) ON DELETE SET NULL,
    CONSTRAINT CK_Notice_Type CHECK (NoticeType IN ('General','Academic','Event','Urgent','Holiday'))
);
CREATE INDEX IX_Notice_DatePosted ON dbo.Notice (DatePosted DESC) INCLUDE (NoticeName, NoticeType, IsPinned);
CREATE INDEX IX_Notice_IsPinned   ON dbo.Notice (IsPinned) WHERE IsPinned = 1;

CREATE TABLE dbo.Media (
    MediaID             int           IDENTITY(1,1) NOT NULL,
    FileURL             nvarchar(500) NOT NULL,
    MediaType           nvarchar(30)  NOT NULL,
    Description         nvarchar(300) NULL,
    GradeID             int           NULL,
    UploadedByStaffID   int           NULL,
    EventDate           date          NULL,
    UploadedAt          datetime2     NOT NULL CONSTRAINT DF_Media_UploadedAt DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_Media PRIMARY KEY CLUSTERED (MediaID),
    CONSTRAINT FK_Media_Grade FOREIGN KEY (GradeID)           REFERENCES dbo.Grade (GradeID) ON DELETE SET NULL,
    CONSTRAINT FK_Media_Staff FOREIGN KEY (UploadedByStaffID) REFERENCES dbo.Staff (StaffID) ON DELETE SET NULL,
    CONSTRAINT CK_Media_Type CHECK (MediaType IN ('Image','Video','Document','Audio'))
);
CREATE INDEX IX_Media_GradeID   ON dbo.Media (GradeID);
CREATE INDEX IX_Media_StaffID   ON dbo.Media (UploadedByStaffID);
CREATE INDEX IX_Media_EventDate ON dbo.Media (EventDate DESC);

ALTER TABLE dbo.Grade
ADD CONSTRAINT FK_Grade_ClassTeacher
    FOREIGN KEY (ClassTeacherStaffID) REFERENCES dbo.Staff (StaffID) ON DELETE SET NULL;
GO

/* ============================================================
   9. AUDIT LOG + TRIGGER
   ============================================================ */

CREATE TABLE dbo.AuditLog (
    AuditID      bigint         IDENTITY(1,1) NOT NULL,
    TableName    nvarchar(100)  NOT NULL,
    RowID        int            NOT NULL,
    Action       nvarchar(10)   NOT NULL,
    ChangedBy    int            NULL,
    ChangedAt    datetime2      NOT NULL CONSTRAINT DF_AuditLog_ChangedAt DEFAULT (SYSUTCDATETIME()),
    OldValues    nvarchar(max)  NULL,
    NewValues    nvarchar(max)  NULL,
    CONSTRAINT PK_AuditLog PRIMARY KEY CLUSTERED (AuditID),
    CONSTRAINT FK_AuditLog_User FOREIGN KEY (ChangedBy) REFERENCES dbo.AppUser (UserID),
    CONSTRAINT CK_AuditLog_Action CHECK (Action IN ('INSERT','UPDATE','DELETE'))
);
CREATE INDEX IX_AuditLog_Table_Row ON dbo.AuditLog (TableName, RowID);
CREATE INDEX IX_AuditLog_ChangedAt ON dbo.AuditLog (ChangedAt DESC);
GO

CREATE TRIGGER dbo.trg_StudentConsent_Audit
ON dbo.StudentConsent
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.AuditLog (TableName, RowID, Action, ChangedAt, OldValues, NewValues)
    SELECT 'StudentConsent',
           COALESCE(i.ConsentID, d.ConsentID),
           CASE WHEN d.ConsentID IS NULL THEN 'INSERT'
                WHEN i.ConsentID IS NULL THEN 'DELETE'
                ELSE 'UPDATE' END,
           SYSUTCDATETIME(),
           (SELECT d.ConsentID, d.StudentID, d.ConsentTypeID, d.ConsentVersion,
                   d.SignedAt, d.SignedByParentID, d.RevokedAt, d.RevokedReason
            FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
           (SELECT i.ConsentID, i.StudentID, i.ConsentTypeID, i.ConsentVersion,
                   i.SignedAt, i.SignedByParentID, i.RevokedAt, i.RevokedReason
            FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
    FROM inserted i
    FULL OUTER JOIN deleted d ON i.ConsentID = d.ConsentID;
END;
GO

/* ============================================================
   10. VIEWS
   ============================================================ */

CREATE OR ALTER VIEW dbo.vw_StudentConsentCurrent AS
SELECT
    s.StudentID,
    ct.ConsentTypeID,
    ct.Code                                 AS ConsentCode,
    ct.DisplayName                          AS ConsentName,
    ct.IsRequired,
    ct.Version                              AS CurrentFormVersion,
    MAX(sc.SignedAt)                        AS SignedAt,
    MAX(sc.ConsentVersion)                  AS SignedVersion,
    CAST(CASE WHEN MAX(sc.SignedAt) IS NOT NULL THEN 1 ELSE 0 END AS bit) AS IsSigned,
    CAST(CASE WHEN MAX(sc.SignedAt) IS NOT NULL
              AND MAX(sc.SignedAt) >= DATEFROMPARTS(YEAR(SYSUTCDATETIME()), 1, 1)
              THEN 1 ELSE 0 END AS bit)     AS IsSignedThisYear
FROM dbo.Student s
CROSS JOIN dbo.ConsentType ct
LEFT JOIN dbo.StudentConsent sc
    ON sc.StudentID = s.StudentID
   AND sc.ConsentTypeID = ct.ConsentTypeID
   AND sc.RevokedAt IS NULL
WHERE s.IsActive = 1
GROUP BY s.StudentID, ct.ConsentTypeID, ct.Code, ct.DisplayName, ct.IsRequired, ct.Version;
GO

CREATE OR ALTER VIEW dbo.vw_StudentPendingConsents AS
SELECT *
FROM dbo.vw_StudentConsentCurrent
WHERE IsRequired = 1 AND IsSigned = 0;
GO

CREATE OR ALTER VIEW dbo.vw_StudentAttendanceRate AS
SELECT
    s.StudentID,
    u.FullName                                       AS StudentName,
    CAST(ISNULL(SUM(CASE WHEN st.IsPresent = 1 THEN 1.0 ELSE 0 END) * 100.0 /
                 NULLIF(COUNT(a.AttendanceID), 0), 0) AS decimal(5,2)) AS AttendanceRate,
    COUNT(a.AttendanceID)                            AS TotalDays,
    SUM(CASE WHEN st.IsPresent = 1 THEN 1 ELSE 0 END) AS DaysPresent
FROM dbo.Student s
INNER JOIN dbo.AppUser u           ON s.UserID    = u.UserID
LEFT  JOIN dbo.AttendanceRecord a  ON s.StudentID = a.StudentID
LEFT  JOIN dbo.AttendanceStatus st ON a.StatusID  = st.StatusID
WHERE s.IsActive = 1
GROUP BY s.StudentID, u.FullName;
GO

/* ============================================================
   11. SEED
   ============================================================ */

INSERT INTO dbo.AppUser (Username, PasswordHash, Firstname, Lastname, Email, UserRole)
VALUES ('admin', '$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy',
        'System', 'Administrator', 'admin@newtonhouse.co.za', 'Admin');

INSERT INTO dbo.Subject (Description, SubjectType) VALUES
    ('Mathematics','Core'), ('English Home Language','Core'),
    ('Afrikaans First Add Lang','Core'), ('Life Sciences','Elective'),
    ('Physical Sciences','Elective'), ('Information Technology','Elective'),
    ('Accounting','Elective'), ('Life Orientation','Core');

INSERT INTO dbo.Grade (GradeLevel, ClassSymbol) VALUES
    ('8','A'),('8','B'),('9','A'),('9','B'),
    ('10','A'),('10','B'),('11','A'),('11','B'),
    ('12','A'),('12','B');

INSERT INTO dbo.Location (LocationName, LocationType) VALUES
    ('Main Campus — Sandton','Campus'),('Room 101','Classroom'),
    ('Room 102','Classroom'),('Science Lab','Laboratory'),
    ('Computer Lab','Laboratory'),('Library','Facility'),('Sports Field','Outdoor');
GO

/* ============================================================
   12. VERIFICATION (variables, no subqueries)
   ============================================================ */

DECLARE @t  int = (SELECT COUNT(*) FROM sys.tables);
DECLARE @i  int = (SELECT COUNT(*) FROM sys.indexes WHERE type > 0 AND name IS NOT NULL);
DECLARE @f  int = (SELECT COUNT(*) FROM sys.foreign_keys);
DECLARE @v  int = (SELECT COUNT(*) FROM sys.views WHERE is_ms_shipped = 0);
DECLARE @tr int = (SELECT COUNT(*) FROM sys.triggers WHERE is_ms_shipped = 0);

PRINT '=== NewtonHouse schema created ===';
PRINT 'Tables:   ' + CAST(@t  AS varchar(10));
PRINT 'Indexes:  ' + CAST(@i  AS varchar(10));
PRINT 'FKs:      ' + CAST(@f  AS varchar(10));
PRINT 'Views:    ' + CAST(@v  AS varchar(10));
PRINT 'Triggers: ' + CAST(@tr AS varchar(10));
PRINT '';
PRINT 'Consent:  ConsentType + StudentConsent + 2 views + 1 trigger';
PRINT 'Login:    admin / Admin@123';
GO

CREATE OR ALTER VIEW vw_StudentWellnessSummary AS
SELECT
    s.StudentID,
    u.FullName                        AS StudentName,
    s.WellnessFlag,
    s.MedicalAlert IS NOT NULL        AS HasMedicalAlert,
    (SELECT COUNT(*) FROM Incident i WHERE i.StudentID = s.StudentID AND i.Status <> 'Resolved') AS OpenIncidents,
    (SELECT TOP 1 MoodScore FROM WellnessCheckin wc
        WHERE wc.StudentID = s.StudentID ORDER BY wc.RecordedAt DESC) AS LatestMoodScore,
    (SELECT MAX(RecordedAt) FROM WellnessCheckin wc WHERE wc.StudentID = s.StudentID) AS LastCheckinAt
FROM Student s
INNER JOIN AppUser u ON s.UserID = u.UserID
WHERE s.IsActive = 1;
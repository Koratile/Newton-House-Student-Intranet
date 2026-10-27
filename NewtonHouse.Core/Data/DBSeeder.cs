//#nullable disable
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using NewtonHouse.Core.Models;

//namespace NewtonHouse.Core.Data;

//public static class DBSeeder
//{
//    public static async Task SeedAsync(DBContext context, IPasswordHasher<AppUser> hasher, ILogger logger = null)
//    {
//        await SeedLookupsAsync(context, logger);
//        await SeedReportCardStatusesAsync(context, logger);
//        await SeedPaymentLookupsAsync(context, logger);
//        await SeedUsersAsync(context, hasher, logger);
//        await SeedGradesAsync(context, logger);
//        await SeedSubjectsAsync(context, logger);
//        await SeedProfilesAsync(context, logger);
//        await SeedLocationsAsync(context, logger);
//        await SeedStaffSubjectsAsync(context, logger);        // NEW — Teachers tab
//        await SeedTimetableAndReportCardAsync(context, logger);
//        await SeedAcademicDataAsync(context, logger);
//        await SeedSupportNotesAsync(context, logger);          // NEW — Learning Support tab
//        await SeedInvoicesAsync(context, logger);              // NEW — Financial tabs
//    }

//    // ----------------------------------------------------------
//    // LOOKUP TABLES
//    // ----------------------------------------------------------
//    private static async Task SeedLookupsAsync(DBContext context, ILogger logger)
//    {
//        // AttendanceStatus
//        if (!await context.AttendanceStatuses.AnyAsync())
//        {
//            context.AttendanceStatuses.AddRange(
//                new AttendanceStatus { StatusID = 1, Code = "Present", DisplayName = "Present", IsPresent = true, SortOrder = 1 },
//                new AttendanceStatus { StatusID = 2, Code = "Absent", DisplayName = "Absent", IsPresent = false, SortOrder = 2 },
//                new AttendanceStatus { StatusID = 3, Code = "Late", DisplayName = "Late", IsPresent = true, SortOrder = 3 },
//                new AttendanceStatus { StatusID = 4, Code = "Excused", DisplayName = "Excused (approved)", IsPresent = false, SortOrder = 4 });
//            logger?.LogInformation("Seeded AttendanceStatus.");
//        }

//        // AssessmentType
//        if (!await context.AssessmentTypes.AnyAsync())
//        {
//            context.AssessmentTypes.AddRange(
//                new AssessmentType { AssessmentTypeID = 1, Code = "Test", DisplayName = "Test", SortOrder = 1 },
//                new AssessmentType { AssessmentTypeID = 2, Code = "Assignment", DisplayName = "Assignment", SortOrder = 2 },
//                new AssessmentType { AssessmentTypeID = 3, Code = "Exam", DisplayName = "Exam", SortOrder = 3 },
//                new AssessmentType { AssessmentTypeID = 4, Code = "Project", DisplayName = "Project", SortOrder = 4 },
//                new AssessmentType { AssessmentTypeID = 5, Code = "Practical", DisplayName = "Practical", SortOrder = 5 });
//            logger?.LogInformation("Seeded AssessmentType.");
//        }

//        // AssessmentStatus
//        if (!await context.AssessmentStatuses.AnyAsync())
//        {
//            context.AssessmentStatuses.AddRange(
//                new AssessmentStatus { AssessmentStatusID = 1, Code = "Draft", DisplayName = "Draft", SortOrder = 1 },
//                new AssessmentStatus { AssessmentStatusID = 2, Code = "Published", DisplayName = "Published", SortOrder = 2 },
//                new AssessmentStatus { AssessmentStatusID = 3, Code = "Closed", DisplayName = "Closed", SortOrder = 3 },
//                new AssessmentStatus { AssessmentStatusID = 4, Code = "Marking", DisplayName = "Marking", SortOrder = 4 });
//            logger?.LogInformation("Seeded AssessmentStatus.");
//        }

//        // ConsentType
//        if (!await context.ConsentTypes.AnyAsync())
//        {
//            context.ConsentTypes.AddRange(
//                new ConsentType { ConsentTypeID = 1, Code = "Indemnity", DisplayName = "Indemnity Form", IsRequired = true, Version = 1, SortOrder = 1 },
//                new ConsentType { ConsentTypeID = 2, Code = "Media", DisplayName = "Media Consent", IsRequired = false, Version = 1, SortOrder = 2 },
//                new ConsentType { ConsentTypeID = 3, Code = "Medical", DisplayName = "Medical Consent", IsRequired = true, Version = 1, SortOrder = 3 },
//                new ConsentType { ConsentTypeID = 4, Code = "Trip", DisplayName = "Trip Permission", IsRequired = false, Version = 1, SortOrder = 4 });
//            logger?.LogInformation("Seeded ConsentType.");
//        }

//        await context.SaveChangesAsync();
//    }

//    // ----------------------------------------------------------
//    // REPORT CARD STATUS
//    // ----------------------------------------------------------
//    private static async Task SeedReportCardStatusesAsync(DBContext context, ILogger logger)
//    {
//        if (await context.ReportCardStatuses.AnyAsync())
//            return;

//        context.ReportCardStatuses.AddRange(
//            new ReportCardStatus { StatusID = 1, Code = "Draft", DisplayName = "Draft", SortOrder = 1 },
//            new ReportCardStatus { StatusID = 2, Code = "Published", DisplayName = "Published", SortOrder = 2 },
//            new ReportCardStatus { StatusID = 3, Code = "Archived", DisplayName = "Archived", SortOrder = 3 });

//        await context.SaveChangesAsync();
//        logger?.LogInformation("Seeded ReportCardStatus.");
//    }

//    // ----------------------------------------------------------
//    // PAYMENT LOOKUPS
//    // ----------------------------------------------------------
//    private static async Task SeedPaymentLookupsAsync(DBContext context, ILogger logger)
//    {
//        if (!await context.PaymentMethods.AnyAsync())
//        {
//            context.PaymentMethods.AddRange(
//                new PaymentMethod { MethodID = 1, Code = "EFT", DisplayName = "EFT / Bank Transfer", SortOrder = 1 },
//                new PaymentMethod { MethodID = 2, Code = "CARD", DisplayName = "Card", SortOrder = 2 },
//                new PaymentMethod { MethodID = 3, Code = "CASH", DisplayName = "Cash", SortOrder = 3 },
//                new PaymentMethod { MethodID = 4, Code = "DEBIT", DisplayName = "Debit Order", SortOrder = 4 });
//            logger?.LogInformation("Seeded PaymentMethod.");
//        }

//        if (!await context.PaymentStatuses.AnyAsync())
//        {
//            context.PaymentStatuses.AddRange(
//                new PaymentStatus { StatusID = 1, Code = "Unpaid", DisplayName = "Unpaid", SortOrder = 1 },
//                new PaymentStatus { StatusID = 2, Code = "Pending", DisplayName = "Pending", SortOrder = 2 },
//                new PaymentStatus { StatusID = 3, Code = "Partial", DisplayName = "Partially Paid", SortOrder = 3 },
//                new PaymentStatus { StatusID = 4, Code = "Overdue", DisplayName = "Overdue", SortOrder = 4 },
//                new PaymentStatus { StatusID = 5, Code = "Paid", DisplayName = "Paid", SortOrder = 5 });
//            logger?.LogInformation("Seeded PaymentStatus.");
//        }

//        if (!await context.FeeTypes.AnyAsync())
//        {
//            context.FeeTypes.AddRange(
//                new FeeType { FeeTypeID = 1, Code = "TUITION", DisplayName = "Tuition", IsRecurring = true, SortOrder = 1 },
//                new FeeType { FeeTypeID = 2, Code = "ACTIVITY", DisplayName = "Activity Fee", IsRecurring = false, SortOrder = 2 },
//                new FeeType { FeeTypeID = 3, Code = "TRIP", DisplayName = "Trip Fee", IsRecurring = false, SortOrder = 3 },
//                new FeeType { FeeTypeID = 4, Code = "UNIFORM", DisplayName = "Uniform", IsRecurring = false, SortOrder = 4 });
//            logger?.LogInformation("Seeded FeeType.");
//        }

//        await context.SaveChangesAsync();
//    }

//    // ----------------------------------------------------------
//    // ADMIN USER
//    // ----------------------------------------------------------
//    private static async Task SeedUsersAsync(DBContext context, IPasswordHasher<AppUser> hasher, ILogger logger)
//    {
//        var seeds = new[]
//        {
//        new { Username = "admin",        Password = "Admin@123",   Role = UserRoles.Admin,    First = "System", Last = "Administrator", Email = "admin@newtonhouse.co.za" },
//        new { Username = "jsmith",       Password = "Teacher@123", Role = UserRoles.Teacher,  First = "Jane",   Last = "Smith",         Email = "jsmith@newtonhouse.co.za" },
//        new { Username = "john.johnson", Password = "Student@123", Role = UserRoles.Student,  First = "John",   Last = "Johnson",       Email = "john.johnson@newtonhouse.co.za" },
//        new { Username = "sjohnson",     Password = "Parent@123",  Role = UserRoles.Parent,   First = "Sarah",  Last = "Johnson",       Email = "sjohnson@gmail.com" }
//    };

//        foreach (var seed in seeds)
//        {
//            if (await context.AppUsers.AnyAsync(u => u.Username == seed.Username))
//                continue;

//            context.AppUsers.Add(new AppUser
//            {
//                Username = seed.Username,
//                PasswordHash = hasher.HashPassword(null, seed.Password),
//                Firstname = seed.First,
//                Lastname = seed.Last,
//                Email = seed.Email,
//                UserRole = seed.Role,
//                IsActive = true,
//                DateCreated = DateTime.UtcNow
//            });
//        }

//        await context.SaveChangesAsync();
//        logger?.LogInformation("Seeded default users.");
//    }

//    // ----------------------------------------------------------
//    // SUBJECTS
//    // ----------------------------------------------------------
//    private static async Task SeedSubjectsAsync(DBContext context, ILogger logger)
//    {
//        if (await context.Subjects.AnyAsync())
//            return;

//        context.Subjects.AddRange(
//            new Subject { Description = "Mathematics", SubjectType = SubjectTypes.Core },
//            new Subject { Description = "English Home Language", SubjectType = SubjectTypes.Core },
//            new Subject { Description = "Afrikaans First Add Lang", SubjectType = SubjectTypes.Core },
//            new Subject { Description = "Life Sciences", SubjectType = SubjectTypes.Elective },
//            new Subject { Description = "Physical Sciences", SubjectType = SubjectTypes.Elective },
//            new Subject { Description = "Information Technology", SubjectType = SubjectTypes.Elective },
//            new Subject { Description = "Accounting", SubjectType = SubjectTypes.Elective },
//            new Subject { Description = "Life Orientation", SubjectType = SubjectTypes.Core });

//        await context.SaveChangesAsync();
//        logger?.LogInformation("Seeded subjects.");
//    }

//    // ----------------------------------------------------------
//    // GRADES
//    // ----------------------------------------------------------
//    private static async Task SeedGradesAsync(DBContext context, ILogger logger)
//    {
//        if (await context.Grades.AnyAsync())
//            return;

//        var grades = new List<Grade>();
//        foreach (var level in new[] { "8", "9", "10", "11", "12" })
//        {
//            foreach (var sym in new[] { "A", "B" })
//            {
//                grades.Add(new Grade { GradeLevel = level, ClassSymbol = sym });
//            }
//        }

//        context.Grades.AddRange(grades);
//        await context.SaveChangesAsync();
//        logger?.LogInformation("Seeded {Count} grades.", grades.Count);
//    }

//    // ==========================================================
//    // PROFILES
//    // ==========================================================
//    private static async Task SeedProfilesAsync(DBContext context, ILogger logger)
//    {
//        // STUDENT
//        if (!await context.Students.AnyAsync())
//        {
//            var studentUser = await context.AppUsers.FirstOrDefaultAsync(u => u.Username == "john.johnson");
//            var grade = await context.Grades
//                            .FirstOrDefaultAsync(g => g.GradeLevel == "10" && g.ClassSymbol == "A")
//                        ?? await context.Grades.FirstOrDefaultAsync();

//            if (studentUser != null && grade != null)
//            {
//                context.Students.Add(new Student
//                {
//                    UserID = studentUser.UserID,
//                    GradeID = grade.GradeID,
//                    DOB = new DateOnly(2010, 5, 12),
//                    EnrolmentDate = DateOnly.FromDateTime(DateTime.Today),
//                    CreatedAt = DateTime.UtcNow,
//                    IsActive = true,
//                    WellnessFlag = false,
//                    EmergencyName = "Sarah Johnson",
//                    EmergencyPhone = "+27 82 123 4567"
//                });
//                logger?.LogInformation("Seeded Student profile for john.johnson.");
//            }
//        }

//        // STAFF
//        if (!await context.Staff.AnyAsync())
//        {
//            var teacherUser = await context.AppUsers.FirstOrDefaultAsync(u => u.Username == "jsmith");
//            if (teacherUser != null)
//            {
//                context.Staff.Add(new Staff
//                {
//                    UserID = teacherUser.UserID,
//                    JobRole = "Teacher",
//                    ContactNumber = "+27 82 987 6543",
//                    CreatedAt = DateTime.UtcNow,
//                    IsActive = true
//                });
//                logger?.LogInformation("Seeded Staff profile for jsmith.");
//            }
//        }

//        // PARENT
//        if (!await context.Parents.AnyAsync())
//        {
//            var parentUser = await context.AppUsers.FirstOrDefaultAsync(u => u.Username == "sjohnson");
//            if (parentUser != null)
//            {
//                context.Parents.Add(new Parent
//                {
//                    UserID = parentUser.UserID,
//                    Relationship = "Mother",
//                    ContactNumber = "+27 82 123 4567",
//                    Address = "123 Sandton Drive, Sandton",
//                    CreatedAt = DateTime.UtcNow,
//                    IsActive = true
//                });
//                logger?.LogInformation("Seeded Parent profile for sjohnson.");
//            }
//        }

//        await context.SaveChangesAsync();

//        // LINK PARENT ↔ STUDENT
//        var student = await context.Students.Include(s => s.Parents).FirstOrDefaultAsync();
//        var parent = await context.Parents.Include(p => p.Students).FirstOrDefaultAsync();

//        if (student != null && parent != null && !student.Parents.Any())
//        {
//            student.Parents.Add(parent);
//            await context.SaveChangesAsync();
//            logger?.LogInformation("Linked parent sjohnson ↔ student john.johnson.");
//        }
//    }

//    // ----------------------------------------------------------
//    // LOCATIONS
//    // ----------------------------------------------------------
//    private static async Task SeedLocationsAsync(DBContext context, ILogger logger)
//    {
//        if (await context.Locations.AnyAsync())
//            return;

//        context.Locations.AddRange(
//            new Location { LocationName = "Main Campus — Sandton", LocationType = "Campus" },
//            new Location { LocationName = "Room 101", LocationType = "Classroom" },
//            new Location { LocationName = "Room 102", LocationType = "Classroom" },
//            new Location { LocationName = "Science Lab", LocationType = "Laboratory" },
//            new Location { LocationName = "Computer Lab", LocationType = "Laboratory" },
//            new Location { LocationName = "Library", LocationType = "Facility" },
//            new Location { LocationName = "Sports Field", LocationType = "Outdoor" });

//        await context.SaveChangesAsync();
//        logger?.LogInformation("Seeded locations.");
//    }

//    // ==========================================================
//    // STAFF ↔ SUBJECTS (Teachers tab)
//    // ==========================================================
//    private static async Task SeedStaffSubjectsAsync(DBContext context, ILogger logger)
//    {
//        if (await context.StaffSubjects.AnyAsync())
//            return;

//        var teacher = await context.Staff.FirstOrDefaultAsync();
//        var subjects = await context.Subjects.Take(3).ToListAsync();
//        var grade = await context.Grades.FirstOrDefaultAsync();

//        if (teacher == null || subjects.Count < 1 || grade == null) return;

//        // Link teacher to first subject as HOD (satisfies UQ_StaffSubject_OneHODPerSubject)
//        // and to remaining subjects without HOD. Grade-specific to satisfy UQ_StaffSubject_UniqueGrade.
//        for (int i = 0; i < subjects.Count; i++)
//        {
//            context.StaffSubjects.Add(new StaffSubject
//            {
//                StaffID = teacher.StaffID,
//                SubjectID = subjects[i].SubjectID,
//                GradeID = grade.GradeID,
//                IsHOD = (i == 0)   // first subject: HOD; others: not HOD
//            });
//        }

//        await context.SaveChangesAsync();
//        logger?.LogInformation("Seeded StaffSubjects for {Count} subjects.", subjects.Count);
//    }

//    // ----------------------------------------------------------
//    // TIMETABLE + REPORT CARD
//    // ----------------------------------------------------------
//    private static async Task SeedTimetableAndReportCardAsync(DBContext context, ILogger logger)
//    {
//        var student = await context.Students.Include(s => s.User).FirstOrDefaultAsync();
//        var teacher = await context.Staff.Include(s => s.User).FirstOrDefaultAsync();
//        var subject = await context.Subjects.FirstOrDefaultAsync();
//        var grade = await context.Grades.FirstOrDefaultAsync();

//        if (student == null || teacher == null || subject == null || grade == null) return;

//        if (!await context.Timetables.AnyAsync())
//        {
//            context.Timetables.Add(new Timetable
//            {
//                GradeID = student.GradeID,
//                SubjectID = subject.SubjectID,
//                StaffID = teacher.StaffID,
//                DayOfWeek = 1,
//                Period = 1,
//                StartTime = new TimeOnly(8, 0),
//                EndTime = new TimeOnly(8, 45)
//            });
//            logger?.LogInformation("Seeded Timetable.");
//        }

//        if (!await context.ReportCards.AnyAsync())
//        {
//            var reportCard = new ReportCard
//            {
//                StudentID = student.StudentID,
//                Term = "Term 1",
//                AcademicYear = 2026,
//                StatusID = 2,
//                OverallAverage = 85.5m,
//                TeacherComment = "Excellent progress this term.",
//                PublishedAt = DateTime.UtcNow,
//                CreatedAt = DateTime.UtcNow
//            };
//            context.ReportCards.Add(reportCard);
//            await context.SaveChangesAsync();

//            reportCard.ReportCardSubjects.Add(new ReportCardSubject
//            {
//                SubjectID = subject.SubjectID,
//                Mark = 85.5m,
//                Percentage = 85.5m,
//                Letter = "A",
//                Status = "Complete",
//                TeacherComment = "Excellent work."
//            });
//            logger?.LogInformation("Seeded ReportCard.");
//        }

//        await context.SaveChangesAsync();
//    }

//    // ==========================================================
//    // ACADEMIC DATA
//    // ==========================================================
//    private static async Task SeedAcademicDataAsync(DBContext context, ILogger logger)
//    {
//        var student = await context.Students.Include(s => s.User).FirstOrDefaultAsync();
//        var teacher = await context.Staff.Include(s => s.User).FirstOrDefaultAsync();
//        var subjects = await context.Subjects.Take(3).ToListAsync();

//        if (student == null || teacher == null || subjects.Count < 1) return;

//        // STUDENT ↔ SUBJECTS
//        if (!await context.StudentSubjects.AnyAsync())
//        {
//            foreach (var subject in subjects)
//            {
//                context.StudentSubjects.Add(new StudentSubject
//                {
//                    StudentID = student.StudentID,
//                    SubjectID = subject.SubjectID,
//                    EnrolledOn = DateTime.UtcNow
//                });
//            }
//            await context.SaveChangesAsync();
//            logger?.LogInformation("Seeded StudentSubjects for {Count} subjects.", subjects.Count);
//        }

//        // TEACHER COMMENTS
//        if (!await context.TeacherComments.AnyAsync())
//        {
//            foreach (var subject in subjects)
//            {
//                context.TeacherComments.Add(new TeacherComment
//                {
//                    StudentID = student.StudentID,
//                    StaffID = teacher.StaffID,
//                    CommentText = $"{subject.Description}: John shows consistent effort and strong understanding. Keep it up!",
//                    CommentDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-7)),
//                    CreatedAt = DateTime.UtcNow
//                });
//            }
//            await context.SaveChangesAsync();
//            logger?.LogInformation("Seeded TeacherComments for {Count} subjects.", subjects.Count);
//        }

//        // ASSESSMENTS + RESULTS
//        if (!await context.Assessments.AnyAsync())
//        {
//            var publishedStatus = await context.AssessmentStatuses.FirstOrDefaultAsync(s => s.Code == "Published");
//            var testType = await context.AssessmentTypes.FirstOrDefaultAsync(t => t.Code == "Test");

//            foreach (var subject in subjects)
//            {
//                var assessment = new Assessment
//                {
//                    AssessmentName = $"{subject.Description} – Term 1 Test",
//                    AssessmentTypeID = testType.AssessmentTypeID,
//                    AssessmentStatusID = publishedStatus.AssessmentStatusID,
//                    AssessmentDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-14)),
//                    DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-14)),
//                    TotalMarks = 100m,
//                    GradeID = student.GradeID,
//                    SubjectID = subject.SubjectID,
//                    CreatedByStaffID = teacher.StaffID,
//                    CreatedAt = DateTime.UtcNow
//                };
//                context.Assessments.Add(assessment);
//                await context.SaveChangesAsync();

//                context.AssessmentResults.Add(new AssessmentResult
//                {
//                    AssessmentID = assessment.AssessmentID,
//                    StudentID = student.StudentID,
//                    Mark = 82m,
//                    RecordedAt = DateTime.UtcNow
//                });
//            }
//            await context.SaveChangesAsync();
//            logger?.LogInformation("Seeded Assessments + Results for {Count} subjects.", subjects.Count);
//        }
//    }

//    // ==========================================================
//    // SUPPORT NOTES (Learning Support tab)
//    // ==========================================================
//    private static async Task SeedSupportNotesAsync(DBContext context, ILogger logger)
//    {
//        if (await context.SupportNotes.AnyAsync())
//            return;

//        var student = await context.Students.FirstOrDefaultAsync();
//        var teacher = await context.Staff.FirstOrDefaultAsync();

//        if (student == null || teacher == null) return;

//        // Visibility must be one of: Private, Counsellor, HOD, Staff (per CK_SupportNote_Visibility)
//        context.SupportNotes.AddRange(
//            new SupportNote
//            {
//                StudentID = student.StudentID,
//                AuthorStaffID = teacher.StaffID,
//                NoteText = "Initial learning support assessment completed. Student demonstrates strong numeracy skills.",
//                Visibility = "Staff",
//                CreatedAt = DateTime.UtcNow.AddDays(-10)
//            },
//            new SupportNote
//            {
//                StudentID = student.StudentID,
//                AuthorStaffID = teacher.StaffID,
//                NoteText = "Weekly check-in: student reports feeling confident in Mathematics and English.",
//                Visibility = "Staff",
//                CreatedAt = DateTime.UtcNow.AddDays(-3)
//            });

//        await context.SaveChangesAsync();
//        logger?.LogInformation("Seeded SupportNotes.");
//    }

//    // ==========================================================
//    // INVOICES (Financial tabs: Statements, Reminders, History)
//    // ==========================================================
//    private static async Task SeedInvoicesAsync(DBContext context, ILogger logger)
//    {
//        if (await context.Invoices.AnyAsync())
//            return;

//        var student = await context.Students.FirstOrDefaultAsync();
//        if (student == null) return;

//        // PaymentStatus IDs (from SeedPaymentLookupsAsync):
//        //   1 = Unpaid, 2 = Pending, 3 = Partial, 4 = Overdue, 5 = Paid
//        // FeeType IDs:
//        //   1 = Tuition, 2 = Activity, 3 = Trip, 4 = Uniform

//        var today = DateOnly.FromDateTime(DateTime.Today);

//        // Invoice 1: Paid tuition (full payment)
//        var inv1 = new Invoice
//        {
//            InvoiceNumber = "INV-2026-0001",
//            StudentID = student.StudentID,
//            FeeTypeID = 1,             // Tuition
//            Description = "Term 1 Tuition",
//            Amount = 15000m,
//            AmountPaid = 15000m,
//            IssueDate = today.AddDays(-60),
//            DueDate = today.AddDays(-30),
//            AcademicYear = 2026,
//            Term = "Term 1",
//            StatusID = 5,             // Paid
//            CreatedAt = DateTime.UtcNow.AddDays(-60)
//        };

//        // Invoice 2: Overdue activity fee
//        var inv2 = new Invoice
//        {
//            InvoiceNumber = "INV-2026-0002",
//            StudentID = student.StudentID,
//            FeeTypeID = 2,             // Activity
//            Description = "Sports & Cultural Activity Fee",
//            Amount = 1200m,
//            AmountPaid = 0m,
//            IssueDate = today.AddDays(-45),
//            DueDate = today.AddDays(-15),
//            AcademicYear = 2026,
//            Term = "Term 1",
//            StatusID = 4,             // Overdue
//            CreatedAt = DateTime.UtcNow.AddDays(-45)
//        };

//        // Invoice 3: Partially paid trip fee (upcoming)
//        var inv3 = new Invoice
//        {
//            InvoiceNumber = "INV-2026-0003",
//            StudentID = student.StudentID,
//            FeeTypeID = 3,             // Trip
//            Description = "Grade 10 Nature Reserve Trip",
//            Amount = 2500m,
//            AmountPaid = 1000m,
//            IssueDate = today.AddDays(-10),
//            DueDate = today.AddDays(20),
//            AcademicYear = 2026,
//            Term = "Term 1",
//            StatusID = 3,             // Partial
//            CreatedAt = DateTime.UtcNow.AddDays(-10)
//        };

//        // Invoice 4: Unpaid uniform (upcoming)
//        var inv4 = new Invoice
//        {
//            InvoiceNumber = "INV-2026-0004",
//            StudentID = student.StudentID,
//            FeeTypeID = 4,             // Uniform
//            Description = "Winter Uniform Package",
//            Amount = 850m,
//            AmountPaid = 0m,
//            IssueDate = today.AddDays(-5),
//            DueDate = today.AddDays(25),
//            AcademicYear = 2026,
//            Term = "Term 1",
//            StatusID = 1,             // Unpaid
//            CreatedAt = DateTime.UtcNow.AddDays(-5)
//        };

//        context.Invoices.AddRange(inv1, inv2, inv3, inv4);
//        await context.SaveChangesAsync();

//        // Add a payment record for the paid invoice (so History tab shows entries)
//        // Note: this triggers trg_Payment_UpdateInvoice on the DB side, but we've already
//        //       set AmountPaid manually above — the trigger may try to re-add it.
//        //       To avoid double-counting, only add the Payment (not touch AmountPaid again).
//        var eft = await context.PaymentMethods.FirstOrDefaultAsync(m => m.Code == "EFT");
//        var paid = await context.PaymentStatuses.FirstOrDefaultAsync(s => s.Code == "Paid");

//        if (eft != null && paid != null)
//        {
//            context.Payments.Add(new Payment
//            {
//                PaymentReference = "PAY-20260001",
//                InvoiceID = inv1.InvoiceID,
//                Amount = 15000m,
//                PaidOn = DateTime.UtcNow.AddDays(-40),
//                MethodID = eft.MethodID,
//                StatusID = paid.StatusID,
//                Notes = "Full settlement — bank transfer",
//                CreatedAt = DateTime.UtcNow.AddDays(-40)
//            });
//            await context.SaveChangesAsync();
//        }

//        logger?.LogInformation("Seeded 4 Invoices + 1 Payment.");
//    }
//}
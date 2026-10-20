#nullable disable
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Core.Data;

public static class DBSeeder
{
    public static async Task SeedAsync(DBContext context, Microsoft.AspNetCore.Identity.IPasswordHasher<AppUser> hasher, ILogger logger = null)
    {
        await SeedLookupsAsync(context, logger);
        await SeedUsersAsync(context, hasher, logger);
        await SeedSubjectsAsync(context, logger);
        await SeedGradesAsync(context, logger);
        await SeedLocationsAsync(context, logger);
    }

    // ----------------------------------------------------------
    // LOOKUP TABLES
    // ----------------------------------------------------------
    private static async Task SeedLookupsAsync(DBContext context, ILogger logger)
    {
        // AttendanceStatus
        if (!await context.AttendanceStatuses.AnyAsync())
        {
            context.AttendanceStatuses.AddRange(
                new AttendanceStatus { StatusID = 1, Code = "Present", DisplayName = "Present", IsPresent = true, SortOrder = 1 },
                new AttendanceStatus { StatusID = 2, Code = "Absent", DisplayName = "Absent", IsPresent = false, SortOrder = 2 },
                new AttendanceStatus { StatusID = 3, Code = "Late", DisplayName = "Late", IsPresent = true, SortOrder = 3 },
                new AttendanceStatus { StatusID = 4, Code = "Excused", DisplayName = "Excused (approved)", IsPresent = false, SortOrder = 4 });
            logger?.LogInformation("Seeded AttendanceStatus.");
        }

        // AssessmentType
        if (!await context.AssessmentTypes.AnyAsync())
        {
            context.AssessmentTypes.AddRange(
                new AssessmentType { AssessmentTypeID = 1, Code = "Test", DisplayName = "Test", SortOrder = 1 },
                new AssessmentType { AssessmentTypeID = 2, Code = "Assignment", DisplayName = "Assignment", SortOrder = 2 },
                new AssessmentType { AssessmentTypeID = 3, Code = "Exam", DisplayName = "Exam", SortOrder = 3 },
                new AssessmentType { AssessmentTypeID = 4, Code = "Project", DisplayName = "Project", SortOrder = 4 },
                new AssessmentType { AssessmentTypeID = 5, Code = "Practical", DisplayName = "Practical", SortOrder = 5 });
            logger?.LogInformation("Seeded AssessmentType.");
        }

        // AssessmentStatus
        if (!await context.AssessmentStatuses.AnyAsync())
        {
            context.AssessmentStatuses.AddRange(
                new AssessmentStatus { AssessmentStatusID = 1, Code = "Draft", DisplayName = "Draft", SortOrder = 1 },
                new AssessmentStatus { AssessmentStatusID = 2, Code = "Published", DisplayName = "Published", SortOrder = 2 },
                new AssessmentStatus { AssessmentStatusID = 3, Code = "Closed", DisplayName = "Closed", SortOrder = 3 },
                new AssessmentStatus { AssessmentStatusID = 4, Code = "Marking", DisplayName = "Marking", SortOrder = 4 });
            logger?.LogInformation("Seeded AssessmentStatus.");
        }

        // ConsentType
        if (!await context.ConsentTypes.AnyAsync())
        {
            context.ConsentTypes.AddRange(
                new ConsentType { ConsentTypeID = 1, Code = "Indemnity", DisplayName = "Indemnity Form", IsRequired = true, Version = 1, SortOrder = 1 },
                new ConsentType { ConsentTypeID = 2, Code = "Media", DisplayName = "Media Consent", IsRequired = false, Version = 1, SortOrder = 2 },
                new ConsentType { ConsentTypeID = 3, Code = "Medical", DisplayName = "Medical Consent", IsRequired = true, Version = 1, SortOrder = 3 },
                new ConsentType { ConsentTypeID = 4, Code = "Trip", DisplayName = "Trip Permission", IsRequired = false, Version = 1, SortOrder = 4 });
            logger?.LogInformation("Seeded ConsentType.");
        }

        await context.SaveChangesAsync();
    }

    // ----------------------------------------------------------
    // ADMIN USER
    // ----------------------------------------------------------
    private static async Task SeedUsersAsync(DBContext context, IPasswordHasher<AppUser> hasher, ILogger logger)
    {
        var seeds = new[]
        {
        new { Username = "admin",        Password = "Admin@123",   Role = UserRoles.Admin,            First = "System", Last = "Administrator", Email = "admin@newtonhouse.co.za" },
        new { Username = "jsmith",       Password = "Teacher@123", Role = UserRoles.Teacher,          First = "Jane",   Last = "Smith",         Email = "jsmith@newtonhouse.co.za" },
        new { Username = "john.johnson", Password = "Student@123", Role = UserRoles.Student,          First = "John",   Last = "Johnson",       Email = "john.johnson@newtonhouse.co.za" },
        new { Username = "sjohnson",     Password = "Parent@123",  Role = UserRoles.Parent,           First = "Sarah",  Last = "Johnson",       Email = "sjohnson@gmail.com" }
    };

        foreach (var seed in seeds)
        {
            if (await context.AppUsers.AnyAsync(u => u.Username == seed.Username))
                continue;

            var user = new AppUser
            {
                Username = seed.Username,
                PasswordHash = hasher.HashPassword(null, seed.Password),
                Firstname = seed.First,
                Lastname = seed.Last,
                Email = seed.Email,
                UserRole = seed.Role,
                IsActive = true,
                DateCreated = DateTime.UtcNow
            };
            context.AppUsers.Add(user);
        }

        await context.SaveChangesAsync();
        logger?.LogInformation("Seeded default users.");
    }

    // ----------------------------------------------------------
    // SUBJECTS
    // ----------------------------------------------------------
    private static async Task SeedSubjectsAsync(DBContext context, ILogger logger)
    {
        if (await context.Subjects.AnyAsync())
            return;

        context.Subjects.AddRange(
            new Subject { Description = "Mathematics", SubjectType = SubjectTypes.Core },
            new Subject { Description = "English Home Language", SubjectType = SubjectTypes.Core },
            new Subject { Description = "Afrikaans First Add Lang", SubjectType = SubjectTypes.Core },
            new Subject { Description = "Life Sciences", SubjectType = SubjectTypes.Elective },
            new Subject { Description = "Physical Sciences", SubjectType = SubjectTypes.Elective },
            new Subject { Description = "Information Technology", SubjectType = SubjectTypes.Elective },
            new Subject { Description = "Accounting", SubjectType = SubjectTypes.Elective },
            new Subject { Description = "Life Orientation", SubjectType = SubjectTypes.Core });

        await context.SaveChangesAsync();
        logger?.LogInformation("Seeded subjects.");
    }

    // ----------------------------------------------------------
    // GRADES
    // ----------------------------------------------------------
    private static async Task SeedGradesAsync(DBContext context, ILogger logger)
    {
        if (await context.Grades.AnyAsync())
            return;

        var grades = new List<Grade>();
        foreach (var level in new[] { "8", "9", "10", "11", "12" })
        {
            foreach (var sym in new[] { "A", "B" })
            {
                grades.Add(new Grade { GradeLevel = level, ClassSymbol = sym });
            }
        }

        context.Grades.AddRange(grades);
        await context.SaveChangesAsync();
        logger?.LogInformation("Seeded {Count} grades.", grades.Count);
    }

    // ----------------------------------------------------------
    // LOCATIONS
    // ----------------------------------------------------------
    private static async Task SeedLocationsAsync(DBContext context, ILogger logger)
    {
        if (await context.Locations.AnyAsync())
            return;

        context.Locations.AddRange(
            new Location { LocationName = "Main Campus — Sandton", LocationType = "Campus" },
            new Location { LocationName = "Room 101", LocationType = "Classroom" },
            new Location { LocationName = "Room 102", LocationType = "Classroom" },
            new Location { LocationName = "Science Lab", LocationType = "Laboratory" },
            new Location { LocationName = "Computer Lab", LocationType = "Laboratory" },
            new Location { LocationName = "Library", LocationType = "Facility" },
            new Location { LocationName = "Sports Field", LocationType = "Outdoor" });

        await context.SaveChangesAsync();
        logger?.LogInformation("Seeded locations.");
    }
}
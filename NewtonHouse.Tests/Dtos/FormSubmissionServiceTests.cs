using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Form;
using NewtonHouse.Core.Models;
using NewtonHouse.Services;

namespace NewtonHouse.Tests.Services;

public class FormSubmissionServiceTests
{
    private static DBContext NewDb()
    {
        var options = new DbContextOptionsBuilder<DBContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new DBContext(options);
    }

    private static FormCatalogEntry SampleEntry() =>
        FormCatalog.Find("medical-consent")!;

    private static async Task SeedMinimumAsync(DBContext db)
    {
        var user = new User
        {
            Username = "seed-parent",
            PasswordHash = "x",
            Firstname = "Seed",
            Lastname = "Parent",
            Email = "seed@example.com",
            UserRole = "Parent",
            IsActive = true,
            DateCreated = DateTime.UtcNow
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();

        db.Parents.Add(new Parent
        {
            UserID = user.UserID,
            Relationship = Relationships.Guardian,
            CreatedAt = DateTime.UtcNow
        });

        db.Students.Add(new Student
        {
            UserID = user.UserID,
            DOB = new DateOnly(2010, 1, 1),
            EnrolmentDate = new DateOnly(2023, 1, 1),
            GradeID = 1,
            CreatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task SubmitAsync_InsertsNewRow_WhenNoneExists()
    {
        using var db = NewDb();
        await SeedMinimumAsync(db);

        var service = new FormSubmissionService(db, NullLogger<FormSubmissionService>.Instance);
        var values = new Dictionary<string, string?>
        {
            ["ParentFullName"] = "Test Parent",
            ["LearnerFullName"] = "Test Learner",
            ["LearnerGrade"] = "Grade 10A",
            ["ConsentGiven"] = "Yes"
        };

        var id = await service.SubmitAsync(SampleEntry(), values, new(), null, null);

        id.Should().BeGreaterThan(0);
        (await db.SignedForms.CountAsync()).Should().Be(1);

        var row = await db.SignedForms.SingleAsync();
        row.FileReference.Should().StartWith("medical-consent|");
        row.FileReference.Length.Should().BeLessThanOrEqualTo(300);
    }

    [Fact]
    public async Task SubmitAsync_UpdatesExistingRow_WhenOneExists()
    {
        using var db = NewDb();
        await SeedMinimumAsync(db);

        var service = new FormSubmissionService(db, NullLogger<FormSubmissionService>.Instance);
        var values = new Dictionary<string, string?>
        {
            ["ParentFullName"] = "Test Parent",
            ["ConsentGiven"] = "Yes"
        };

        var firstId = await service.SubmitAsync(SampleEntry(), values, new(), null, null);

        values["ParentFullName"] = "Updated Parent";
        var secondId = await service.SubmitAsync(SampleEntry(), values, new(), null, null);

        secondId.Should().Be(firstId);
        (await db.SignedForms.CountAsync()).Should().Be(1);

        var row = await db.SignedForms.SingleAsync();
        row.FileReference.Should().Contain("Updated Parent");
    }

    [Fact]
    public async Task SubmitAsync_MergesCheckboxes_IntoReference()
    {
        using var db = NewDb();
        await SeedMinimumAsync(db);

        var service = new FormSubmissionService(db, NullLogger<FormSubmissionService>.Instance);
        var values = new Dictionary<string, string?>
        {
            ["ParentFullName"] = "Test Parent"
        };
        var checkboxes = new Dictionary<string, bool>
        {
            ["ConsentGiven"] = true,
            ["MarketingConsent"] = false
        };

        await service.SubmitAsync(SampleEntry(), values, checkboxes, null, null);

        var row = await db.SignedForms.SingleAsync();
        row.FileReference.Should().Contain("ConsentGiven=Yes");
    }

    [Fact]
    public async Task SubmitAsync_TruncatesLongPayload_Under300Chars()
    {
        using var db = NewDb();
        await SeedMinimumAsync(db);

        var service = new FormSubmissionService(db, NullLogger<FormSubmissionService>.Instance);
        var values = new Dictionary<string, string?>();
        for (int i = 0; i < 50; i++)
        {
            values[$"Field{i}"] = new string('X', 40);
        }

        await service.SubmitAsync(SampleEntry(), values, new(), null, null);

        var row = await db.SignedForms.SingleAsync();
        row.FileReference.Length.Should().BeLessThanOrEqualTo(300);
    }

    [Fact]
    public async Task SubmitAsync_Throws_WhenNoStudentExists()
    {
        using var db = NewDb();
        // Deliberately no seed data.

        var service = new FormSubmissionService(db, NullLogger<FormSubmissionService>.Instance);
        var values = new Dictionary<string, string?> { ["ParentFullName"] = "X" };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.SubmitAsync(SampleEntry(), values, new(), null, null));
    }

    [Fact]
    public async Task SubmitAsync_Throws_WhenNoParentExists()
    {
        using var db = NewDb();

        // Seed only a student, no parent.
        var user = new User
        {
            Username = "s",
            PasswordHash = "x",
            Firstname = "A",
            Lastname = "B",
            Email = "a@b.c",
            UserRole = "Student",
            IsActive = true,
            DateCreated = DateTime.UtcNow
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();

        db.Students.Add(new Student
        {
            UserID = user.UserID,
            DOB = new DateOnly(2010, 1, 1),
            EnrolmentDate = new DateOnly(2023, 1, 1),
            GradeID = 1,
            CreatedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        var service = new FormSubmissionService(db, NullLogger<FormSubmissionService>.Instance);
        var values = new Dictionary<string, string?> { ["ParentFullName"] = "X" };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.SubmitAsync(SampleEntry(), values, new(), null, null));
    }

    [Fact]
    public async Task SubmitAsync_CreatesFormRow_WhenMissing()
    {
        using var db = NewDb();
        await SeedMinimumAsync(db);

        var service = new FormSubmissionService(db, NullLogger<FormSubmissionService>.Instance);
        var values = new Dictionary<string, string?> { ["ParentFullName"] = "X" };

        await service.SubmitAsync(SampleEntry(), values, new(), null, null);

        (await db.Forms.CountAsync()).Should().Be(1);
        var form = await db.Forms.SingleAsync();
        form.FormType.Should().Be(SampleEntry().FormType);
    }
}
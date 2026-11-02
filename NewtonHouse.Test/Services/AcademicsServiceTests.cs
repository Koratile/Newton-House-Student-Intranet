using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NewtonHouse.Api.Services;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Models;
using System;
using System.Collections.Generic;
using System.Runtime.Remoting.Contexts;
using System.Threading.Tasks;
using Xunit;

namespace NewtonHouse.Test.Services;

public class AcademicsServiceTests
{
    private DBContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<DBContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new DBContext(options);
    }

    [Fact]
    public async Task UploadMarksAsync_ShouldSaveMarks_AndUpdateStatusToMarking()
    {
        // Arrange
        var context = GetInMemoryDbContext();

        var staff = new Staff { StaffID = 1, UserID = 1 };
        var subject = new Subject { SubjectID = 1 };
        var assessment = new Assessment
        {
            AssessmentID = 1,
            SubjectID = 1,
            TotalMarks = 100,
            AssessmentStatusID = 1 // Draft
        };

        context.Staff.Add(staff);
        context.Subjects.Add(subject);
        context.Assessments.Add(assessment);
        context.StaffSubjects.Add(new StaffSubject { StaffID = 1, SubjectID = 1 });
        await context.SaveChangesAsync();

        var service = new AcademicsService(context);

        var request = new MarkEntryRequestDto
        {
            Marks = new List<MarkEntryItemDto>
            {
                new MarkEntryItemDto { StudentID = 1, Mark = 85 }
            }
        };

        // Act
        var result = await service.UploadMarksAsync(1, request, 1);

        // Assert
        Assert.True(result);

        // Check if mark was saved
        var savedMark = await context.AssessmentResults.FirstOrDefaultAsync(r => r.AssessmentID == 1 && r.StudentID == 1);
        Assert.NotNull(savedMark);
        Assert.Equal(85, savedMark.Mark);

        // Check if status changed to Marking (4)
        var updatedAssessment = await context.Assessments.FindAsync(1);
        Assert.Equal(4, updatedAssessment.AssessmentStatusID);
    }
}
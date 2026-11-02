using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using NewtonHouse.Api.Controllers;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Models;
using NewtonHouse.Core.Services;
using System;
using System.Collections.Generic;
using System.Runtime.Remoting.Contexts;
using System.Security.Claims;
using System.Threading.Tasks;
using Xunit;

namespace NewtonHouse.Test.Controllers;

public class AcademicControllerTests
{
    private DBContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<DBContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new DBContext(options);
    }

    private AcademicController GetControllerWithUser(DBContext context, string role, int userId = 1)
    {
        var mockService = new Mock<IAcademicsService>();
        var mockLogger = new Mock<ILogger<AcademicController>>();
        var controller = new AcademicController(context, mockService.Object, mockLogger.Object);

        var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Role, role)
        }, "mock"));

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };

        return controller;
    }

    [Fact]
    public async Task GetAssessments_AsTeacher_ReturnsOnlyTheirSubjects()
    {
        // Arrange
        var context = GetInMemoryDbContext();

        // Seed Data
        var user = new AppUser { UserID = 1, UserRole = "Teacher" };
        var staff = new Staff { StaffID = 1, UserID = 1 };
        var subject1 = new Subject { SubjectID = 1, Description = "Maths" };
        var subject2 = new Subject { SubjectID = 2, Description = "English" };

        context.AppUsers.Add(user);
        context.Staff.Add(staff);
        context.Subjects.AddRange(subject1, subject2);

        // Teacher is only allocated to Maths
        context.StaffSubjects.Add(new StaffSubject { StaffID = 1, SubjectID = 1 });

        // Add assessments for both subjects
        context.Assessments.Add(new Assessment { AssessmentID = 1, SubjectID = 1, AssessmentName = "Maths Test" });
        context.Assessments.Add(new Assessment { AssessmentID = 2, SubjectID = 2, AssessmentName = "English Test" });
        await context.SaveChangesAsync();

        var controller = GetControllerWithUser(context, "Teacher");

        // Act
        var result = await controller.GetAssessments();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResponse<IEnumerable<AssessmentDto>>>(okResult.Value);

        var assessments = response.Data.ToList();
        Assert.Single(assessments);
        Assert.Equal("Maths Test", assessments[0].AssessmentName);
    }

    [Fact]
    public async Task GetAssessments_AsAdmin_ReturnsAllAssessments()
    {
        // Arrange
        var context = GetInMemoryDbContext();

        context.Assessments.Add(new Assessment { AssessmentID = 1, AssessmentName = "Maths Test" });
        context.Assessments.Add(new Assessment { AssessmentID = 2, AssessmentName = "English Test" });
        await context.SaveChangesAsync();

        var controller = GetControllerWithUser(context, "Admin");

        // Act
        var result = await controller.GetAssessments();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResponse<IEnumerable<AssessmentDto>>>(okResult.Value);

        Assert.Equal(2, response.Data.Count());
    }
}
#nullable disable
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Services;
using NewtonHouse.Api.Documents;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AcademicController(DBContext context, IAcademicsService academicsService, ILogger<AcademicController> logger) : ControllerBase
{
    private readonly DBContext _context = context;
    private readonly IAcademicsService _academicsService = academicsService;
    private readonly ILogger<AcademicController> _logger = logger;

    private async Task<bool> CallerMayAccessStudentAsync(int studentId)
    {
        var callerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (User.IsInRole("Admin") || User.IsInRole("HeadOfDepartment") || User.IsInRole("Teacher")) return true;

        if (User.IsInRole("Student"))
        {
            var selfId = await _context.Students.Where(s => s.UserID == callerId).Select(s => (int?)s.StudentID).FirstOrDefaultAsync();
            return selfId == studentId;
        }
        if (User.IsInRole("Parent"))
        {
            return await _context.Parents.Where(p => p.UserID == callerId).SelectMany(p => p.Students).AnyAsync(s => s.StudentID == studentId);
        }
        return false;
    }

    [HttpGet("overview")]
    public async Task<ActionResult<ApiResponse<AcademicOverviewDto>>> GetOverview([FromQuery] int? studentId)
    {
        if (studentId is null) return BadRequest(ApiResponse<AcademicOverviewDto>.Fail("studentId is required."));
        var id = studentId.Value;
        if (!await CallerMayAccessStudentAsync(id)) return Forbid();

        var gradeId = await _context.Students.AsNoTracking()
            .Where(s => s.StudentID == id)
            .Select(s => (int?)s.Class.GradeID)
            .FirstOrDefaultAsync();
        if (gradeId is null) return NotFound(ApiResponse<AcademicOverviewDto>.NotFound($"Student {id} not found."));

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var upcoming = await _context.Assessments.AsNoTracking()
            .Where(a => a.GradeID == gradeId.Value && a.DueDate.HasValue && a.DueDate.Value >= today && a.AssessmentStatusID == AssessmentStatusCodes.Published)
            .OrderBy(a => a.DueDate).Take(5)
            .Select(a => new AssessmentItemDto
            {
                AssessmentID = a.AssessmentID,
                Title = a.Title,
                Subject = a.Subject.Description,
                DueDate = a.DueDate,
                TotalMark = a.TotalMark,
                Type = a.AssessmentType.Code
            }).ToListAsync();

        var dto = new AcademicOverviewDto
        {
            OverallAverage = await _context.AssessmentResults.AsNoTracking().Where(r => r.StudentID == id && r.Mark != null).AverageAsync(r => (decimal?)r.Mark) ?? 0,
            SubjectCount = await _context.StudentSubjects.AsNoTracking().CountAsync(ss => ss.StudentID == id),
            UpcomingAssessmentCount = upcoming.Count,
            UpcomingAssessments = upcoming
        };
        return Ok(ApiResponse<AcademicOverviewDto>.Ok(dto));
    }

    [HttpGet("teacher/{teacherUserId}/students")]
    [Authorize(Roles = "Teacher,HeadOfDepartment,Admin")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TeacherStudentDto>>>> GetTeacherStudents(int teacherUserId)
    {
        var staff = await _context.Staff.FirstOrDefaultAsync(s => s.UserID == teacherUserId);
        if (staff == null) return NotFound(ApiResponse<IEnumerable<TeacherStudentDto>>.NotFound("Staff not found."));

        var allocations = await _context.StaffSubjects
            .Where(ss => ss.StaffID == staff.StaffID)
            .Select(ss => new { ss.SubjectID, ss.GradeID, ss.GroupName, SubjectName = ss.Subject.Description })
            .ToListAsync();

        var result = new List<TeacherStudentDto>();

        foreach (var alloc in allocations)
        {
            var students = await _context.StudentSubjects
                .Where(ss => ss.SubjectID == alloc.SubjectID
                          && ss.Student.Class.GradeID == alloc.GradeID
                          && (ss.GroupName == alloc.GroupName || string.IsNullOrEmpty(alloc.GroupName)))
                .Select(ss => new TeacherStudentDto
                {
                    SubjectID = ss.SubjectID,
                    SubjectName = string.IsNullOrEmpty(alloc.GroupName)
                        ? alloc.SubjectName
                        : $"{alloc.SubjectName} - {alloc.GroupName}",
                    StudentID = ss.StudentID,
                    StudentName = ss.Student.User.FullName,
                    // ✅ FIXED: GradeName → GradeLevel
                    GradeLevel = ss.Student.Class.Grade.GradeLevel + " " + ss.Student.Class.ClassSymbol,
                    CurrentMark = _context.AssessmentResults
                        .Where(r => r.StudentID == ss.StudentID && r.Assessment.SubjectID == ss.SubjectID && r.Mark != null)
                        .Average(r => (double?)r.Mark) ?? 0
                })
                .ToListAsync();

            result.AddRange(students);
        }

        return Ok(ApiResponse<IEnumerable<TeacherStudentDto>>.Ok(result.OrderBy(x => x.SubjectName).ThenBy(x => x.StudentName)));
    }

    [HttpGet("subjects")]
    public async Task<ActionResult<ApiResponse<IEnumerable<SubjectDto>>>> GetSubjects()
    {
        var subjects = await _context.Subjects.AsNoTracking().Select(s => new SubjectDto { SubjectID = s.SubjectID, Description = s.Description, SubjectType = s.SubjectType }).ToListAsync();
        return Ok(ApiResponse<IEnumerable<SubjectDto>>.Ok(subjects));
    }

    [HttpGet("grades")]
    public async Task<ActionResult<ApiResponse<IEnumerable<GradeDto>>>> GetGrades()
    {
        var grades = await _context.Grades.AsNoTracking()
            .Select(g => new GradeDto
            {
                GradeID = g.GradeID,
                GradeLevel = g.GradeLevel,
                StudentCount = g.Classes.SelectMany(c => c.Students).Count(),
                Classes = g.Classes.Select(c => new ClassDto
                {
                    ClassID = c.ClassID,
                    GradeID = c.GradeID,
                    GradeLevel = g.GradeLevel,
                    ClassSymbol = c.ClassSymbol,
                    ClassTeacherStaffID = c.ClassTeacherStaffID,
                    ClassTeacherName = c.ClassTeacherStaff != null ? c.ClassTeacherStaff.User.FullName : null,
                    StudentCount = c.Students.Count
                }).ToList()
            }).ToListAsync();
        return Ok(ApiResponse<IEnumerable<GradeDto>>.Ok(grades));
    }

    [HttpGet("assessment-types")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AssessmentTypeDto>>>> GetAssessmentTypes()
    {
        // ✅ FIXED: AssessmentType has no SortOrder column, and DTO field is TypeID (not AssessmentTypeID)
        var types = await _context.AssessmentTypes.AsNoTracking()
            .OrderBy(t => t.DisplayName)
            .Select(t => new AssessmentTypeDto
            {
                TypeID = t.TypeID,
                Code = t.Code,
                DisplayName = t.DisplayName
            }).ToListAsync();
        return Ok(ApiResponse<IEnumerable<AssessmentTypeDto>>.Ok(types));
    }

    // =========================================================
    // FILTERED ASSESSMENTS FOR TEACHERS / HODs
    // =========================================================
    [HttpGet("assessments")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AssessmentDto>>>> GetAssessments()
    {
        IQueryable<NewtonHouse.Core.Models.Assessment> query = _context.Assessments.AsNoTracking();

        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var role = User.FindFirstValue(ClaimTypes.Role);

        if ((User.IsInRole("Teacher") || User.IsInRole("HeadOfDepartment")) && int.TryParse(userIdStr, out var userId))
        {
            var staff = await _context.Staff.FirstOrDefaultAsync(s => s.UserID == userId);
            if (staff != null)
            {
                var allocatedSubjectIds = await _context.StaffSubjects
                    .Where(ss => ss.StaffID == staff.StaffID)
                    .Select(ss => ss.SubjectID)
                    .Distinct()
                    .ToListAsync();

                query = query.Where(a => allocatedSubjectIds.Contains(a.SubjectID));
            }
            else
            {
                return Ok(ApiResponse<IEnumerable<AssessmentDto>>.Ok(new List<AssessmentDto>()));
            }
        }

        var assessments = await query
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new AssessmentDto
            {
                AssessmentID = a.AssessmentID,
                // ✅ FIXED: AssessmentName → Title
                Title = a.Title,
                AssessmentTypeCode = a.AssessmentType.Code,
                AssessmentStatusCode = a.AssessmentStatus.Code,
                SubjectName = a.Subject.Description,
                // ✅ FIXED: GradeName → GradeLevel
                GradeLevel = a.Grade.GradeLevel,
                DueDate = a.DueDate,
                TotalMark = a.TotalMark
            }).ToListAsync();

        return Ok(ApiResponse<IEnumerable<AssessmentDto>>.Ok(assessments));
    }

    [HttpPost("assessments")]
    [Authorize(Roles = "HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<AssessmentDto>>> CreateAssessment([FromBody] CreateAssessmentDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _academicsService.CreateAssignmentAsync(dto, userId);
            return Ok(ApiResponse<AssessmentDto>.Ok(result, "Assessment created."));
        }
        catch (UnauthorizedAccessException ex) { return StatusCode(403, ApiResponse<AssessmentDto>.Fail(ex.Message)); }
        catch (InvalidOperationException ex) { return BadRequest(ApiResponse<AssessmentDto>.Fail(ex.Message)); }
        catch (Exception ex) { _logger.LogError(ex, "Error creating assessment"); return StatusCode(500, ApiResponse<AssessmentDto>.Fail("Error")); }
    }

    [HttpGet("assessments/{assessmentId:int}/mark-entry")]
    [Authorize(Roles = "Teacher,HeadOfDepartment,Admin")]
    public async Task<ActionResult<ApiResponse<object>>> GetMarkEntry(int assessmentId)
    {
        var assessment = await _context.Assessments.Include(a => a.Subject).Include(a => a.Grade).FirstOrDefaultAsync(a => a.AssessmentID == assessmentId);
        if (assessment is null) return NotFound(ApiResponse<object>.NotFound("Assessment not found."));

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var staff = await _context.Staff.FirstOrDefaultAsync(s => s.UserID == userId);
        if (staff == null) return Forbid();

        var allocation = await _context.StaffSubjects
            .FirstOrDefaultAsync(ss => ss.StaffID == staff.StaffID
                                    && ss.SubjectID == assessment.SubjectID
                                    && ss.GradeID == assessment.GradeID);

        if (allocation == null && !User.IsInRole("Admin")) return Forbid();

        var query = _context.StudentSubjects
            .Where(ss => ss.SubjectID == assessment.SubjectID && ss.Student.Class.GradeID == assessment.GradeID);

        if (allocation != null && !string.IsNullOrEmpty(allocation.GroupName))
        {
            query = query.Where(ss => ss.GroupName == allocation.GroupName);
        }

        var students = await query
            .Select(ss => new {
                ss.StudentID,
                Fullname = ss.Student.User.FullName,
                Mark = _context.AssessmentResults.Where(r => r.AssessmentID == assessmentId && r.StudentID == ss.StudentID).Select(r => r.Mark).FirstOrDefault()
            }).ToListAsync();

        var result = new { assessmentID = assessment.AssessmentID, assessmentName = assessment.Title, subjectName = assessment.Subject.Description, gradeName = assessment.Grade.GradeLevel, totalMark = assessment.TotalMark, students };
        return Ok(ApiResponse<object>.Ok(result));
    }

    [HttpPost("assessments/{assessmentId:int}/marks")]
    [Authorize(Roles = "Teacher,HeadOfDepartment,Admin")]
    public async Task<ActionResult<ApiResponse<object>>> SaveMarks(int assessmentId, [FromBody] MarkEntryRequestDto request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _academicsService.UploadMarksAsync(assessmentId, request, userId);
            return Ok(ApiResponse<object>.Ok(null, "Marks saved."));
        }
        catch (UnauthorizedAccessException ex) { return StatusCode(403, ApiResponse<object>.Fail(ex.Message)); }
        catch (InvalidOperationException ex) { return BadRequest(ApiResponse<object>.Fail(ex.Message)); }
        catch (Exception ex) { _logger.LogError(ex, "Error saving marks"); return StatusCode(500, ApiResponse<object>.Fail("Error")); }
    }

    [HttpPost("assessments/{assessmentId:int}/approve")]
    [Authorize(Roles = "HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<object>>> ApproveMarks(int assessmentId)
    {
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _academicsService.ApproveMarksAsync(assessmentId, userId);
            return Ok(ApiResponse<object>.Ok(null, "Marks approved and published."));
        }
        catch (UnauthorizedAccessException ex) { return StatusCode(403, ApiResponse<object>.Fail(ex.Message)); }
        catch (InvalidOperationException ex) { return BadRequest(ApiResponse<object>.Fail(ex.Message)); }
        catch (Exception ex) { _logger.LogError(ex, "Error approving marks"); return StatusCode(500, ApiResponse<object>.Fail("Error")); }
    }

    [HttpGet("student/{studentId:int}/assessments")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AssessmentItemDto>>>> GetStudentAssessments(int studentId)
    {
        if (!await CallerMayAccessStudentAsync(studentId)) return Forbid();
        var gradeId = await _context.Students.AsNoTracking().Where(s => s.StudentID == studentId).Select(s => (int?)s.Class.GradeID).FirstOrDefaultAsync();
        if (gradeId is null) return NotFound(ApiResponse<IEnumerable<AssessmentItemDto>>.NotFound($"Student {studentId} not found."));

        var assessments = await _context.Assessments.AsNoTracking()
            .Where(a => a.GradeID == gradeId.Value && a.AssessmentStatusID == AssessmentStatusCodes.Published).OrderBy(a => a.DueDate)
            .Select(a => new AssessmentItemDto { AssessmentID = a.AssessmentID, Title = a.Title, Subject = a.Subject.Description, DueDate = a.DueDate, TotalMark = a.TotalMark, Type = a.AssessmentType.Code }).ToListAsync();
        return Ok(ApiResponse<IEnumerable<AssessmentItemDto>>.Ok(assessments));
    }

    [HttpGet("student/{studentId:int}/marks")]
    public async Task<ActionResult<ApiResponse<IEnumerable<MarkRecordDto>>>> GetStudentMarks(int studentId)
    {
        if (!await CallerMayAccessStudentAsync(studentId)) return Forbid();

        // ✅ FIXED: AssessmentResult has no RecordedAt — use Assessment.CreatedAt
        var marks = await _context.AssessmentResults.AsNoTracking()
            .Where(r => r.StudentID == studentId && r.Mark != null)
            .OrderByDescending(r => r.Assessment.CreatedAt)
            .Select(r => new MarkRecordDto
            {
                ResultID = r.AssessmentResultID,
                Subject = r.Assessment.Subject.Description,
                AssessmentName = r.Assessment.Title,
                AssessmentType = r.Assessment.AssessmentType.Code,
                MarkObtained = r.Mark.Value,
                TotalMarks = r.Assessment.TotalMark ?? 0,
                DateRecorded = r.Assessment.CreatedAt
            }).ToListAsync();
        return Ok(ApiResponse<IEnumerable<MarkRecordDto>>.Ok(marks));
    }

    [HttpGet("student/{studentId:int}/subjects")]
    public async Task<ActionResult<ApiResponse<IEnumerable<SubjectSummaryDto>>>> GetStudentSubjects(int studentId)
    {
        if (!await CallerMayAccessStudentAsync(studentId)) return Forbid();

        var subjects = await _context.StudentSubjects.AsNoTracking()
            .Where(ss => ss.StudentID == studentId)
            .Select(ss => new SubjectSummaryDto
            {
                SubjectID = ss.SubjectID,
                SubjectName = ss.Subject.Description,
                Description = ss.Subject.SubjectType,
                TeacherName = _context.StaffSubjects
                    .Where(st => st.SubjectID == ss.SubjectID && st.GradeID == ss.Student.Class.GradeID && st.GroupName == ss.GroupName)
                    .Select(st => st.Staff.User.FullName)
                    .FirstOrDefault() ?? "Unassigned",
                CurrentMark = _context.AssessmentResults
                    .Where(r => r.StudentID == studentId && r.Assessment.SubjectID == ss.SubjectID && r.Mark != null)
                    .Average(r => (double?)r.Mark) ?? 0
            })
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<SubjectSummaryDto>>.Ok(subjects));
    }

    [HttpGet("student/{studentId:int}/teachers")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TeacherSummaryDto>>>> GetStudentTeachers(int studentId)
    {
        if (!await CallerMayAccessStudentAsync(studentId)) return Forbid();

        var teachers = await _context.StaffSubjects
            .AsNoTracking()
            .Where(ss => _context.StudentSubjects.Any(s => s.StudentID == studentId && s.SubjectID == ss.SubjectID))
            .Select(ss => new TeacherSummaryDto
            {
                StaffID = ss.StaffID,
                FullName = ss.Staff.User.FullName,
                Subject = ss.Subject.Description,
                Email = ss.Staff.User.Email,
                Phone = ss.Staff.ContactNumber,
                Office = "—",
                ConsultationHours = "By appointment"
            })
            .Distinct()
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<TeacherSummaryDto>>.Ok(teachers));
    }

    [HttpGet("student/{studentId:int}/trends")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AcademicTrendPointDto>>>> GetStudentTrends(int studentId)
    {
        if (!await CallerMayAccessStudentAsync(studentId)) return Forbid();

        var results = await _context.AssessmentResults.AsNoTracking()
            .Where(r => r.StudentID == studentId && r.Mark != null)
            .Select(r => new
            {
                r.Assessment.DueDate,
                Mark = r.Mark.Value,
                Total = r.Assessment.TotalMark
            })
            .ToListAsync();

        var trend = results
            .GroupBy(x => GetTermFromDate(x.DueDate ?? DateOnly.FromDateTime(DateTime.UtcNow)))
            .Select(g => new AcademicTrendPointDto
            {
                Term = g.Key,
                OverallAverage = g.Sum(x => x.Mark) / g.Sum(x => x.Total ?? 100) * 100
            })
            .ToList();

        foreach (var t in TermPeriods.All)
        {
            if (!trend.Any(x => x.Term == t))
                trend.Add(new AcademicTrendPointDto { Term = t, OverallAverage = 0 });
        }

        return Ok(ApiResponse<IEnumerable<AcademicTrendPointDto>>.Ok(trend.OrderBy(t => t.Term).ToList()));
    }

    [HttpGet("student/{studentId:int}/report-cards")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ReportCardSummaryDto>>>> GetStudentReportCards(int studentId)
    {
        if (!await CallerMayAccessStudentAsync(studentId)) return Forbid();

        var cards = await _context.vw_ReportCardSummaries.AsNoTracking()
            .Where(r => r.StudentID == studentId)
            .OrderByDescending(r => r.AcademicYear).ThenByDescending(r => r.Term)
            .Select(r => new ReportCardSummaryDto
            {
                ReportCardID = r.ReportCardID,
                StudentID = r.StudentID,
                Term = r.Term,
                AcademicYear = r.AcademicYear,
                // ✅ FIXED: GradeName → GradeLevel (view column is GradeName, DTO is GradeLevel)
                GradeLevel = r.GradeName,
                OverallAverage = r.OverallAverage,
                StatusCode = r.StatusCode,
                PublishedAt = r.PublishedAt
            })
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<ReportCardSummaryDto>>.Ok(cards));
    }

    [HttpGet("student/{studentId:int}/comments")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TeacherCommentSummaryDto>>>> GetStudentComments(int studentId)
    {
        if (!await CallerMayAccessStudentAsync(studentId)) return Forbid();

        var comments = await _context.TeacherComments.AsNoTracking()
            .Where(c => c.StudentID == studentId)
            .OrderByDescending(c => c.CommentDate)
            .Select(c => new TeacherCommentSummaryDto
            {
                CommentID = c.CommentID,
                Comment = c.Comment,
                CommentDate = c.CommentDate,
                StaffName = c.Staff.User.FullName
            })
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<TeacherCommentSummaryDto>>.Ok(comments));
    }

    [HttpGet("student/{studentId:int}/support")]
    public async Task<ActionResult<ApiResponse<IEnumerable<LearningSupportUpdateDto>>>> GetStudentSupport(int studentId)
    {
        if (!await CallerMayAccessStudentAsync(studentId)) return Forbid();

        // ✅ FIXED: LearningSupportUpdateDto now uses its original shape again
        var notes = await _context.SupportNotes.AsNoTracking()
            .Where(n => n.StudentID == studentId)
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new LearningSupportUpdateDto
            {
                UpdateID = n.NoteID,
                StudentID = n.StudentID,
                Title = n.Category ?? "General",
                CategoryID = 0,
                CategoryName = n.Category ?? "General",
                Update = n.Note,
                NextSteps = null,
                SupportStaff = n.Staff != null && n.Staff.User != null ? n.Staff.User.FullName : null,
                DatePosted = n.CreatedAt
            })
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<LearningSupportUpdateDto>>.Ok(notes));
    }

    [HttpGet("report-cards/{reportCardId:int}/download")]
    [Authorize]
    public async Task<IActionResult> DownloadReportCardPdf(int reportCardId)
    {
        var reportCard = await _context.ReportCards
            .AsNoTracking()
            .Include(rc => rc.Student).ThenInclude(s => s.User)
            .Include(rc => rc.Student).ThenInclude(s => s.Class).ThenInclude(c => c.Grade)
            .Include(rc => rc.ReportCardSubjects).ThenInclude(r => r.Subject)
            .FirstOrDefaultAsync(rc => rc.ReportCardID == reportCardId);

        if (reportCard == null) return NotFound(ApiResponse<object>.NotFound("Report card not found."));

        var subjects = reportCard.ReportCardSubjects.Select(rcs => new ReportCardSubjectPdfDto
        {
            SubjectName = rcs.Subject.Description,
            Mark = rcs.Mark,
            Percentage = rcs.Percentage,
            Letter = rcs.Letter,
            TeacherComment = rcs.TeacherComment
        }).ToList();

        var studentName = reportCard.Student.User.FullName;
        var gradeName = $"{reportCard.Student.Class.Grade.GradeLevel} {reportCard.Student.Class.ClassSymbol}";

        var pdfBytes = ReportCardPdfGenerator.Generate(
            studentName: studentName,
            gradeName: gradeName,
            term: reportCard.Term,
            academicYear: reportCard.AcademicYear,
            overallAverage: reportCard.OverallAverage,
            overallPosition: reportCard.OverallPosition,
            classSize: reportCard.ClassSize,
            teacherComment: reportCard.TeacherComment,
            principalComment: reportCard.PrincipalComment,
            subjects: subjects
        );

        var cleanName = studentName.Replace(" ", "");
        var fileName = $"ReportCard_{cleanName}_{reportCard.Term.Replace(" ", "")}_{reportCard.AcademicYear}.pdf";
        return File(pdfBytes, "application/pdf", fileName);
    }

    [HttpGet("timetables/grade/{gradeId:int}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TimetableDto>>>> GetTimetable(int gradeId)
    {
        var list = await _context.Timetables.AsNoTracking()
            .Where(t => t.GradeID == gradeId)
            .OrderBy(t => t.DayOfWeek).ThenBy(t => t.Period)
            .Select(t => new TimetableDto
            {
                TimetableID = t.TimetableID,
                GradeID = t.GradeID,
                // ✅ FIXED: GradeName → GradeLevel
                GradeLevel = t.Grade.GradeLevel,
                SubjectID = t.SubjectID,
                SubjectName = t.Subject.Description,
                StaffID = t.StaffID,
                StaffName = t.Staff.User.FullName,
                LocationID = t.LocationID,
                // ✅ FIXED: include LocationName (relies on new nav prop `Location`)
                LocationName = t.Location != null ? t.Location.Name : null,
                DayOfWeek = t.DayOfWeek,
                Period = t.Period
            })
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<TimetableDto>>.Ok(list));
    }

    [HttpPost("timetables")]
    [Authorize(Roles = "Admin,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<object>>> CreateTimetable([FromBody] CreateTimetableDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        try
        {
            var slotTaken = await _context.Timetables
                .AnyAsync(t => t.GradeID == dto.GradeID && t.DayOfWeek == dto.DayOfWeek && t.Period == dto.Period);

            if (slotTaken)
                return BadRequest(ApiResponse<object>.Fail("This time slot is already filled for this grade."));

            var timetable = new NewtonHouse.Core.Models.Timetable
            {
                GradeID = dto.GradeID,
                SubjectID = dto.SubjectID,
                StaffID = dto.StaffID,
                LocationID = dto.LocationID,
                DayOfWeek = dto.DayOfWeek,
                Period = dto.Period
            };

            _context.Timetables.Add(timetable);
            await _context.SaveChangesAsync();

            return Ok(ApiResponse<object>.Ok(null, "Timetable slot added."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating timetable slot");
            return StatusCode(500, ApiResponse<object>.Fail("An error occurred."));
        }
    }

    private static string GetTermFromDate(DateOnly date) => date.Month switch
    {
        >= 1 and <= 3 => TermPeriods.Term1,
        >= 4 and <= 6 => TermPeriods.Term2,
        >= 7 and <= 9 => TermPeriods.Term3,
        _ => TermPeriods.Term4
    };
}
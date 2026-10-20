#nullable disable
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AssessmentsController(DBContext context, IMapper mapper) : ControllerBase
{
    private readonly DBContext _context = context;
    private readonly IMapper _mapper = mapper;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<AssessmentDto>>>> GetAll()
    {
        var list = await _context.Assessments
            .AsNoTracking()
            .Include(a => a.AssessmentType)
            .Include(a => a.AssessmentStatus)
            .Include(a => a.Subject)
            .Include(a => a.Grade)
            .Include(a => a.CreatedByStaff).ThenInclude(cs => cs.User)
            .Include(a => a.AssessmentResults).ThenInclude(r => r.Student).ThenInclude(s => s.User)
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<AssessmentDto>>.Ok(_mapper.Map<List<AssessmentDto>>(list)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<AssessmentDto>>> GetById(int id)
    {
        var assessment = await _context.Assessments
            .AsNoTracking()
            .Include(a => a.AssessmentType)
            .Include(a => a.AssessmentStatus)
            .Include(a => a.Subject)
            .Include(a => a.Grade)
            .Include(a => a.CreatedByStaff).ThenInclude(cs => cs.User)
            .Include(a => a.AssessmentResults).ThenInclude(r => r.Student).ThenInclude(s => s.User)
            .FirstOrDefaultAsync(a => a.AssessmentID == id);

        if (assessment == null)
            return NotFound(ApiResponse<AssessmentDto>.NotFound($"Assessment {id} not found."));

        return Ok(ApiResponse<AssessmentDto>.Ok(_mapper.Map<AssessmentDto>(assessment)));
    }

    [HttpPost]
    [Authorize(Roles = "Teacher,Admin,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<AssessmentDto>>> Create([FromBody] CreateAssessmentDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (!await _context.Subjects.AnyAsync(s => s.SubjectID == dto.SubjectID))
            return BadRequest(ApiResponse<AssessmentDto>.Fail($"Subject {dto.SubjectID} does not exist."));

        if (!await _context.Grades.AnyAsync(g => g.GradeID == dto.GradeID))
            return BadRequest(ApiResponse<AssessmentDto>.Fail($"Grade {dto.GradeID} does not exist."));

        if (!await _context.AssessmentTypes.AnyAsync(t => t.AssessmentTypeID == dto.AssessmentTypeID))
            return BadRequest(ApiResponse<AssessmentDto>.Fail($"Assessment type {dto.AssessmentTypeID} does not exist."));

        if (!await _context.AssessmentStatuses.AnyAsync(s => s.AssessmentStatusID == dto.AssessmentStatusID))
            return BadRequest(ApiResponse<AssessmentDto>.Fail($"Assessment status {dto.AssessmentStatusID} does not exist."));

        var assessment = _mapper.Map<Assessment>(dto);
        assessment.CreatedAt = DateTime.UtcNow;

        _context.Assessments.Add(assessment);
        await _context.SaveChangesAsync();

        var created = await _context.Assessments
            .Include(a => a.AssessmentType)
            .Include(a => a.AssessmentStatus)
            .Include(a => a.Subject)
            .Include(a => a.Grade)
            .Include(a => a.CreatedByStaff).ThenInclude(cs => cs.User)
            .Include(a => a.AssessmentResults).ThenInclude(r => r.Student).ThenInclude(s => s.User)
            .FirstAsync(a => a.AssessmentID == assessment.AssessmentID);

        return CreatedAtAction(nameof(GetById),
            new { id = created.AssessmentID },
            ApiResponse<AssessmentDto>.Ok(_mapper.Map<AssessmentDto>(created), "Assessment created."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Teacher,Admin,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<AssessmentDto>>> Update(int id, [FromBody] UpdateAssessmentDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (id != dto.AssessmentID) return BadRequest(ApiResponse<AssessmentDto>.Fail("ID mismatch."));

        var assessment = await _context.Assessments.FindAsync(id);
        if (assessment == null)
            return NotFound(ApiResponse<AssessmentDto>.NotFound($"Assessment {id} not found."));

        if (!await _context.Subjects.AnyAsync(s => s.SubjectID == dto.SubjectID))
            return BadRequest(ApiResponse<AssessmentDto>.Fail($"Subject {dto.SubjectID} does not exist."));
        if (!await _context.Grades.AnyAsync(g => g.GradeID == dto.GradeID))
            return BadRequest(ApiResponse<AssessmentDto>.Fail($"Grade {dto.GradeID} does not exist."));
        if (!await _context.AssessmentTypes.AnyAsync(t => t.AssessmentTypeID == dto.AssessmentTypeID))
            return BadRequest(ApiResponse<AssessmentDto>.Fail($"Assessment type {dto.AssessmentTypeID} does not exist."));
        if (!await _context.AssessmentStatuses.AnyAsync(s => s.AssessmentStatusID == dto.AssessmentStatusID))
            return BadRequest(ApiResponse<AssessmentDto>.Fail($"Assessment status {dto.AssessmentStatusID} does not exist."));

        assessment.AssessmentName = dto.AssessmentName;
        assessment.AssessmentDate = dto.AssessmentDate;
        assessment.DueDate = dto.DueDate;
        assessment.TotalMarks = dto.TotalMarks;
        assessment.AssessmentTypeID = dto.AssessmentTypeID;
        assessment.AssessmentStatusID = dto.AssessmentStatusID;
        assessment.SubjectID = dto.SubjectID;
        assessment.GradeID = dto.GradeID;
        assessment.ModifiedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        var updated = await _context.Assessments
            .Include(a => a.AssessmentType)
            .Include(a => a.AssessmentStatus)
            .Include(a => a.Subject)
            .Include(a => a.Grade)
            .Include(a => a.CreatedByStaff).ThenInclude(cs => cs.User)
            .Include(a => a.AssessmentResults).ThenInclude(r => r.Student).ThenInclude(s => s.User)
            .FirstAsync(a => a.AssessmentID == id);

        return Ok(ApiResponse<AssessmentDto>.Ok(_mapper.Map<AssessmentDto>(updated), "Assessment updated."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        var assessment = await _context.Assessments.FindAsync(id);
        if (assessment == null)
            return NotFound(ApiResponse<object>.NotFound($"Assessment {id} not found."));

        _context.Assessments.Remove(assessment);
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Assessment deleted."));
    }

    [HttpPost("{assessmentId:int}/results")]
    [Authorize(Roles = "Teacher,Admin,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<AssessmentResultDto>>> AddResult(
        int assessmentId, [FromQuery] int studentId, [FromBody] decimal? mark)
    {
        if (!await _context.Assessments.AnyAsync(a => a.AssessmentID == assessmentId))
            return NotFound(ApiResponse<AssessmentResultDto>.NotFound($"Assessment {assessmentId} not found."));

        if (!await _context.Students.AnyAsync(s => s.StudentID == studentId))
            return BadRequest(ApiResponse<AssessmentResultDto>.Fail($"Student {studentId} does not exist."));

        if (await _context.AssessmentResults.AnyAsync(r =>
                r.AssessmentID == assessmentId && r.StudentID == studentId))
            return BadRequest(ApiResponse<AssessmentResultDto>.Fail("Result already exists for this student."));

        var result = new AssessmentResult
        {
            AssessmentID = assessmentId,
            StudentID = studentId,
            Mark = mark,
            RecordedAt = DateTime.UtcNow
        };
        _context.AssessmentResults.Add(result);
        await _context.SaveChangesAsync();

        var created = await _context.AssessmentResults
            .Include(r => r.Student).ThenInclude(s => s.User)
            .Include(r => r.Assessment)
            .FirstAsync(r => r.ResultID == result.ResultID);

        return Ok(ApiResponse<AssessmentResultDto>.Ok(_mapper.Map<AssessmentResultDto>(created), "Result added."));
    }
    // ------------------------------------------------------------
    // GET /api/assessments/{id}/mark-entry
    // Returns every student in the assessment's grade + their existing mark
    // ------------------------------------------------------------
    [HttpGet("{id:int}/mark-entry")]
    [Authorize(Roles = "Teacher,Admin,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<object>>> GetMarkEntry(int id)
    {
        var assessment = await _context.Assessments
            .Include(a => a.Subject)
            .Include(a => a.Grade)
            .FirstOrDefaultAsync(a => a.AssessmentID == id);

        if (assessment == null)
            return NotFound(ApiResponse<object>.NotFound($"Assessment {id} not found."));

        var students = await _context.Students
            .Where(s => s.GradeID == assessment.GradeID)
            .Select(s => new
            {
                s.StudentID,
                Fullname = s.User.FullName,
                Mark = _context.AssessmentResults
                    .Where(r => r.AssessmentID == id && r.StudentID == s.StudentID)
                    .Select(r => r.Mark)
                    .FirstOrDefault()
            })
            .ToListAsync();

        return Ok(new
        {
            success = true,
            data = new
            {
                assessmentID = assessment.AssessmentID,
                assessmentName = assessment.AssessmentName,
                subjectName = assessment.Subject.Description,
                gradeName = assessment.Grade.GradeLevel + " " + assessment.Grade.ClassSymbol,
                totalMarks = assessment.TotalMarks,
                students
            }
        });
    }

    // ------------------------------------------------------------
    // POST /api/assessments/{id}/marks
    // Bulk save marks for all students in an assessment
    // ------------------------------------------------------------
    [HttpPost("{id:int}/marks")]
    [Authorize(Roles = "Teacher,Admin,HeadOfDepartment")]
    public async Task<ActionResult<ApiResponse<object>>> SaveMarks(int id, [FromBody] MarkEntryRequestDto request)
    {
        var assessment = await _context.Assessments.FindAsync(id);
        if (assessment == null)
            return NotFound(ApiResponse<object>.NotFound($"Assessment {id} not found."));

        foreach (var item in request.Marks)
        {
            var existing = await _context.AssessmentResults
                .FirstOrDefaultAsync(r => r.AssessmentID == id && r.StudentID == item.StudentID);

            if (existing != null)
            {
                existing.Mark = item.Mark;
                existing.RecordedAt = DateTime.UtcNow;
            }
            else if (item.Mark.HasValue)
            {
                _context.AssessmentResults.Add(new AssessmentResult
                {
                    AssessmentID = id,
                    StudentID = item.StudentID,
                    Mark = item.Mark,
                    RecordedAt = DateTime.UtcNow
                });
            }
        }

        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Marks saved."));
    }
}
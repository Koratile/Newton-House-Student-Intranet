#nullable disable
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.People;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Core.Services;

public interface IAdminService
{
    Task CreateStudentAsync(CreateStudentDto dto);
    Task AllocateTeacherAsync(TeacherAllocationDto dto);
    Task AssignClassTeacherAsync(ClassTeacherAssignmentDto dto);
    Task AssignSubjectsToStudentAsync(StudentSubjectSelectionDto dto);
}
public class AdminService(DBContext context) : IAdminService
{
    private readonly DBContext _context = context;
    // ------------------------------------------------------------
    // CREATE STUDENT
    // Handles: User account, Student profile, and Subject enrolment
    // ------------------------------------------------------------
    public async Task CreateStudentAsync(CreateStudentDto dto)
    {
        // 1. Validate
        if (await _context.AppUsers.AnyAsync(u => u.Username == dto.Username))
            throw new Exception("Username is already taken.");

        if (await _context.AppUsers.AnyAsync(u => u.Email == dto.Email))
            throw new Exception("Email is already registered.");

        if (!await _context.Grades.AnyAsync(g => g.GradeID == dto.GradeID))
            throw new Exception($"Grade with ID {dto.GradeID} does not exist.");

        // 2. Create the User account
        var user = new AppUser
        {
            Username = dto.Username.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 12),
            Firstname = dto.Firstname.Trim(),
            Lastname = dto.Lastname.Trim(),
            Email = dto.Email.Trim(),
            UserRole = UserRoles.Student,
            IsActive = true,
            DateCreated = DateTime.UtcNow
        };
        _context.AppUsers.Add(user);
        await _context.SaveChangesAsync(); // Save to get UserID

        // 3. Create the Student profile
        var student = new Student
        {
            UserID = user.UserID,
            GradeID = dto.GradeID,
            DOB = dto.DOB,
            EnrolmentDate = dto.EnrolmentDate,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync(); // Save to get StudentID

        // 4. Enrol in subjects (if any were provided)
        if (dto.SubjectIDs != null && dto.SubjectIDs.Count != 0)
        {
            var validSubjectIds = await _context.Subjects
                .Where(s => dto.SubjectIDs.Contains(s.SubjectID))
                .Select(s => s.SubjectID)
                .ToListAsync();

            foreach (var subjectId in validSubjectIds)
            {
                _context.StudentSubjects.Add(new StudentSubject
                {
                    StudentID = student.StudentID,
                    SubjectID = subjectId,
                    EnrolledOn = DateTime.UtcNow
                });
            }
            await _context.SaveChangesAsync();
        }
    }
    //==========ALLOCATE TEACHER============
    public async Task AllocateTeacherAsync(TeacherAllocationDto dto)
    {
        if (!await _context.Staff.AnyAsync(s => s.StaffID == dto.StaffID))
            throw new Exception($"Staff with ID {dto.StaffID} does not exist.");
        if (!await _context.Subjects.AnyAsync(s => s.SubjectID == dto.SubjectID))
            throw new Exception($"Subject with ID {dto.SubjectID} does not exist.");
        if (!await _context.Grades.AnyAsync(g => g.GradeID == dto.GradeID))
            throw new Exception($"Grade with ID {dto.GradeID} does not exist.");

        // Check if allocation already exists
        var exists = await _context.StaffSubjects.AnyAsync(ss =>
            ss.StaffID == dto.StaffID &&
            ss.SubjectID == dto.SubjectID &&
            ss.GradeID == dto.GradeID);
        if (exists)
            throw new Exception("This teacher is already allocated to this subject in this grade.");
        _context.StaffSubjects.Add(new StaffSubject
        {
            StaffID = dto.StaffID,
            SubjectID = dto.SubjectID,
            GradeID = dto.GradeID,
            IsHOD = dto.IsHOD
        });
        await _context.SaveChangesAsync();
    }
    //==========ASSIGN STUDENT'S SUBJECTS========//
    public async Task AssignSubjectsToStudentAsync(StudentSubjectSelectionDto dto)
    {
        if (!await _context.Students.AnyAsync(s => s.StudentID == dto.StudentID))
            throw new Exception($"Student with ID {dto.StudentID} does not exist.");
        // Remove existing subjects (replace with new list)
        var existing = await _context.StudentSubjects
            .Where(ss => ss.StudentID == dto.StudentID)
            .ToListAsync();
        _context.StudentSubjects.RemoveRange(existing);
        // Add the new subject selections
        var validSubjectIds = await _context.Subjects
            .Where(s => dto.SubjectIDs.Contains(s.SubjectID))
            .Select(s => s.SubjectID)
            .ToListAsync();
        foreach (var subjectId in validSubjectIds.Distinct())
        {
            _context.StudentSubjects.Add(new StudentSubject
            {
                StudentID = dto.StudentID,
                SubjectID = subjectId,
                EnrolledOn = DateTime.UtcNow
            });
        }

        await _context.SaveChangesAsync();
    }
    //============= ASSIGN CLASS TEACHER ==============//
    public async Task AssignClassTeacherAsync(ClassTeacherAssignmentDto dto)
    {
        if (!await _context.Staff.AnyAsync(s => s.StaffID == dto.StaffID))
            throw new Exception($"Staff {dto.StaffID} not found.");

        var grade = await _context.Grades.FindAsync(dto.GradeID)
            ?? throw new Exception($"Grade {dto.GradeID} not found.");

        // If another class teacher is already assigned, block it
        if (grade.ClassTeacherStaffID.HasValue && grade.ClassTeacherStaffID != dto.StaffID)
            throw new Exception("This grade already has a different class teacher assigned. Remove them first.");

        grade.ClassTeacherStaffID = dto.StaffID;
        await _context.SaveChangesAsync();
    }
}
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
    Task CreateStudentWithParentAsync(CreateStudentWithParentDto dto);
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
        //==========VALIDATE GRADE================//     
        if (!await _context.Grades.AnyAsync(g => g.GradeID == dto.GradeID))
            throw new InvalidOperationException($"Grade with ID {dto.GradeID} does not exist.");

        if (!string.IsNullOrWhiteSpace(dto.IDNumber)
            && await _context.Students.AnyAsync(s => s.IDNumber == dto.IDNumber))
            throw new InvalidOperationException("A student with this SA ID number already exists.");

        await using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            //==========GET NEXT STUDENT ID========//
            //Pulls the count of existing students + 1
            int nextStudentId = await _context.Database
                .SqlQueryRaw<int>("SELECT IDENT_CURRENT('Student') + 1")
                .FirstOrDefaultAsync();

            //==========GENERATE STUDENT NUMBER========//
            //      ST{DOB:yyMMdd}{StudentID:D4}

            string studentNumber = $"ST{dto.DOB:yyMMdd}{nextStudentId:D4}";
            //==========CREATE APPUSER========//
            var user = new AppUser
            {
                Username = studentNumber, // <-- The student number is the login!
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 12),
                Firstname = dto.Firstname.Trim(),
                Lastname = dto.Lastname.Trim(),
                Email = dto.Email.Trim(),
                UserRole = UserRoles.Student,
                IsActive = true,
                DateCreated = DateTime.UtcNow
            };
            _context.AppUsers.Add(user);
            // Save to get UserID for Student profile
            await _context.SaveChangesAsync();

            //==========CREATE STUDENT PROFILE========//
            var student = new Student
            {
                UserID = user.UserID,
                GradeID = dto.GradeID,
                DOB = dto.DOB,
                EnrolmentDate = dto.EnrolmentDate,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                IDNumber = dto.IDNumber?.Trim(),
                Gender = dto.Gender?.Trim(),
                Ethnicity = dto.Ethnicity?.Trim(),
                HomeLanguage = dto.HomeLanguage?.Trim()
            };
            _context.Students.Add(student);
            await _context.SaveChangesAsync();   // Save Student to get StudentID

            // 6. Enrol in subjects
            if (dto.SubjectIDs is { Count: > 0 })
            {
                var validSubjectIds = await _context.Subjects
                    .Where(s => dto.SubjectIDs.Contains(s.SubjectID))
                    .Select(s => s.SubjectID)
                    .ToListAsync();

                foreach (var subjectId in validSubjectIds.Distinct())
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

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    //==========ALLOCATE TEACHER============
    public async Task AllocateTeacherAsync(TeacherAllocationDto dto)
    {
        if (!await _context.Staff.AnyAsync(s => s.StaffID == dto.StaffID))
            throw new InvalidOperationException($"Staff with ID {dto.StaffID} does not exist.");

        if (!await _context.Subjects.AnyAsync(s => s.SubjectID == dto.SubjectID))
            throw new InvalidOperationException($"Subject with ID {dto.SubjectID} does not exist.");

        if (!await _context.Grades.AnyAsync(g => g.GradeID == dto.GradeID))
            throw new InvalidOperationException($"Grade with ID {dto.GradeID} does not exist.");

        var exists = await _context.StaffSubjects.AnyAsync(ss =>
            ss.StaffID == dto.StaffID &&
            ss.SubjectID == dto.SubjectID &&
            ss.GradeID == dto.GradeID);

        if (exists)
            throw new InvalidOperationException("This teacher is already allocated to this subject in this grade.");

        // If IsHOD = true, ensure no other HOD already exists for this subject
        if (dto.IsHOD)
        {
            var existingHod = await _context.StaffSubjects
                .AnyAsync(ss => ss.SubjectID == dto.SubjectID && ss.IsHOD);
            if (existingHod)
                throw new InvalidOperationException("This subject already has an HOD. Remove them first.");
        }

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
            throw new InvalidOperationException($"Student with ID {dto.StudentID} does not exist.");

        if (dto.SubjectIDs is null || dto.SubjectIDs.Count == 0)
            throw new InvalidOperationException("Please select at least one subject.");

        // Resolve valid subject IDs before mutating
        var validSubjectIds = await _context.Subjects
            .Where(s => dto.SubjectIDs.Contains(s.SubjectID))
            .Select(s => s.SubjectID)
            .ToListAsync();

        if (validSubjectIds.Count == 0)
            throw new InvalidOperationException("None of the selected subjects exist.");

        await using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            // Replace existing subjects with the new list
            var existing = await _context.StudentSubjects
                .Where(ss => ss.StudentID == dto.StudentID)
                .ToListAsync();
            _context.StudentSubjects.RemoveRange(existing);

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
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    //============= ASSIGN CLASS TEACHER ==============//
    public async Task AssignClassTeacherAsync(ClassTeacherAssignmentDto dto)
    {
        if (!await _context.Staff.AnyAsync(s => s.StaffID == dto.StaffID))
            throw new InvalidOperationException($"Staff {dto.StaffID} not found.");

        var grade = await _context.Grades.FindAsync(dto.GradeID)
            ?? throw new InvalidOperationException($"Grade {dto.GradeID} not found.");

        if (grade.ClassTeacherStaffID.HasValue && grade.ClassTeacherStaffID != dto.StaffID)
            throw new InvalidOperationException("This grade already has a different class teacher assigned. Remove them first.");

        grade.ClassTeacherStaffID = dto.StaffID;
        await _context.SaveChangesAsync();
    }

    //==========CREATE STUDENT WITH PARENT============
    public async Task CreateStudentWithParentAsync(CreateStudentWithParentDto dto)
    {
        // 1. Validate parent or sibling is specified
        if (string.IsNullOrWhiteSpace(dto.ExistingSiblingId) && string.IsNullOrWhiteSpace(dto.ParentEmail))
            throw new InvalidOperationException("You must either link to an existing sibling OR provide new parent details.");

        await using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            // 2. Create the student user + profile
            var studentUser = new AppUser
            {
                Username = dto.Username.Trim(),
                Email = dto.Email.Trim(),
                Firstname = dto.Firstname.Trim(),
                Lastname = dto.Lastname.Trim(),
                UserRole = UserRoles.Student,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 12),
                IsActive = true,
                DateCreated = DateTime.UtcNow
            };
            _context.AppUsers.Add(studentUser);
            await _context.SaveChangesAsync();

            var student = new Student
            {
                UserID = studentUser.UserID,
                GradeID = dto.GradeID,
                DOB = dto.DOB,
                EnrolmentDate = dto.EnrolmentDate,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            // 3. Find or create the parent
            int parentId;
            if (!string.IsNullOrWhiteSpace(dto.ExistingSiblingId))
            {
                // Find the parent of the sibling
                var siblingParent = await _context.Students
                    .Where(s => s.IDNumber == dto.ExistingSiblingId)
                    .SelectMany(s => s.Parents)
                    .FirstOrDefaultAsync();

                if (siblingParent is null)
                    throw new InvalidOperationException("Sibling not found or has no linked parent.");

                parentId = siblingParent.ParentID;
            }
            else
            {
                // Create new parent user
                var parentUser = new AppUser
                {
                    Username = dto.ParentUsername.Trim(),
                    Email = dto.ParentEmail.Trim(),
                    Firstname = dto.ParentFirstname.Trim(),
                    Lastname = dto.ParentLastname.Trim(),
                    UserRole = UserRoles.Parent,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.ParentPassword, workFactor: 12),
                    IsActive = true,
                    DateCreated = DateTime.UtcNow
                };
                _context.AppUsers.Add(parentUser);
                await _context.SaveChangesAsync();

                var parent = new Parent
                {
                    UserID = parentUser.UserID,
                    Relationship = "Parent",
                    ContactNumber = dto.ParentPhone,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };
                _context.Parents.Add(parent);
                await _context.SaveChangesAsync();
                parentId = parent.ParentID;
            }

            // 4. Link parent to student via ParentStudent
            var parentEntity = await _context.Parents
                .Include(p => p.Students)
                .FirstOrDefaultAsync(p => p.ParentID == parentId);

            if (parentEntity != null)
            {
                parentEntity.Students.Add(student);
            }

            // 5. Enrol in subjects
            if (dto.SubjectIDs is { Count: > 0 })
            {
                foreach (var subjectId in dto.SubjectIDs.Distinct())
                {
                    _context.StudentSubjects.Add(new StudentSubject
                    {
                        StudentID = student.StudentID,
                        SubjectID = subjectId,
                        EnrolledOn = DateTime.UtcNow
                    });
                }
            }

            await _context.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }
}
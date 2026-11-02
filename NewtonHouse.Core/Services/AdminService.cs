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
    Task CreateTeacherAsync(CreateTeacherDto dto);
}

public class AdminService(DBContext context) : IAdminService
{
    private readonly DBContext _context = context;

    // ------------------------------------------------------------
    // CREATE STUDENT (Without Parent - kept for safety)
    // ------------------------------------------------------------
    public async Task CreateStudentAsync(CreateStudentDto dto)
    {
        if (!await _context.Grades.AnyAsync(g => g.GradeID == dto.GradeID))
            throw new InvalidOperationException($"Grade with ID {dto.GradeID} does not exist.");

        if (!string.IsNullOrWhiteSpace(dto.IDNumber)
            && await _context.Students.AnyAsync(s => s.IDNumber == dto.IDNumber))
            throw new InvalidOperationException("A student with this SA ID number already exists.");

        await using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            var user = new AppUser
            {
                Username = $"pending_{Guid.NewGuid():N}",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 12),
                Firstname = dto.Firstname.Trim(),
                Lastname = dto.Lastname.Trim(),
                Email = dto.Email.Trim(),
                UserRole = UserRoles.Student,
                IsActive = true,
                DateCreated = DateTime.UtcNow
            };
            _context.AppUsers.Add(user);
            await _context.SaveChangesAsync();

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
            await _context.SaveChangesAsync();

            var studentNumber = $"ST{student.StudentID:D4}";
            user.Username = studentNumber;
            await _context.SaveChangesAsync();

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

    // ------------------------------------------------------------
    // CREATE STUDENT WITH PARENT (Used by the Admin Wizard)
    // ------------------------------------------------------------
    public async Task CreateStudentWithParentAsync(CreateStudentWithParentDto dto)
    {
        if (!await _context.Grades.AnyAsync(g => g.GradeID == dto.GradeID))
            throw new InvalidOperationException($"Grade {dto.GradeID} does not exist.");

        if (!string.IsNullOrWhiteSpace(dto.IDNumber) && await _context.Students.AnyAsync(s => s.IDNumber == dto.IDNumber))
            throw new InvalidOperationException("A student with this SA ID number already exists.");

        await using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            // =========================================================
            // STEP 1: FIND OR CREATE THE PARENT
            // =========================================================
            Parent parentProfile = null;

            var existingParentUser = await _context.AppUsers
                .FirstOrDefaultAsync(u => u.Email == dto.ParentEmail && u.UserRole == UserRoles.Parent);

            if (existingParentUser != null)
            {
                parentProfile = await _context.Parents.FirstOrDefaultAsync(p => p.UserID == existingParentUser.UserID);

                // ---- SELF-HEAL: orphaned AppUser with no Parent profile ----
                if (parentProfile == null)
                {
                    parentProfile = new Parent
                    {
                        UserID = existingParentUser.UserID,
                        Relationship = dto.ParentRelationship ?? "Guardian",
                        ContactNumber = dto.ParentPhone,
                        IDNumber = dto.ParentIDNumber?.Trim(),
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Parents.Add(parentProfile);
                    await _context.SaveChangesAsync();

                    if (!string.IsNullOrWhiteSpace(dto.ParentAddressLine1))
                    {
                        _context.ParentAddresses.Add(new ParentAddress
                        {
                            ParentID = parentProfile.ParentID,
                            AddressType = "Home",
                            Line1 = dto.ParentAddressLine1,
                            Line2 = dto.ParentAddressLine2,
                            Suburb = dto.ParentAddressSuburb,
                            City = dto.ParentAddressCity,
                            Province = dto.ParentAddressProvince,
                            PostalCode = dto.ParentAddressPostalCode,
                            Country = "South Africa",
                            IsPrimary = true,
                            ModifiedAt = DateTime.UtcNow
                        });
                        await _context.SaveChangesAsync();
                    }
                }
                // If the address is missing on an existing parent, add it
                else if (!string.IsNullOrWhiteSpace(dto.ParentAddressLine1)
                    && !await _context.ParentAddresses.AnyAsync(a => a.ParentID == parentProfile.ParentID))
                {
                    _context.ParentAddresses.Add(new ParentAddress
                    {
                        ParentID = parentProfile.ParentID,
                        AddressType = "Home",
                        Line1 = dto.ParentAddressLine1,
                        Line2 = dto.ParentAddressLine2,
                        Suburb = dto.ParentAddressSuburb,
                        City = dto.ParentAddressCity,
                        Province = dto.ParentAddressProvince,
                        PostalCode = dto.ParentAddressPostalCode,
                        Country = "South Africa",
                        IsPrimary = true,
                        ModifiedAt = DateTime.UtcNow
                    });
                    await _context.SaveChangesAsync();
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(dto.ParentPassword))
                    throw new InvalidOperationException("Parent Password is required for a new parent.");

                var parentUser = new AppUser
                {
                    Username = !string.IsNullOrWhiteSpace(dto.ParentUsername) ? dto.ParentUsername.Trim() : dto.ParentEmail.Split('@')[0] + Guid.NewGuid().ToString("N").Substring(0, 4),
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.ParentPassword, workFactor: 12),
                    Firstname = dto.ParentFirstname?.Trim(),
                    Lastname = dto.ParentLastname?.Trim(),
                    Email = dto.ParentEmail.Trim(),
                    UserRole = UserRoles.Parent,
                    IsActive = true,
                    DateCreated = DateTime.UtcNow
                };
                _context.AppUsers.Add(parentUser);
                await _context.SaveChangesAsync();

                parentProfile = new Parent
                {
                    UserID = parentUser.UserID,
                    Relationship = dto.ParentRelationship ?? "Guardian",
                    ContactNumber = dto.ParentPhone,
                    IDNumber = dto.ParentIDNumber?.Trim(),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Parents.Add(parentProfile);
                await _context.SaveChangesAsync();

                if (!string.IsNullOrWhiteSpace(dto.ParentAddressLine1))
                {
                    var address = new ParentAddress
                    {
                        ParentID = parentProfile.ParentID,
                        AddressType = "Home",
                        Line1 = dto.ParentAddressLine1,
                        Line2 = dto.ParentAddressLine2,
                        Suburb = dto.ParentAddressSuburb,
                        City = dto.ParentAddressCity,
                        Province = dto.ParentAddressProvince,
                        PostalCode = dto.ParentAddressPostalCode,
                        Country = "South Africa",
                        IsPrimary = true,
                        ModifiedAt = DateTime.UtcNow
                    };
                    _context.ParentAddresses.Add(address);
                    await _context.SaveChangesAsync();
                }
            }

            // =========================================================
            // STEP 2: CREATE THE STUDENT
            // =========================================================
            var studentUser = new AppUser
            {
                Username = $"pending_{Guid.NewGuid():N}",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 12),
                Firstname = dto.Firstname.Trim(),
                Lastname = dto.Lastname.Trim(),
                Email = dto.Email.Trim(),
                UserRole = UserRoles.Student,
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
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                IDNumber = dto.IDNumber?.Trim(),
                Gender = dto.Gender?.Trim(),
                Ethnicity = dto.Ethnicity?.Trim(),
                HomeLanguage = dto.HomeLanguage?.Trim()
            };
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            var studentNumber = $"ST{student.StudentID:D4}";
            studentUser.Username = studentNumber;
            await _context.SaveChangesAsync();

            // =========================================================
            // STEP 3: LINK PARENT AND STUDENT
            // =========================================================
            parentProfile.Students.Add(student);
            await _context.SaveChangesAsync();

            // =========================================================
            // STEP 4: ENROL IN SUBJECTS
            // =========================================================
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

    // ------------------------------------------------------------
    // ALLOCATE TEACHER
    // ------------------------------------------------------------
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
            ss.GradeID == dto.GradeID &&
            ss.GroupName == dto.GroupName);

        if (exists)
            throw new InvalidOperationException("This teacher is already allocated to this subject in this grade and group.");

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
            IsHOD = dto.IsHOD,
            GroupName = dto.GroupName
        });
        await _context.SaveChangesAsync();
    }

    // ------------------------------------------------------------
    // ASSIGN STUDENT'S SUBJECTS
    // ------------------------------------------------------------
    public async Task AssignSubjectsToStudentAsync(StudentSubjectSelectionDto dto)
    {
        if (!await _context.Students.AnyAsync(s => s.StudentID == dto.StudentID))
            throw new InvalidOperationException($"Student with ID {dto.StudentID} does not exist.");

        if (dto.SubjectIDs is null || dto.SubjectIDs.Count == 0)
            throw new InvalidOperationException("Please select at least one subject.");

        var validSubjectIds = await _context.Subjects
            .Where(s => dto.SubjectIDs.Contains(s.SubjectID))
            .Select(s => s.SubjectID)
            .ToListAsync();

        if (validSubjectIds.Count == 0)
            throw new InvalidOperationException("None of the selected subjects exist.");

        await using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            var existing = await _context.StudentSubjects
                .Where(ss => ss.StudentID == dto.StudentID)
                .ToListAsync();
            _context.StudentSubjects.RemoveRange(existing);

            foreach (var subjectId in validSubjectIds.Distinct())
            {
                var groupName = dto.GroupNames != null && dto.GroupNames.ContainsKey(subjectId) ? dto.GroupNames[subjectId] : null;

                _context.StudentSubjects.Add(new StudentSubject
                {
                    StudentID = dto.StudentID,
                    SubjectID = subjectId,
                    EnrolledOn = DateTime.UtcNow,
                    GroupName = groupName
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

    // ------------------------------------------------------------
    // ASSIGN CLASS TEACHER
    // ------------------------------------------------------------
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

    // ------------------------------------------------------------
    // CREATE TEACHER (Staff + AppUser + Subject allocation)
    // ------------------------------------------------------------
    public async Task CreateTeacherAsync(CreateTeacherDto dto)
    {
        // ---- Basic validation ----
        if (dto is null)
            throw new InvalidOperationException("Request body is required.");
        if (string.IsNullOrWhiteSpace(dto.Email))
            throw new InvalidOperationException("Email is required.");
        if (string.IsNullOrWhiteSpace(dto.Password))
            throw new InvalidOperationException("Password is required.");
        if (string.IsNullOrWhiteSpace(dto.Firstname) || string.IsNullOrWhiteSpace(dto.Lastname))
            throw new InvalidOperationException("First name and last name are required.");

        var allowedRoles = new[]
        {
            UserRoles.Teacher,
            UserRoles.HeadOfDepartment,
            UserRoles.Principal,
            UserRoles.VicePrincipal,
            UserRoles.Support
        };
        if (!allowedRoles.Contains(dto.UserRole))
            throw new InvalidOperationException($"'{dto.UserRole}' is not a valid staff role.");

        if (await _context.AppUsers.AnyAsync(u => u.Email == dto.Email.Trim()))
            throw new InvalidOperationException("A user with this email already exists.");

        // ---- Defensive: make sure the list is never null ----
        var assignments = dto.Subjects ?? new List<TeacherSubjectAssignmentDto>();

        // ---- Validate subjects exist ----
        var requestedSubjectIds = assignments.Select(s => s.SubjectID).Distinct().ToList();
        if (requestedSubjectIds.Count > 0)
        {
            var foundSubjectIds = await _context.Subjects
                .Where(s => requestedSubjectIds.Contains(s.SubjectID))
                .Select(s => s.SubjectID)
                .ToListAsync();

            var missing = requestedSubjectIds.Except(foundSubjectIds).ToList();
            if (missing.Count > 0)
                throw new InvalidOperationException($"Unknown subject ID(s): {string.Join(", ", missing)}");
        }

        // ---- Validate grades exist ----
        var requestedGradeIds = assignments
            .Where(s => s.GradeID.HasValue)
            .Select(s => s.GradeID!.Value)
            .Distinct()
            .ToList();
        if (requestedGradeIds.Count > 0)
        {
            var foundGradeIds = await _context.Grades
                .Where(g => requestedGradeIds.Contains(g.GradeID))
                .Select(g => g.GradeID)
                .ToListAsync();

            var missing = requestedGradeIds.Except(foundGradeIds).ToList();
            if (missing.Count > 0)
                throw new InvalidOperationException($"Unknown grade ID(s): {string.Join(", ", missing)}");
        }

        // ---- Reject duplicate (Subject, Grade, Group) tuples in the same request ----
        var duplicateTuples = assignments
            .GroupBy(a => new
            {
                a.SubjectID,
                GradeID = a.GradeID ?? 0,
                Group = (a.GroupName ?? string.Empty).Trim().ToLowerInvariant()
            })
            .Where(g => g.Count() > 1)
            .Select(g => $"Subject {g.Key.SubjectID} / Grade {g.Key.GradeID} / Group '{g.Key.Group}'")
            .ToList();

        if (duplicateTuples.Count > 0)
            throw new InvalidOperationException(
                $"Duplicate subject allocations in request: {string.Join("; ", duplicateTuples)}");

        // ---- HOD uniqueness: one HOD per subject ----
        var hodSubjectIds = assignments
            .Where(s => s.IsHOD)
            .Select(s => s.SubjectID)
            .Distinct()
            .ToList();

        if (hodSubjectIds.Count > 0)
        {
            // More than one HOD entry for the same subject in the same request
            var duplicateHods = assignments
                .Where(s => s.IsHOD)
                .GroupBy(s => s.SubjectID)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateHods.Count > 0)
                throw new InvalidOperationException(
                    $"You cannot mark the same subject as HOD more than once: {string.Join(", ", duplicateHods)}");

            var existingHods = await _context.StaffSubjects
                .Where(ss => hodSubjectIds.Contains(ss.SubjectID) && ss.IsHOD)
                .Select(ss => ss.SubjectID)
                .ToListAsync();

            if (existingHods.Count > 0)
                throw new InvalidOperationException(
                    $"Subject(s) {string.Join(", ", existingHods)} already have an HOD. Remove them first.");
        }

        await using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            // ---- Unique username ----
            var username = !string.IsNullOrWhiteSpace(dto.Username)
                ? dto.Username.Trim()
                : dto.Email.Split('@')[0];

            if (await _context.AppUsers.AnyAsync(u => u.Username == username))
                username = $"{username}_{Guid.NewGuid():N}".Substring(0, 100);

            // ---- 1. AppUser ----
            var user = new AppUser
            {
                Username = username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 12),
                Firstname = dto.Firstname.Trim(),
                Lastname = dto.Lastname.Trim(),
                Email = dto.Email.Trim(),
                UserRole = dto.UserRole,
                IsActive = true,
                DateCreated = DateTime.UtcNow
            };
            _context.AppUsers.Add(user);
            await _context.SaveChangesAsync();

            // ---- 2. Staff ----
            var staff = new Staff
            {
                UserID = user.UserID,
                ContactNumber = dto.ContactNumber?.Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _context.Staff.Add(staff);
            await _context.SaveChangesAsync();

            // ---- 3. Subject allocations ----
            foreach (var assignment in assignments)
            {
                _context.StaffSubjects.Add(new StaffSubject
                {
                    StaffID = staff.StaffID,
                    SubjectID = assignment.SubjectID,
                    GradeID = assignment.GradeID,
                    GroupName = string.IsNullOrWhiteSpace(assignment.GroupName)
                                    ? null
                                    : assignment.GroupName.Trim(),
                    IsHOD = assignment.IsHOD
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
}
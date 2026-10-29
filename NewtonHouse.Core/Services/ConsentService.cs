#nullable disable
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Consent;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Core.Services;

public interface IConsentService
{
    Task<List<ConsentCurrentDto>> GetStudentConsentsAsync(int studentId, int callerUserId);
    Task<ConsentReceiptDto> SignConsentAsync(SignConsentRequest request, int parentUserId, string ipAddress);
    Task<ConsentDto> GetConsentByIdAsync(int consentId, int callerUserId);

    // NEW: Used by the dynamic form to resolve the DB ID from the hardcoded code (e.g. "Media")
    Task<int> GetConsentTypeIdByCodeAsync(string code);
}

public class ConsentService(DBContext db) : IConsentService
{
    private readonly DBContext _db = db;

    public async Task<List<ConsentCurrentDto>> GetStudentConsentsAsync(int studentId, int callerUserId)
    {
        await EnsureCallerMayAccessStudentAsync(studentId, callerUserId);

        var consents = await _db.vw_StudentConsentCurrents
            .AsNoTracking()
            .Where(v => v.StudentID == studentId)
            .Select(v => new ConsentCurrentDto
            {
                StudentID = v.StudentID,
                ConsentTypeID = v.ConsentTypeID,
                ConsentCode = v.ConsentCode,
                ConsentName = v.ConsentName,
                IsRequired = v.IsRequired,
                CurrentFormVersion = v.CurrentFormVersion,
                SignedAt = v.SignedAt,
                SignedVersion = v.SignedVersion,
                IsSigned = v.IsSigned ?? false,
                IsSignedThisYear = v.IsSignedThisYear ?? false
            })
            .ToListAsync();

        return consents;
    }

    public async Task<ConsentReceiptDto> SignConsentAsync(SignConsentRequest request, int parentUserId, string ipAddress)
    {
        // 1. Student must exist
        var student = await _db.Students
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.StudentID == request.StudentID)
            ?? throw new InvalidOperationException("Student not found.");

        // 2. Parent must exist
        var parent = await _db.Parents
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.UserID == parentUserId)
            ?? throw new InvalidOperationException("Parent profile not found.");

        // 3. Parent must be linked to this student — CRITICAL security check
        var isLinked = await _db.Parents
            .Where(p => p.ParentID == parent.ParentID)
            .SelectMany(p => p.Students)
            .AnyAsync(s => s.StudentID == student.StudentID);

        if (!isLinked)
            throw new UnauthorizedAccessException("You are not linked to this student.");

        // 4. Consent type must exist
        var consentType = await _db.ConsentTypes.FindAsync(request.ConsentTypeID)
            ?? throw new InvalidOperationException("Consent type not found.");

        // 5. No duplicate consent in the same year for the same type
        var year = DateTime.UtcNow.Year;
        var alreadySigned = await _db.StudentConsents
            .AnyAsync(sc => sc.StudentID == request.StudentID &&
                            sc.ConsentTypeID == request.ConsentTypeID &&
                            sc.RevokedAt == null &&
                            sc.SignedAt.Year == year);

        if (alreadySigned)
            throw new InvalidOperationException("This consent has already been signed this year. Revoke the existing one before re-signing.");

        // 6. Persist
        var newConsent = new StudentConsent
        {
            StudentID = request.StudentID,
            ConsentTypeID = request.ConsentTypeID,
            ConsentVersion = consentType.Version,
            SignedAt = DateTime.UtcNow,
            SignedByParentID = parent.ParentID,
            IpAddress = ipAddress,
            Notes = request.Notes
        };

        _db.StudentConsents.Add(newConsent);
        await _db.SaveChangesAsync();

        return new ConsentReceiptDto
        {
            ConsentID = newConsent.ConsentID,
            ConsentTypeName = consentType.DisplayName,
            SignedAt = newConsent.SignedAt,
            IpAddress = newConsent.IpAddress,
            StudentName = student.User.FullName,
            ParentName = parent.User.FullName
        };
    }

    public async Task<ConsentDto> GetConsentByIdAsync(int consentId, int callerUserId)
    {
        var consent = await _db.StudentConsents
            .AsNoTracking()
            .Include(c => c.ConsentType)
            .Include(c => c.Student).ThenInclude(s => s.User)
            .Include(c => c.SignedByParent).ThenInclude(p => p.User)
            .FirstOrDefaultAsync(c => c.ConsentID == consentId)
            ?? throw new InvalidOperationException("Consent not found.");

        await EnsureCallerMayAccessStudentAsync(consent.StudentID, callerUserId);

        return new ConsentDto
        {
            ConsentID = consent.ConsentID,
            StudentID = consent.StudentID,
            ConsentTypeID = consent.ConsentTypeID,
            ConsentCode = consent.ConsentType.Code,
            ConsentName = consent.ConsentType.DisplayName,
            ConsentVersion = consent.ConsentVersion,
            SignedAt = consent.SignedAt,
            SignedByParentID = consent.SignedByParentID,
            SignedByParentName = consent.SignedByParent?.User?.FullName,
            IpAddress = consent.IpAddress,
            Notes = consent.Notes
        };
    }

    // ------------------------------------------------------------
    // NEW: Resolve the ConsentTypeID from the hardcoded code
    // ------------------------------------------------------------
    public async Task<int> GetConsentTypeIdByCodeAsync(string code)
    {
        var consentType = await _db.ConsentTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Code == code);

        return consentType?.ConsentTypeID ?? 0;
    }

    // ------------------------------------------------------------
    // Authorization helper — who can read a student's consents?
    //   Admin / HeadOfDepartment → any student
    //   Parent → only their linked students
    //   Student → only themselves
    //   Teacher → deny (consents are private)
    // ------------------------------------------------------------
    private async Task EnsureCallerMayAccessStudentAsync(int studentId, int callerUserId)
    {
        var caller = await _db.AppUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserID == callerUserId)
            ?? throw new UnauthorizedAccessException("Caller not found.");

        if (caller.UserRole is "Admin" or "HeadOfDepartment")
            return;

        if (caller.UserRole == "Student")
        {
            var selfId = await _db.Students
                .Where(s => s.UserID == callerUserId)
                .Select(s => (int?)s.StudentID)
                .FirstOrDefaultAsync();

            if (selfId != studentId)
                throw new UnauthorizedAccessException("Students may only view their own consents.");

            return;
        }

        if (caller.UserRole == "Parent")
        {
            var isLinked = await _db.Parents
                .Where(p => p.UserID == callerUserId)
                .SelectMany(p => p.Students)
                .AnyAsync(s => s.StudentID == studentId);

            if (!isLinked)
                throw new UnauthorizedAccessException("You are not linked to this student.");

            return;
        }

        throw new UnauthorizedAccessException("You do not have permission to view consents.");
    }
}
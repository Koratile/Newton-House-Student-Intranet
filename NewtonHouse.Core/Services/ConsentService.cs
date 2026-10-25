#nullable disable
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Consent;
using NewtonHouse.Core.Models;
using NewtonHouse.Core.Services;

namespace NewtonHouse.Api.Services;

public interface IConsentService
{
    Task<List<ConsentCurrentDto>> GetStudentConsentsAsync(int studentId);
    Task<ConsentReceiptDto> SignConsentAsync(SignConsentRequest request, int parentUserId, string ipAddress);
    Task<ConsentDto> GetConsentByIdAsync(int consentId);
}

public class ConsentService : IConsentService
{
    private readonly DBContext _db;

    public ConsentService(DBContext db)
    {
        _db = db;
    }

    public async Task<List<ConsentCurrentDto>> GetStudentConsentsAsync(int studentId)
    {
        // Query the view Arlo created for fast reads.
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
                // View columns are nullable (bool?) — coalesce to false
                IsSigned = v.IsSigned ?? false,
                IsSignedThisYear = v.IsSignedThisYear ?? false
            })
            .ToListAsync();

        return consents;
    }

    public async Task<ConsentReceiptDto> SignConsentAsync(SignConsentRequest request, int parentUserId, string ipAddress)
    {
        // 1. Verify Student Exists
        var student = await _db.Students
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.StudentID == request.StudentID);

        if (student == null) throw new Exception("Student not found.");

        // 2. Find the Parent by UserID
        var parent = await _db.Parents
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.UserID == parentUserId);

        if (parent == null) throw new Exception("Parent profile not found.");

        // 3. Verify Consent Type Exists & get Current Version
        var consentType = await _db.ConsentTypes.FindAsync(request.ConsentTypeID);
        if (consentType == null) throw new Exception("Consent type not found.");

        // 4. Create the Signature Record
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

        // Note: The DB trigger 'trg_StudentConsent_Audit' automatically logs this!
        await _db.SaveChangesAsync();

        // 5. Return the receipt data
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

    public async Task<ConsentDto> GetConsentByIdAsync(int consentId)
    {
        var consent = await _db.StudentConsents
            .AsNoTracking()
            .Include(c => c.ConsentType)
            .Include(c => c.Student).ThenInclude(s => s.User)
            .Include(c => c.SignedByParent).ThenInclude(p => p.User)
            .FirstOrDefaultAsync(c => c.ConsentID == consentId);

        if (consent == null) throw new Exception("Consent not found.");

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
}
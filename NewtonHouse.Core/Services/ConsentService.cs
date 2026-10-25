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
    Task<bool> SignConsentAsync(SignConsentRequest request, int parentUserId, string ipAddress);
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
        // Query the view Arlo created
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
                IsSigned = (bool)v.IsSigned,
                IsSignedThisYear = (bool)v.IsSignedThisYear
            })
            .ToListAsync();

        return consents;
    }

    public async Task<bool> SignConsentAsync(SignConsentRequest request, int parentUserId, string ipAddress)
    {
        // 1. Verify Student Exists
        var student = await _db.Students.FindAsync(request.StudentID);
        if (student == null) throw new Exception("Student not found.");

        // 2. Find the Parent (DB expects ParentID for SignedByParentID)
        var parent = await _db.Parents.FirstOrDefaultAsync(p => p.UserID == parentUserId);
        if (parent == null) throw new Exception("Parent profile not found.");

        // 3. Verify Consent Type Exists & get Current Version
        var consentType = await _db.ConsentTypes.FindAsync(request.ConsentTypeID);
        if (consentType == null) throw new Exception("Consent type not found.");

        // 4. Create the Signature Record
        var newConsent = new StudentConsent
        {
            StudentID = request.StudentID,
            ConsentTypeID = request.ConsentTypeID,
            ConsentVersion = consentType.Version, // Use the version from the ConsentType table
            SignedAt = DateTime.UtcNow,
            SignedByParentID = parent.ParentID,
            IpAddress = ipAddress,
            Notes = request.Notes
        };

        _db.StudentConsents.Add(newConsent);

        // Note: The DB trigger 'trg_StudentConsent_Audit' will automatically log this action!
        await _db.SaveChangesAsync();

        return true;
    }
}
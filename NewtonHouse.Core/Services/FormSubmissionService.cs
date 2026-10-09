using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Form;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Core.Services;

public class FormSubmissionService
{
    private readonly DBContext _db;
    private readonly ILogger<FormSubmissionService> _logger;

    public FormSubmissionService(DBContext db, ILogger<FormSubmissionService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<int> SubmitAsync(
        FormCatalogEntry definition,
        Dictionary<string, string?> values,
        Dictionary<string, bool> checkboxes,
        int? studentId,
        int? parentId,
        CancellationToken ct = default)
    {
        // Fold checkboxes into values as Yes/No
        foreach (var cb in checkboxes)
        {
            values[cb.Key] = cb.Value ? "Yes" : "No";
        }

        // Ensure a Form row exists for this type
        var form = await _db.Forms
            .FirstOrDefaultAsync(f => f.FormType == definition.FormType, ct);

        if (form is null)
        {
            form = new Form
            {
                FormType = definition.FormType,
                DigitalForm = definition.Title
            };
            _db.Forms.Add(form);
            await _db.SaveChangesAsync(ct);
        }

        // Structured JSON payload — searchable via JSON_VALUE
        var payload = new
        {
            slug = definition.Slug,
            title = definition.Title,
            version = 1,
            submittedAt = DateTime.UtcNow,
            parentId,
            studentId,
            values,
            checkboxes
        };

        var signed = new SignedForm
        {
            FormID = form.FormID,
            StudentID = studentId ?? 0,
            ParentID = parentId ?? 0,
            SignedDate = DateTime.UtcNow,
            FileReference = JsonSerializer.Serialize(payload)
        };

        _db.SignedForms.Add(signed);
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation(
            "Form '{Form}' submitted by parent {ParentId} for student {StudentId}. SignedFormID={Id}",
            definition.Title, parentId, studentId, signed.SignedFormID);

        return signed.SignedFormID;
    }
}
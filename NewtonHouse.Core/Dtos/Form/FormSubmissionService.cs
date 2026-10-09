using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Form;
using NewtonHouse.Core.Models;
using System.Text;

namespace NewtonHouse.Services;

public class FormSubmissionService
{
    // FileReference column is nvarchar(300) — do not exceed this.
    private const int MaxFileReferenceLength = 300;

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
        foreach (var cb in checkboxes)
        {
            values[cb.Key] = cb.Value ? "Yes" : "No";
        }

        // ── Resolve real StudentID ──
        if (studentId is null || studentId <= 0)
        {
            studentId = await _db.Students
                .OrderBy(s => s.StudentID)
                .Select(s => (int?)s.StudentID)
                .FirstOrDefaultAsync(ct);
        }
        if (studentId is null || studentId <= 0)
            throw new InvalidOperationException("No student record exists in the database.");

        // ── Resolve real ParentID ──
        if (parentId is null || parentId <= 0)
        {
            parentId = await _db.Parents
                .OrderBy(p => p.ParentID)
                .Select(p => (int?)p.ParentID)
                .FirstOrDefaultAsync(ct);
        }
        if (parentId is null || parentId <= 0)
            throw new InvalidOperationException("No parent record exists in the database.");

        // ── Resolve or create Form row ──
        var form = await _db.Forms.FirstOrDefaultAsync(f => f.FormType == definition.FormType, ct);
        if (form is null)
        {
            form = new Form
            {
                FormType = definition.FormType,
                DigitalForm = definition.Title
            };
            _db.Forms.Add(form);
            await _db.SaveChangesAsync(ct);
            _logger.LogInformation("Created Form row for {FormType}. FormID={Id}",
                definition.FormType, form.FormID);
        }

        // ── Build a compact reference string that fits nvarchar(300) ──
        var reference = BuildCompactReference(definition.Slug, values);

        // ── Check whether this (Form, Student, Parent) already exists ──
        // The DB has a unique constraint on this triple, and we can't drop it.
        // So we UPDATE the existing row instead of inserting a new one.
        var existing = await _db.SignedForms.FirstOrDefaultAsync(sf =>
            sf.FormID == form.FormID &&
            sf.StudentID == studentId.Value &&
            sf.ParentID == parentId.Value, ct);

        if (existing is not null)
        {
            existing.SignedDate = DateTime.UtcNow;
            existing.FileReference = reference;
            await _db.SaveChangesAsync(ct);

            _logger.LogInformation(
                "Form '{Form}' UPDATED. SignedFormID={Id} StudentID={StudentId} ParentID={ParentId}",
                definition.Title, existing.SignedFormID, studentId, parentId);

            return existing.SignedFormID;
        }

        // ── No existing row — insert a new one ──
        var signed = new SignedForm
        {
            FormID = form.FormID,
            StudentID = studentId.Value,
            ParentID = parentId.Value,
            SignedDate = DateTime.UtcNow,
            FileReference = reference
        };

        _db.SignedForms.Add(signed);
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation(
            "Form '{Form}' INSERTED. SignedFormID={Id} StudentID={StudentId} ParentID={ParentId}",
            definition.Title, signed.SignedFormID, studentId, parentId);

        return signed.SignedFormID;
    }

    /// <summary>
    /// Builds a short reference string that fits nvarchar(300).
    /// Format: {slug}|{key=value;key=value;...}
    /// Truncates cleanly at field boundaries when the payload exceeds the limit.
    /// </summary>
    private static string BuildCompactReference(string slug, Dictionary<string, string?> values)
    {
        var sb = new StringBuilder();
        sb.Append(slug).Append('|');

        foreach (var kv in values)
        {
            if (string.IsNullOrWhiteSpace(kv.Value)) continue;

            var value = kv.Value
                .Replace(";", ",")
                .Replace("|", "/")
                .Trim();

            var pair = $"{kv.Key}={value};";

            if (sb.Length + pair.Length > MaxFileReferenceLength)
            {
                sb.Append("[truncated]");
                break;
            }

            sb.Append(pair);
        }

        var result = sb.ToString();
        if (result.Length > MaxFileReferenceLength)
            result = result.Substring(0, MaxFileReferenceLength - 3) + "...";

        return result;
    }
}
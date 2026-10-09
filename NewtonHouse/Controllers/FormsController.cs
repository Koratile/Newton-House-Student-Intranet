#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Form;
using NewtonHouse.Core.Security;
using NewtonHouse.Core.Services;
using NewtonHouse.ViewModels;

namespace NewtonHouse.Controllers;

[Authorize]
public class FormsController : Controller
{
    private readonly DBContext _db;
    private readonly FormSubmissionService _submission;
    private readonly ILogger<FormsController> _logger;

    public FormsController(
        DBContext db,
        FormSubmissionService submission,
        ILogger<FormsController> logger)
    {
        _db = db;
        _submission = submission;
        _logger = logger;
    }

    // GET /Forms
    public IActionResult Index() => View(FormCatalog.All);

    // GET /Forms/Open/{slug}
    [HttpGet]
    public IActionResult Open(string slug)
    {
        var def = FormCatalog.Find(slug);
        if (def is null) return NotFound();

        var vm = new FormSubmissionViewModel
        {
            Slug = def.Slug,
            Definition = def
        };

        foreach (var f in def.Fields)
        {
            if (f.Kind == FormFieldKind.Checkbox)
                vm.Checkboxes[f.Name] = false;
            else
                vm.Values[f.Name] = f.Default;
        }

        return View("Form", vm);
    }

    // POST /Forms/Submit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(string slug, CancellationToken ct)
    {
        var def = FormCatalog.Find(slug);
        if (def is null) return NotFound();

        var vm = new FormSubmissionViewModel
        {
            Slug = def.Slug,
            Definition = def
        };

        // Read form values
        foreach (var f in def.Fields)
        {
            if (f.Kind == FormFieldKind.Checkbox)
                vm.Checkboxes[f.Name] = Request.Form[$"Values[{f.Name}]"] == "on";
            else
                vm.Values[f.Name] = Request.Form[$"Values[{f.Name}]"].ToString();
        }

        // Validate
        foreach (var f in def.Fields)
        {
            var val = f.Kind == FormFieldKind.Checkbox
                ? (vm.Checkboxes[f.Name] ? "Yes" : "")
                : vm.Values[f.Name];

            if (f.Required && string.IsNullOrWhiteSpace(val))
            {
                AddError(vm, f.Name, $"{f.Label} is required.");
                continue;
            }

            if (f.Kind == FormFieldKind.Email
                && !string.IsNullOrWhiteSpace(val)
                && !val.Contains('@'))
            {
                AddError(vm, f.Name, "Please enter a valid email address.");
            }

            if (f.MaxLength.HasValue && val is { Length: > 0 } && val.Length > f.MaxLength)
            {
                AddError(vm, f.Name, $"Please keep this under {f.MaxLength} characters.");
            }
        }

        if (vm.Errors.Count > 0)
            return View("Form", vm);

        // Resolve parent / student from the logged-in user
        int? parentId = null;
        int? studentId = null;

        var userId = User.GetUserId();
        if (userId.HasValue)
        {
            var parent = await _db.Parents
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.UserID == userId.Value, ct);

            if (parent is not null)
            {
                parentId = parent.ParentID;

                var student = await _db.Students
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Parents.Any(p => p.ParentID == parent.ParentID), ct);

                studentId = student?.StudentID;
            }
        }

        try
        {
            var id = await _submission.SubmitAsync(
                def, vm.Values, vm.Checkboxes, studentId, parentId, ct);

            TempData["StatusMessage"] = $"{def.Title} submitted successfully. Reference #{id}.";
            TempData["StatusType"] = "Success";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Form submission failed for {Slug}", slug);
            AddError(vm, "", "We couldn't save your submission. Please try again.");
            return View("Form", vm);
        }
    }

    private static void AddError(FormSubmissionViewModel vm, string field, string message)
    {
        if (!vm.Errors.TryGetValue(field, out var list))
        {
            list = new List<string>();
            vm.Errors[field] = list;
        }
        list.Add(message);
    }
}
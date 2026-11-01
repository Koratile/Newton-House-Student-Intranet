#nullable disable
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Academic;
using NewtonHouse.Core.Dtos.Consent;
using NewtonHouse.Core.Dtos.Media;
using NewtonHouse.Core.Dtos.Operations;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Controllers;

[Authorize]
public class OperationsController(ApiClient _api, ILogger<OperationsController> logger) : Controller
{
    private readonly ApiClient _api = _api;
    private readonly ILogger<OperationsController> _logger = logger;

    // ==================================NOTICES==================================
    public async Task<IActionResult> Notices()
    {
        try
        {
            var notices = await _api.GetAsync<List<NoticeDto>>("api/operations/notices") ?? [];
            return View(notices);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Could not load notices");
            TempData["Error"] = "Could not load notices.";
            return View(new List<NoticeDto>());
        }
    }

    public async Task<IActionResult> NoticeDetails(int id)
    {
        try
        {
            var notice = await _api.GetAsync<NoticeDto>($"api/operations/notices/{id}");
            return notice is null ? NotFound() : View(notice);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Notice {Id} not found", id);
            return NotFound();
        }
    }

    [Authorize(Roles = "Admin,Teacher")]
    public IActionResult CreateNotice() => View(new CreateNoticeDto());

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Teacher")]
    public async Task<IActionResult> CreateNotice(CreateNoticeDto model)
    {
        if (!ModelState.IsValid) return View(model);

        try
        {
            await _api.PostAsync<CreateNoticeDto, object>("api/operations/notices", model);
            TempData["Success"] = "Notice created successfully.";
            return RedirectToAction(nameof(Notices));
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Create notice failed");
            ModelState.AddModelError("", "Could not create notice. Please check the details and try again.");
            return View(model);
        }
    }

    [Authorize(Roles = "Admin,Teacher")]
    public async Task<IActionResult> EditNotice(int id)
    {
        try
        {
            var notice = await _api.GetAsync<NoticeDto>($"api/operations/notices/{id}");
            if (notice is null) return NotFound();

            return View("UpdateNotice", new UpdateNoticeDto
            {
                NoticeID = notice.NoticeID,
                NoticeName = notice.NoticeName,
                NoticeType = notice.NoticeType,
                Description = notice.Description,
                IsPinned = notice.IsPinned
            });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Notice {Id} not found for edit", id);
            return NotFound();
        }
    }

    [HttpPost, ValidateAntiForgeryToken, ActionName("EditNotice"), Authorize(Roles = "Admin,Teacher")]
    public async Task<IActionResult> EditNoticePost(int id, UpdateNoticeDto model)
    {
        if (id != model.NoticeID) return BadRequest();
        if (!ModelState.IsValid) return View("UpdateNotice", model);

        try
        {
            await _api.PutAsync<UpdateNoticeDto>($"api/operations/notices/{id}", model);
            TempData["Success"] = "Notice updated.";
            return RedirectToAction(nameof(Notices));
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Edit notice {Id} failed", id);
            ModelState.AddModelError("", "Could not update notice. Please try again.");
            return View("UpdateNotice", model);
        }
    }

    [Authorize(Roles = "Admin,Teacher")]
    public async Task<IActionResult> DeleteNotice(int id)
    {
        try
        {
            var notice = await _api.GetAsync<NoticeDto>($"api/operations/notices/{id}");
            return notice is null ? NotFound() : View(notice);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Notice {Id} not found for delete", id);
            return NotFound();
        }
    }

    [HttpPost, ValidateAntiForgeryToken, ActionName("DeleteNotice"), Authorize(Roles = "Admin,Teacher")]
    public async Task<IActionResult> DeleteNoticeConfirmed(int id)
    {
        try
        {
            await _api.DeleteAsync($"api/operations/notices/{id}");
            TempData["Success"] = "Notice deleted.";
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Delete notice {Id} failed", id);
            TempData["Error"] = "Could not delete notice.";
        }
        return RedirectToAction(nameof(Notices));
    }

    // ==========================================
    // CONSENTS (FORMS)
    // ==========================================
    [HttpGet]
    public IActionResult Consents() => View(ConsentForms.All);

    [HttpGet]
    [Authorize(Roles = "Parent")]
    public async Task<IActionResult> SignForm(string slug)
    {
        var form = ConsentForms.Find(slug);
        if (form == null) return NotFound();

        int? studentId;
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            studentId = await _api.GetAsync<int?>($"api/people/students/by-parent-user/{userId}");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Could not resolve student for parent signing form {Slug}", slug);
            studentId = null;
        }

        if (studentId is null or 0)
        {
            TempData["Error"] = "No learner is linked to your account.";
            return RedirectToAction(nameof(Consents));
        }

        ViewBag.StudentId = studentId.Value;
        return View(form);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Parent")]
    public async Task<IActionResult> SubmitConsent(string slug, int studentId, Dictionary<string, string> fields, string parentSignature)
    {
        var form = ConsentForms.Find(slug);
        if (form == null) return NotFound();

        if (studentId == 0)
        {
            TempData["Error"] = "Invalid student.";
            return RedirectToAction(nameof(Consents));
        }

        var jsonFields = System.Text.Json.JsonSerializer.Serialize(fields);

        try
        {
            var consentTypeId = await _api.GetAsync<int>($"api/consent/type-by-code/{form.ConsentCode}");
            if (consentTypeId == 0)
            {
                TempData["Error"] = "This form is not available for signing yet.";
                return RedirectToAction(nameof(Consents));
            }

            var payload = new
            {
                studentID = studentId,
                consentTypeID = consentTypeId,
                notes = $"Signed by: {parentSignature} | Data: {jsonFields}"
            };

            await _api.PostAsync<object, object>("api/consent/sign", payload);
            TempData["Success"] = $"{form.Title} signed successfully!";
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Submit consent {Slug} failed", slug);
            TempData["Error"] = "Could not save the consent. Please try again.";
        }

        return RedirectToAction(nameof(Consents));
    }

    // ==========================================
    // MAPS
    // ==========================================
    public async Task<IActionResult> Maps()
    {
        try
        {
            var locations = await _api.GetAsync<List<LocationDto>>("api/operations/locations") ?? [];
            return View(locations);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Could not load maps");
            TempData["Error"] = "Could not load maps.";
            return View(new List<LocationDto>());
        }
    }

    // ==========================================
    // GALLERY
    // ==========================================
    public async Task<IActionResult> Gallery(string section)
    {
        ViewBag.Section = section;
        try
        {
            var media = await _api.GetAsync<List<MediaDto>>("api/operations") ?? [];
            return View(media);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Could not load gallery");
            TempData["Error"] = "The gallery is currently unavailable.";
            return View(new List<MediaDto>());
        }
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Teacher,HeadOfDepartment")]
    public async Task<IActionResult> UploadMedia(IFormFile file, string mediaType, string description, DateOnly? eventDate)
    {
        if (file == null || file.Length == 0)
        {
            TempData["Error"] = "Please select a file to upload.";
            return RedirectToAction(nameof(Gallery));
        }

        // 1. Save the file locally in the "upload" folder
        var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "upload", "gallery");
        if (!Directory.Exists(uploadFolder))
        {
            Directory.CreateDirectory(uploadFolder);
        }

        // Keep the original extension, but generate a unique name
        var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
        var filePath = Path.Combine(uploadFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // 2. Create the DTO with the relative URL (matching the "upload" folder name)
        var dto = new CreateMediaDto
        {
            FileURL = $"/upload/gallery/{uniqueFileName}",
            MediaType = mediaType,
            Description = description,
            EventDate = eventDate
        };

        // 3. Resolve the staff ID
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (int.TryParse(userIdStr, out var userId))
        {
            try
            {
                var staffId = await _api.GetAsync<int?>($"api/people/staff/by-user/{userId}");
                dto.UploadedByStaffID = staffId;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogWarning(ex, "Could not resolve staff for user {UserId}", userId);
                dto.UploadedByStaffID = null;
            }
        }

        // 4. Send the DTO to the API
        try
        {
            await _api.PostAsync<CreateMediaDto, MediaDto>("api/operations", dto);
            TempData["Success"] = "Media added to the gallery.";
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Upload media failed");
            TempData["Error"] = "The media could not be saved. Please check the URL and try again.";
        }
        return RedirectToAction(nameof(Gallery));
    }

    // ==========================================
    // DELETE MEDIA
    // ==========================================
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Teacher,HeadOfDepartment")]
    public async Task<IActionResult> DeleteMedia(int id, string fileUrl)
    {
        try
        {
            // 1. Delete from API Database
            await _api.DeleteAsync($"api/operations/{id}");

            // 2. Delete the physical file from wwwroot/upload/gallery
            if (!string.IsNullOrWhiteSpace(fileUrl) && fileUrl.StartsWith("/upload/gallery/"))
            {
                var fileName = Path.GetFileName(fileUrl);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "upload", "gallery", fileName);

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            TempData["Success"] = "Media deleted successfully.";
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Delete media {Id} failed", id);
            TempData["Error"] = "Could not delete the media. Please try again.";
        }

        return RedirectToAction(nameof(Gallery));
    }
    public async Task<IActionResult> MediaDetails(int id)
    {
        try
        {
            var media = await _api.GetAsync<MediaDto>($"api/operations/{id}");
            return media is null ? NotFound() : View(media);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Media {Id} not found", id);
            return NotFound();
        }
    }

    // =====================================CALENDAR=======================================
    public async Task<IActionResult> Calendar(int? year, int? month)
    {
        var currentYear = year ?? DateTime.Today.Year;
        var currentMonth = month ?? DateTime.Today.Month;

        if (currentMonth < 1) { currentMonth = 12; currentYear--; }
        if (currentMonth > 12) { currentMonth = 1; currentYear++; }

        ViewBag.Year = currentYear;
        ViewBag.Month = currentMonth;

        // 1. Fetch Notices
        var notices = new List<NoticeDto>();
        try
        {
            notices = await _api.GetAsync<List<NoticeDto>>("api/operations/notices") ?? [];
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Calendar: notices could not be loaded");
        }

        // 2. Fetch Custom Calendar Events
        var dbEvents = new List<CalendarEvent>();
        try
        {
            dbEvents = await _api.GetAsync<List<CalendarEvent>>("api/events") ?? [];
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Calendar: custom events could not be loaded");
        }

        // 3. Fetch Assessments
        var assessments = new List<AssessmentItemDto>();
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if ((role == "Parent" || role == "Student") && int.TryParse(userIdStr, out var userId))
        {
            try
            {
                int? studentId = role == "Student"
                    ? await _api.GetAsync<int?>($"api/people/students/by-user/{userId}")
                    : await _api.GetAsync<int?>($"api/people/students/by-parent-user/{userId}");

                if (studentId.HasValue)
                {
                    var overview = await _api.GetAsync<AcademicOverviewDto>($"api/academic/overview?studentId={studentId.Value}");
                    assessments = overview?.UpcomingAssessments ?? [];
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogWarning(ex, "Calendar: student assessments could not be loaded");
            }
        }
        else if (role == "Admin" || role == "Teacher" || role == "HeadOfDepartment")
        {
            try
            {
                var allAssessments = await _api.GetAsync<List<AssessmentDto>>("api/academic/assessments");
                assessments = allAssessments?.Select(a => new AssessmentItemDto
                {
                    AssessmentID = a.AssessmentID,
                    AssessmentName = a.AssessmentName,
                    Subject = a.SubjectName,
                    DueDate = a.DueDate ?? a.AssessmentDate,
                    TotalMarks = a.TotalMarks,
                    Type = a.AssessmentTypeCode
                }).ToList() ?? [];
            }
            catch (HttpRequestException ex)
            {
                _logger.LogWarning(ex, "Calendar: global assessments could not be loaded");
            }
        }

        // 4. Build the final view model list
        var events = new List<CalendarEvent>();

        foreach (var n in notices)
        {
            events.Add(new CalendarEvent
            {
                EventDate = n.DatePosted.Date,
                Title = n.NoticeName,
                EventType = "Notice",
                Subtitle = n.NoticeType,
                Color = n.NoticeType?.ToLower() == "urgent" ? "#dc3545" : "#0d6efd"
            });
        }

        foreach (var e in dbEvents)
        {
            events.Add(new CalendarEvent
            {
                EventDate = e.EventDate.Date,
                Title = e.Title,
                EventType = e.EventType,
                Subtitle = string.IsNullOrWhiteSpace(e.Location) ? e.Subtitle : $"{e.Subtitle} ({e.Location})",
                Color = string.IsNullOrWhiteSpace(e.Color) ? "#198754" : e.Color
            });
        }

        foreach (var a in assessments)
        {
            if (a.DueDate is null) continue;
            events.Add(new CalendarEvent
            {
                EventDate = a.DueDate.Value.ToDateTime(TimeOnly.MinValue),
                Title = a.AssessmentName,
                EventType = "Assessment",
                Subtitle = a.Subject,
                Color = "#fd7e14"
            });
        }

        ViewBag.Events = events;
        return View();
    }

    // =====================================CREATE EVENT=======================================

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult CreateEvent()
    {
        return View(new CalendarEvent { EventDate = DateTime.Today });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateEvent(CalendarEvent model)
    {
        if (!ModelState.IsValid) return View(model);

        try
        {
            await _api.PostAsync<CalendarEvent, object>("api/events", model);
            TempData["Success"] = "Event added to the calendar.";
            return RedirectToAction(nameof(Calendar));
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Create event failed");
            ModelState.AddModelError("", "Could not save the event. Please check the details and try again.");
            return View(model);
        }
    }
}
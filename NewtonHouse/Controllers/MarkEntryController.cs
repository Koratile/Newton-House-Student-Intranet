#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using System.Text.Json;

namespace NewtonHouse.Controllers;

[Authorize(Roles = "Teacher,Admin,HeadOfDepartment")]
public class MarkEntryController(ApiClient _api) : Controller
{
    public async Task<IActionResult> Index(int assessmentId)
    {
        var data = await _api.GetAsync<JsonElement>($"api/assessments/{assessmentId}/mark-entry");
        ViewBag.AssessmentID = assessmentId;
        ViewBag.Data = data;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Save(int assessmentId, [FromForm] string marksJson)
    {
        try
        {
            var marks = JsonSerializer.Deserialize<List<MarkEntryItem>>(marksJson);

            var payload = new { marks = marks };
            await _api.PostAsync<object, object>($"api/assessments/{assessmentId}/marks", payload);

            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = ex.Message });
        }
    }

    public class MarkEntryItem
    {
        public int StudentID { get; set; }
        public decimal? Mark { get; set; }
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Staff;
using NewtonHouse.ViewModels;

namespace NewtonHouse.Controllers;

[Authorize]
public class ContactsController : Controller
{
    private readonly ApiClient _api;

    public ContactsController(ApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        var contacts = await _api.GetAsync<List<TeacherContactDto>>("/api/contacts")
                       ?? new List<TeacherContactDto>();

        var viewModel = contacts.Select(c => new TeacherContactViewModel
        {
            StaffID = c.StaffID,
            FullName = c.Fullname,
            JobRole = c.JobRole,
            Email = c.Email,
            ContactNumber = c.ContactNumber,
            ClassTeacherOf = c.ClassTeacherOf,
            SubjectsTaught = c.SubjectsTaught
        }).ToList();

        return View(viewModel);
    }
}
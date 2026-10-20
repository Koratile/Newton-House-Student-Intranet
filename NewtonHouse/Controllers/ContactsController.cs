#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Staff;
using NewtonHouse.ViewModels;

namespace NewtonHouse.Controllers;

[Authorize]
public class ContactsController(ApiClient _api) : Controller
{
    public async Task<IActionResult> Index()
    {
        var contacts = await _api.GetAsync<List<TeacherContactDto>>("api/contacts");

        var viewModels = (contacts ?? [])
            .Select(d => new TeacherContactViewModel
            {
                StaffID = d.StaffID,
                Fullname = d.Fullname,
                JobRole = d.JobRole,
                Email = d.Email,
                ContactNumber = d.ContactNumber,
                ClassTeacherOf = d.ClassTeacherOf ?? [],
                SubjectsTaught = d.SubjectsTaught ?? []
            })
            .ToList();

        return View(viewModels);
    }

    public async Task<IActionResult> Details(int id)
    {
        var contacts = await _api.GetAsync<List<TeacherContactDto>>("api/contacts");
        var contact = contacts?.FirstOrDefault(c => c.StaffID == id);

        if (contact is null) return NotFound();

        var viewModel = new TeacherContactViewModel
        {
            StaffID = contact.StaffID,
            Fullname = contact.Fullname,
            JobRole = contact.JobRole,
            Email = contact.Email,
            ContactNumber = contact.ContactNumber,
            ClassTeacherOf = contact.ClassTeacherOf ?? [],
            SubjectsTaught = contact.SubjectsTaught ?? []
        };

        return View(viewModel);
    }
}
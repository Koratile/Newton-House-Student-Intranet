#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Staff;
using NewtonHouse.Core.Dtos.Student;
using NewtonHouse.ViewModels;

namespace NewtonHouse.Controllers;

[Authorize]
public class PeopleController(ApiClient _api) : Controller
{
    public async Task<IActionResult> Contacts()
    {
        var contacts = await _api.GetAsync<List<TeacherContactDto>>("api/people/contacts");
        var vms = (contacts ?? []).Select(d => new TeacherContactViewModel
        {
            StaffID = d.StaffID,
            Fullname = d.Fullname,
            JobRole = d.JobRole,
            Email = d.Email,
            ContactNumber = d.ContactNumber,
            ClassTeacherOf = d.ClassTeacherOf ?? [],
            SubjectsTaught = d.SubjectsTaught ?? []
        }).ToList();
        return View(vms);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Students()
    {
        var students = await _api.GetAsync<List<StudentDto>>("api/people/students");
        return View(students ?? new List<StudentDto>());
    }
}
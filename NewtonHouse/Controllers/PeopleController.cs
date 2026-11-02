#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.People;
using NewtonHouse.ViewModels;

namespace NewtonHouse.Controllers;

[Authorize]
public class PeopleController(ApiClient _api) : Controller
{
    public async Task<IActionResult> Contacts()
    {
        try
        {
            var contacts = await _api.GetAsync<List<TeacherContactDto>>("api/people/contacts");
            var vms = (contacts ?? []).Select(d => new TeacherContactViewModel
            {
                StaffID = d.StaffID,
                Fullname = d.Fullname,
                UserRole = d.UserRole,
                Email = d.Email,
                ContactNumber = d.ContactNumber,
                ClassTeacherOf = d.ClassTeacherOf ?? [],
                SubjectsTaught = d.SubjectsTaught ?? []
            }).ToList();
            return View(vms);
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Could not load contacts.";
            return View(new List<TeacherContactViewModel>());
        }
    }

    [Authorize(Roles = "Admin,Teacher,HeadOfDepartment")]
    public async Task<IActionResult> Students()
    {
        try
        {
            var students = await _api.GetAsync<List<StudentDto>>("api/people/students");
            return View(students ?? []);
        }
        catch (HttpRequestException)
        {
            TempData["Error"] = "Could not load students.";
            return View(new List<StudentDto>());
        }
    }
}
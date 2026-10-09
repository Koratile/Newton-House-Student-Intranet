using System.Collections.Generic;
using NewtonHouse.Core.Dtos.Form;

namespace NewtonHouse.ViewModels;

public class FormSubmissionViewModel
{
    public required string Slug { get; set; }
    public required FormCatalogEntry Definition { get; set; }
    public Dictionary<string, string?> Values { get; set; } = new();
    public Dictionary<string, bool> Checkboxes { get; set; } = new();
    public Dictionary<string, List<string>> Errors { get; set; } = new();
}
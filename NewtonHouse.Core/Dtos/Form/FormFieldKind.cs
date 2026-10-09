using NewtonHouse.Core.Data;
using System.Collections.Generic;

namespace NewtonHouse.Core.Dtos.Form;

public sealed class FormField
{
    public required string Name { get; init; }
    public required string Label { get; init; }
    public required FormFieldKind Kind { get; init; }
    public bool Required { get; init; }
    public int? MaxLength { get; init; }
    public string? Placeholder { get; init; }
    public string? HelpText { get; init; }
    public IReadOnlyList<string>? Options { get; init; }
    public string? Default { get; init; }
}


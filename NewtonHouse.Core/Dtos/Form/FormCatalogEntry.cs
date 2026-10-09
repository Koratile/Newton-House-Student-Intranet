using System.Collections.Generic;

namespace NewtonHouse.Core.Dtos.Form;

public sealed class FormCatalogEntry
{
    public required string Slug { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required string Icon { get; init; }
    public required string Category { get; init; }
    public required NewtonHouse.Core.Data.Forms FormType { get; init; }
    public required IReadOnlyList<FormField> Fields { get; init; }
}
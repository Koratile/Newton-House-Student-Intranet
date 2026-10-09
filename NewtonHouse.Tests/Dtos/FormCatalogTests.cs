using FluentAssertions;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Form;

namespace NewtonHouse.Tests.Dtos;

public class FormCatalogTests
{
    [Fact]
    public void Catalog_IsNotEmpty()
    {
        FormCatalog.All.Should().NotBeEmpty();
    }

    [Fact]
    public void EveryEntry_HasUniqueSlug()
    {
        var slugs = FormCatalog.All.Select(f => f.Slug).ToList();
        slugs.Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void EveryEntry_HasRequiredMetadata()
    {
        foreach (var entry in FormCatalog.All)
        {
            entry.Slug.Should().NotBeNullOrWhiteSpace($"slug missing on {entry.Title}");
            entry.Title.Should().NotBeNullOrWhiteSpace($"title missing on {entry.Slug}");
            entry.Description.Should().NotBeNullOrWhiteSpace($"description missing on {entry.Slug}");
            entry.Icon.Should().NotBeNullOrWhiteSpace($"icon missing on {entry.Slug}");
            entry.Category.Should().NotBeNullOrWhiteSpace($"category missing on {entry.Slug}");
        }
    }

    [Fact]
    public void EveryEntry_HasAtLeastOneField()
    {
        foreach (var entry in FormCatalog.All)
        {
            entry.Fields.Should().NotBeEmpty($"{entry.Title} has no fields");
        }
    }

    [Fact]
    public void EveryField_HasNameAndLabel()
    {
        foreach (var entry in FormCatalog.All)
        {
            foreach (var field in entry.Fields)
            {
                field.Name.Should().NotBeNullOrWhiteSpace($"field missing name in {entry.Slug}");
                field.Label.Should().NotBeNullOrWhiteSpace($"field missing label in {entry.Slug}");
            }
        }
    }

    [Fact]
    public void SelectAndRadioFields_HaveOptions()
    {
        foreach (var entry in FormCatalog.All)
        {
            foreach (var field in entry.Fields)
            {
                if (field.Kind is FormFieldKind.Select or FormFieldKind.Radio)
                {
                    field.Options.Should().NotBeNullOrEmpty(
                        $"{entry.Slug}.{field.Name} is {field.Kind} but has no options");
                }
            }
        }
    }

    [Theory]
    [InlineData("medical-consent")]
    [InlineData("media-consent")]
    [InlineData("popia-consent")]
    [InlineData("aftercare-indemnity")]
    [InlineData("excursion-consent")]
    [InlineData("transport-consent")]
    [InlineData("school-policy-acknowledgement")]
    public void Find_ReturnsExpectedEntry(string slug)
    {
        var found = FormCatalog.Find(slug);

        found.Should().NotBeNull();
        found!.Slug.Should().Be(slug);
    }

    [Fact]
    public void Find_IsCaseInsensitive()
    {
        var found = FormCatalog.Find("MEDICAL-CONSENT");

        found.Should().NotBeNull();
        found!.Slug.Should().Be("medical-consent");
    }

    [Fact]
    public void Find_ReturnsNullForUnknownSlug()
    {
        FormCatalog.Find("does-not-exist").Should().BeNull();
    }
}
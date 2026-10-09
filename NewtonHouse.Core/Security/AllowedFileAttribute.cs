using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace NewtonHouse.Core.Security;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class AllowedFileAttribute : ValidationAttribute
{
    public AllowedFileAttribute(params string[] extensions)
    {
        Extensions = extensions;
    }

    public string[] Extensions { get; }

    public long MaxBytes { get; set; } = FileUploadValidator.DefaultMaxBytes;

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        if (value is not IFormFile file)
        {
            return new ValidationResult("The uploaded file could not be read.");
        }

        var errors = FileUploadValidator.Validate(file, Extensions, MaxBytes);
        if (errors.Count == 0)
        {
            return ValidationResult.Success;
        }

        var members = validationContext.MemberName is null ? null : new[] { validationContext.MemberName };
        return new ValidationResult(ErrorMessage ?? string.Join(" ", errors), members);
    }
}

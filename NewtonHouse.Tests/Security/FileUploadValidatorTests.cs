using System.Text;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using NewtonHouse.Core.Security;

namespace NewtonHouse.Tests.Security;

public class FileUploadValidatorTests
{
    private static IFormFile Fake(string name, string contentType, byte[] bytes)
    {
        var ms = new MemoryStream(bytes);
        return new FormFile(ms, 0, ms.Length, "file", name)
        {
            Headers = new HeaderDictionary(),
            ContentType = contentType
        };
    }

    private static readonly byte[] PdfHeader = Encoding.ASCII.GetBytes("%PDF-1.4 header...");
    private static readonly byte[] PngHeader =
        { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0 };
    private static readonly byte[] NotAPdf = Encoding.ASCII.GetBytes("hello world");

    [Fact]
    public void Validate_ReturnsError_WhenFileNull()
    {
        var errors = FileUploadValidator.Validate(null, FileUploadValidator.DocumentExtensions);
        errors.Should().ContainSingle();
    }

    [Fact]
    public void Validate_ReturnsError_WhenFileEmpty()
    {
        var file = Fake("empty.pdf", "application/pdf", Array.Empty<byte>());
        var errors = FileUploadValidator.Validate(file, FileUploadValidator.DocumentExtensions);
        errors.Should().NotBeEmpty();
    }

    [Fact]
    public void Validate_ReturnsError_WhenTooLarge()
    {
        var bytes = new byte[FileUploadValidator.DefaultMaxBytes + 1];
        PdfHeader.CopyTo(bytes, 0);
        var file = Fake("big.pdf", "application/pdf", bytes);

        var errors = FileUploadValidator.Validate(file, FileUploadValidator.DocumentExtensions);
        errors.Should().Contain(e => e.Contains("too large"));
    }

    [Fact]
    public void Validate_ReturnsError_WhenExtensionNotAllowed()
    {
        var file = Fake("script.exe", "application/octet-stream", NotAPdf);
        var errors = FileUploadValidator.Validate(file, FileUploadValidator.DocumentExtensions);
        errors.Should().NotBeEmpty();
    }

    [Fact]
    public void Validate_ReturnsError_WhenContentTypeMismatch()
    {
        var file = Fake("doc.pdf", "text/plain", PdfHeader);
        var errors = FileUploadValidator.Validate(file, FileUploadValidator.DocumentExtensions);
        errors.Should().Contain(e => e.Contains("does not match"));
    }

    [Fact]
    public void Validate_ReturnsError_WhenSignatureMismatch()
    {
        var file = Fake("fake.pdf", "application/pdf", NotAPdf);
        var errors = FileUploadValidator.Validate(file, FileUploadValidator.DocumentExtensions);
        errors.Should().Contain(e => e.Contains("corrupted") || e.Contains("does not match"));
    }

    [Fact]
    public void Validate_AcceptsRealPdf()
    {
        var file = Fake("real.pdf", "application/pdf", PdfHeader);
        var errors = FileUploadValidator.Validate(file, FileUploadValidator.DocumentExtensions);
        errors.Should().BeEmpty();
    }

    [Fact]
    public void Validate_AcceptsRealPng()
    {
        var file = Fake("pic.png", "image/png", PngHeader);
        var errors = FileUploadValidator.Validate(file, FileUploadValidator.ImageExtensions);
        errors.Should().BeEmpty();
    }

    [Fact]
    public void CreateSafeFileName_PreservesExtension()
    {
        var safe = FileUploadValidator.CreateSafeFileName("my report.pdf");

        safe.Should().EndWith(".pdf");
        safe.Should().NotContain(" ");
        safe.Should().NotContain("report");
    }
}
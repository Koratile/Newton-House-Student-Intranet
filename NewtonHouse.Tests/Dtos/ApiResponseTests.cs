using FluentAssertions;
using NewtonHouse.Core.Dtos.Common;

namespace NewtonHouse.Tests.Dtos;

public class ApiResponseTests
{
    [Fact]
    public void Ok_SetsSuccessTrueAndData()
    {
        var response = ApiResponse<int>.Ok(42, "done");

        response.Success.Should().BeTrue();
        response.Data.Should().Be(42);
        response.Message.Should().Be("done");
        response.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Ok_WithNoMessage_LeavesMessageNull()
    {
        var response = ApiResponse<string>.Ok("x");

        response.Success.Should().BeTrue();
        response.Message.Should().BeNull();
    }

    [Fact]
    public void Fail_SetsSuccessFalseAndMessage()
    {
        var response = ApiResponse<object>.Fail("boom");

        response.Success.Should().BeFalse();
        response.Message.Should().Be("boom");
        response.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Fail_WithErrors_CarriesThemThrough()
    {
        var response = ApiResponse<object>.Fail("invalid", new List<string> { "field A" });

        response.Success.Should().BeFalse();
        response.Errors.Should().ContainSingle().Which.Should().Be("field A");
    }

    [Fact]
    public void NotFound_SetsSuccessFalseAndDefaultMessage()
    {
        var response = ApiResponse<int>.NotFound();

        response.Success.Should().BeFalse();
        response.Message.Should().Be("Resource not found.");
    }

    [Fact]
    public void NotFound_WithCustomMessage_UsesIt()
    {
        var response = ApiResponse<int>.NotFound("no such thing");

        response.Message.Should().Be("no such thing");
    }
}
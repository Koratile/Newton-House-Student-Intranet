using FluentAssertions;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using NewtonHouse.ViewModels;

namespace NewtonHouse.Tests.ViewModels;

public class StatusMessageExtensionsTests
{
    /// <summary>
    /// Minimal in-memory ITempDataDictionary — avoids relying on
    /// SessionStateTempDataProvider's constructor signature.
    /// </summary>
    private sealed class FakeTempData : Dictionary<string, object?>, ITempDataDictionary
    {
        public void Load() { }
        public void Save() { }
        public void Keep() { }
        public void Keep(string key) { }
        public object? Peek(string key) => TryGetValue(key, out var v) ? v : null;
    }

    private static ITempDataDictionary NewTempData() => new FakeTempData();

    [Fact]
    public void SetStatus_StoresMessageAndType()
    {
        var temp = NewTempData();

        temp.SetStatus("Saved.", StatusMessageType.Success);

        temp[StatusMessageExtensions.MessageKey].Should().Be("Saved.");
        temp[StatusMessageExtensions.TypeKey].Should().Be("Success");
    }

    [Fact]
    public void SetStatus_DefaultsToSuccess()
    {
        var temp = NewTempData();

        temp.SetStatus("Hi");

        temp[StatusMessageExtensions.TypeKey].Should().Be("Success");
    }

    [Theory]
    [InlineData(StatusMessageType.Info)]
    [InlineData(StatusMessageType.Warning)]
    [InlineData(StatusMessageType.Danger)]
    public void SetStatus_StoresAllTypes(StatusMessageType type)
    {
        var temp = NewTempData();

        temp.SetStatus("X", type);

        temp[StatusMessageExtensions.TypeKey].Should().Be(type.ToString());
    }
}
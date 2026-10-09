using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Time.Testing;
using NewtonHouse.Core.Security;

namespace NewtonHouse.Tests.Security;

public class LoginAttemptTrackerTests
{
    private static (LoginAttemptTracker tracker, FakeTimeProvider clock) Build()
    {
        var cache = new MemoryCache(new MemoryCacheOptions());
        var clock = new FakeTimeProvider(DateTimeOffset.UtcNow);
        return (new LoginAttemptTracker(cache, clock), clock);
    }

    [Fact]
    public void GetLockoutRemaining_ReturnsNull_ForUnknownUser()
    {
        var (tracker, _) = Build();
        tracker.GetLockoutRemaining("ghost").Should().BeNull();
    }

    [Fact]
    public void RecordFailure_ReturnsDecreasingAttemptsLeft()
    {
        var (tracker, _) = Build();

        tracker.RecordFailure("alice").Should().Be(4);
        tracker.RecordFailure("alice").Should().Be(3);
        tracker.RecordFailure("alice").Should().Be(2);
        tracker.RecordFailure("alice").Should().Be(1);
    }

    [Fact]
    public void RecordFailure_TriggersLockout_AfterMaxAttempts()
    {
        var (tracker, _) = Build();

        for (int i = 0; i < 5; i++) tracker.RecordFailure("bob");

        tracker.GetLockoutRemaining("bob").Should().NotBeNull();
        tracker.GetLockoutRemaining("bob")!.Value.TotalMinutes.Should().BeApproximately(15, 0.1);
    }

    [Fact]
    public void Reset_ClearsFailures()
    {
        var (tracker, _) = Build();

        tracker.RecordFailure("carol");
        tracker.RecordFailure("carol");
        tracker.Reset("carol");

        tracker.GetLockoutRemaining("carol").Should().BeNull();
        tracker.RecordFailure("carol").Should().Be(4);
    }

    [Fact]
    public void Lockout_Expires_AfterDuration()
    {
        var (tracker, clock) = Build();

        for (int i = 0; i < 5; i++) tracker.RecordFailure("dan");

        clock.Advance(TimeSpan.FromMinutes(16));

        tracker.GetLockoutRemaining("dan").Should().BeNull();
    }
}
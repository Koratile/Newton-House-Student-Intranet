using Microsoft.Extensions.Caching.Memory;

namespace NewtonHouse.Core.Security;

public class LoginAttemptTracker
{
    public const int MaxFailedAttempts = 5;
    public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

    private readonly IMemoryCache _cache;
    private readonly TimeProvider _clock;

    public LoginAttemptTracker(IMemoryCache cache, TimeProvider clock)
    {
        _cache = cache;
        _clock = clock;
    }

    public TimeSpan? GetLockoutRemaining(string username)
    {
        if (!_cache.TryGetValue(Key(username), out AttemptState? state) || state is null)
        {
            return null;
        }

        lock (state)
        {
            if (state.LockedUntil is null)
            {
                return null;
            }

            var remaining = state.LockedUntil.Value - _clock.GetUtcNow();
            return remaining > TimeSpan.Zero ? remaining : null;
        }
    }

    public int RecordFailure(string username)
    {
        var state = _cache.GetOrCreate(Key(username), entry =>
        {
            entry.SlidingExpiration = LockoutDuration;
            return new AttemptState();
        })!;

        lock (state)
        {
            if (state.LockedUntil is not null && state.LockedUntil <= _clock.GetUtcNow())
            {
                state.Failures = 0;
                state.LockedUntil = null;
            }

            state.Failures++;

            if (state.Failures >= MaxFailedAttempts)
            {
                state.LockedUntil = _clock.GetUtcNow().Add(LockoutDuration);
            }

            return Math.Max(0, MaxFailedAttempts - state.Failures);
        }
    }

    public void Reset(string username)
    {
        _cache.Remove(Key(username));
    }

    private static string Key(string username)
        => "login-attempts:" + (username ?? string.Empty).Trim().ToUpperInvariant();

    private sealed class AttemptState
    {
        public int Failures { get; set; }
        public DateTimeOffset? LockedUntil { get; set; }
    }
}

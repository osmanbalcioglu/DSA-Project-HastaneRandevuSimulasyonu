using System.Collections.Concurrent;

namespace HastaneRandevuSimulasyonu.Services
{
    // Kaba kuvvet saldırılarına karşı basit kilit: 5 hatalı denemeden sonra 5 dakika kilitlenir.
    public static class LoginGuard
    {
        private const int MaxFailures = 5;
        private static readonly TimeSpan LockDuration = TimeSpan.FromMinutes(5);
        private static readonly ConcurrentDictionary<string, (int Failures, DateTime LockedUntil)> State = new();

        public static bool IsLocked(string key, out int remainingMinutes)
        {
            remainingMinutes = 0;
            if (!State.TryGetValue(key, out var current))
                return false;

            if (current.LockedUntil > DateTime.UtcNow)
            {
                remainingMinutes = (int)Math.Ceiling((current.LockedUntil - DateTime.UtcNow).TotalMinutes);
                return true;
            }
            return false;
        }

        public static void RegisterFailure(string key)
        {
            State.AddOrUpdate(
                key,
                _ => (1, DateTime.MinValue),
                (_, current) =>
                {
                    int failures = current.Failures + 1;
                    if (failures >= MaxFailures)
                        return (0, DateTime.UtcNow.Add(LockDuration));
                    return (failures, current.LockedUntil);
                });
        }

        public static void Reset(string key)
        {
            State.TryRemove(key, out _);
        }
    }
}

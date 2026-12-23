using System;

namespace ChronoCoalition.Core.Telemetry
{
    public interface ITimeProvider
    {
        DateTime UtcNow { get; }
        long UnixSecondsNow { get; }
    }

    public sealed class SystemTimeProvider : ITimeProvider
    {
        public static readonly SystemTimeProvider Instance = new SystemTimeProvider();

        public DateTime UtcNow
        {
            get { return DateTime.UtcNow; }
        }

        public long UnixSecondsNow
        {
            get { return DateTimeOffset.UtcNow.ToUnixTimeSeconds(); }
        }
    }
}

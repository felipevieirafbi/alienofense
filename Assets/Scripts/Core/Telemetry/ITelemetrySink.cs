namespace ChronoCoalition.Core.Telemetry
{
    public interface ITelemetrySink
    {
        bool IsEnabled { get; }
        void Emit(in TelemetryEvent telemetryEvent);
        void Flush();
    }

    public sealed class NullTelemetrySink : ITelemetrySink
    {
        public static readonly NullTelemetrySink Instance = new NullTelemetrySink();

        public bool IsEnabled
        {
            get { return false; }
        }

        public void Emit(in TelemetryEvent telemetryEvent)
        {
        }

        public void Flush()
        {
        }
    }
}

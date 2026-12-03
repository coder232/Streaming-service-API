namespace KochetovStreaming.Services;

public static class DurationFormat
{
    public static string Hms(TimeSpan ts) => $"{(int)ts.TotalHours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";
}

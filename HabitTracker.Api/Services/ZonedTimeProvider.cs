namespace HabitTracker.Api.Services;

// A clock whose "local" zone is chosen by the app, not by the server.
// Azure servers run in UTC, so without this a day would change at 5:30 AM in India.
public sealed class ZonedTimeProvider(TimeZoneInfo zone) : TimeProvider
{
    public override TimeZoneInfo LocalTimeZone => zone;
}

public static class TimeProviderExtensions
{
    public static DateOnly Today(this TimeProvider time) =>
        DateOnly.FromDateTime(time.GetLocalNow().DateTime);
}
using cartint_api.Models.Interfaces.Core.Services;
using NodaTime;
using NodaTime.TimeZones;

namespace cartint_api.Services.Auxillary.Helpers;

public class ClockService(IClock clock) : IClockService
{
    public DateTimeZone TimeZone { get; } = DateTimeZoneProviders.Tzdb.GetZoneOrNull("Asia/Hong_Kong") ??
                                            DateTimeZoneProviders.Tzdb.GetSystemDefault();

    public ClockService()
        : this(SystemClock.Instance)
    {
    }

    public long InTicks
    {
        get => clock.GetCurrentInstant().ToUnixTimeTicks();
        set => throw new NotImplementedException();
    }

    public Instant Now => clock.GetCurrentInstant();

    public LocalDateTime LocalNow => Now.InZone(TimeZone).LocalDateTime;

    public Instant ToInstant(LocalDateTime local)
    {
        return local.InZone(TimeZone, Resolvers.LenientResolver).ToInstant();
    }

    public LocalDateTime ToLocal(Instant instant)
    {
        return instant.InZone(TimeZone).LocalDateTime;
    }

    public Instant? ToInstant(LocalDateTime? local)
    {
        return local?.InZone(TimeZone, Resolvers.LenientResolver).ToInstant();
    }

    public LocalDateTime? ToLocal(Instant? instant)
    {
        return instant?.InZone(TimeZone).LocalDateTime;
    }
}
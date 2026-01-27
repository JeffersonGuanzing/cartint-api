using NodaTime;

namespace cartint_api.Models.Interfaces.Core.Services;

public interface IClockService
{
    DateTimeZone TimeZone { get; }
    Instant Now { get; }
    LocalDateTime LocalNow { get; }
    Instant ToInstant(LocalDateTime local);
    LocalDateTime ToLocal(Instant instant);
    Instant? ToInstant(LocalDateTime? local);
    LocalDateTime? ToLocal(Instant? instant);
    long InTicks { get; set; }
}
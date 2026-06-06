using OrderManagement.Application.Abstractions.Clock;

namespace OrderManagement.Infrastructure.Time;

public sealed class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}

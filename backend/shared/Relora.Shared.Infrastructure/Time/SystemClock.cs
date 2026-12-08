using Relora.Shared.Domain.Time;

namespace Relora.Shared.Infrastructure.Time;
public class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}

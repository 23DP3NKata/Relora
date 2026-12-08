using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Relora.Shared.Domain.Time;

public interface IClock
{
    DateTime UtcNow { get; }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Relora.Shared.Domain.Enums;

public enum AuctionStatus
{
    Draft,
    Scheduled,
    Active,
    Finished,
    Cancelled,
    Unsold
}

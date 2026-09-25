using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBus.Contracts.Events
{
    public record StockAllocationFailed
    {
        public string OrderId { get; init; }
        public string Reason { get; init; } = string.Empty;
        public DateTime FailedAt { get; init; } = DateTime.UtcNow;
    }
}

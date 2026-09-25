using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBus.Contracts.Events
{
    public record PaymentConfirmed
    {
        public Guid PaymentId { get; init; }
        public string OrderId { get; init; } = string.Empty;
        public string TransactionId { get; init; } = string.Empty;
        public DateTime ConfirmedAt { get; init; } = DateTime.UtcNow;
        public decimal Amount { get; init; }
        public string Status { get; init; } = "Success";

    }
}

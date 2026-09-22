using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBus.Contracts.Events
{
    public record OrderPlaced
    {
        public Guid OrderId { get; init; }
        public string CustomerId { get; init; } = string.Empty;
        public decimal TotalPrice { get; init; }
        public List<OrderItemDto> Items { get; init; } = [];
        public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    }
}

using EventBus.Contracts.Events;
using MassTransit;
using MongoDB.Driver;
using Ordering.API.Data;
using Ordering.API.Models;

namespace Ordering.API.Consumers
{
    public class PaymentConfirmedConsumer : IConsumer<PaymentConfirmed>
    {
        private readonly IOrderingContext _context;
        private readonly ILogger<PaymentConfirmedConsumer> _logger;

        public PaymentConfirmedConsumer(IOrderingContext context, ILogger<PaymentConfirmedConsumer> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<PaymentConfirmed> context)
        {
            var message = context.Message;
            _logger.LogInformation("Updating MongoDB Order Status to PAID for Order: {OrderId}", message.OrderId);

            // Update MongoDB document state matching CQRS pattern guidelines
            var filter = Builders<Order>.Filter.And(
                            Builders<Order>.Filter.Eq(o => o.Id, message.OrderId),
                            Builders<Order>.Filter.Eq(o => o.Status, "Pending") // <-- GUARD: Only update if it's still Pending
                        );
            var update = Builders<Order>.Update.Set(o => o.Status, "Paid");

            var result = await _context.Orders.UpdateOneAsync(filter, update);

            if (result.ModifiedCount == 0)
            {
                _logger.LogWarning("Order document {OrderId} not found or status already marked Paid.", message.OrderId);
            }
        }
    }
}

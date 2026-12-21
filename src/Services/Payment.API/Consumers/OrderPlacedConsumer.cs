using EventBus.Contracts.Events;
using MassTransit;

namespace Payment.API.Consumers
{
    public class OrderPlacedConsumer : IConsumer<OrderPlaced>
    {
        private readonly ILogger<OrderPlacedConsumer> _logger;

        public OrderPlacedConsumer(ILogger<OrderPlacedConsumer> logger) => _logger = logger;

        public async Task Consume(ConsumeContext<OrderPlaced> context)
        {
            var message = context.Message;
            _logger.LogInformation("Processing initial transaction payment charge for Order: {OrderId}", message.OrderId);

            // Simulate external bank gateway delay execution window
            await Task.Delay(300);

            // Publish success event out to the broker network
            await context.Publish<PaymentConfirmed>(new
            {
                PaymentId = Guid.NewGuid(),
                OrderId = message.OrderId,
                TransactionId = $"TX_BANK_{Guid.NewGuid().ToString()[..8].ToUpper()}",
                Amount = message.TotalPrice,
                Status = "Success",
                ConfirmedAt = DateTime.UtcNow
            });
        }
    }
}

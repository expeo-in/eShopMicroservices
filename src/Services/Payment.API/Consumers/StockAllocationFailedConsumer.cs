using EventBus.Contracts.Events;
using MassTransit;

namespace Payment.API.Consumers
{
    public class StockAllocationFailedConsumer : IConsumer<StockAllocationFailed>
    {
        private readonly ILogger<StockAllocationFailedConsumer> _logger;

        public StockAllocationFailedConsumer(ILogger<StockAllocationFailedConsumer> logger) => _logger = logger;

        public async Task Consume(ConsumeContext<StockAllocationFailed> context)
        {
            var message = context.Message;

            // Execute Compensating Step
            Console.ForegroundColor = ConsoleColor.Red;
            _logger.LogWarning("🚨 [COMPENSATION TRIGGERED] -> Order {OrderId} failed stock allocation. Reason: {Reason}",
                message.OrderId, message.Reason);
            _logger.LogWarning("💸 Processing electronic mock refund request reversal process back to customer card...");
            Console.ResetColor();

            await Task.Delay(200); // Simulate refund delay

            _logger.LogInformation("💚 Compensation complete. Refund processed successfully for Order: {OrderId}", message.OrderId);
        }
    }

}

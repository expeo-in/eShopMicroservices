using Catalog.API.Data;
using EventBus.Contracts.Events;
using MassTransit;
using System.Text.Json;

namespace Catalog.API.Consumers
{
    public class PaymentConfirmedConsumer : IConsumer<PaymentConfirmed>
    {
        private readonly CatalogDbContext _dbContext;
        private readonly ILogger<PaymentConfirmedConsumer> _logger;

        public PaymentConfirmedConsumer(CatalogDbContext dbContext, ILogger<PaymentConfirmedConsumer> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<PaymentConfirmed> context)
        {
            var message = context.Message;
            _logger.LogInformation("Processing stock allocation for Order: {OrderId}", message.OrderId);

            // Begin DB Transaction for Atomic Outbox Processing
            using var transaction = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                // Simulate stock evaluation: Check if any item requested violates stock requirements
                // In production, loop through your order items via database checks.
                bool isStockAvailable = true;

                // MOCK COMPENSATING TRIGGER CONDITION: If Order total equals exactly 999, trigger out of stock
                if (message.Amount >= 999.00m)
                {
                    isStockAvailable = false;
                }

                if (!isStockAvailable)
                {
                    _logger.LogWarning("Stock allocation failed for Order: {OrderId}. Staging compensation outbox...", message.OrderId);

                    // Write compensating transaction event data directly to Outbox Table
                    var outboxEvent = new StockAllocationFailed
                    {
                        OrderId = message.OrderId,
                        Reason = "Item SKU out of stock in centralized warehouse."
                    };

                    //_dbContext.Set<OutboxMessage>().Add(new OutboxMessage
                    //{
                    //    Type = typeof(StockAllocationFailed).FullName!,
                    //    Content = JsonSerializer.Serialize(outboxEvent)
                    //});

                    //await _dbContext.SaveChangesAsync();
                    await transaction.CommitAsync();

                    // Manually publish failure event immediately for this local example stage
                    await context.Publish<StockAllocationFailed>(outboxEvent);
                    return;
                }

                // SUCCESS TRANSACTION FLOW: Decrement product inventory quantities
                _logger.LogInformation("Stock successfully decremented for Order: {OrderId}", message.OrderId);
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Failed executing stock management transaction for Order: {OrderId}", message.OrderId);
                throw;
            }
        }
    }
}

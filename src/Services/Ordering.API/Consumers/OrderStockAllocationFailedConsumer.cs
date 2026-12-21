using EventBus.Contracts.Events;
using MassTransit;
using MongoDB.Driver;
using Ordering.API.Data;
using Ordering.API.Models;

namespace Ordering.API.Consumers
{
    public class OrderStockAllocationFailedConsumer(IOrderingContext orderingContext, ILogger<OrderStockAllocationFailedConsumer> logger)
    : IConsumer<StockAllocationFailed>
    {
        public async Task Consume(ConsumeContext<StockAllocationFailed> context)
        {
            var message = context.Message;
            logger.LogWarning("Order {OrderId} failed stock allocation. Reason: {Reason}. Cancelling order...", message.OrderId, message.Reason);

            // 1. Define the filter to find the specific order
            var filter = Builders<Order>.Filter.Eq(o => o.Id, message.OrderId);

            // 2. Define the update definition to change the status
            var update = Builders<Order>.Update
                .Set(o => o.Status, "Cancelled");
                //.Set(o => o.Notes, $"Stock allocation failed: {message.Reason}");

            // 3. Update the document in MongoDB
            await orderingContext.Orders.UpdateOneAsync(filter, update);

            logger.LogInformation("Order {OrderId} status successfully updated to 'Cancelled'", message.OrderId);
        }
    }

}

using Catalog.API.Grpc;
using EventBus.Contracts.Events;
using MassTransit;
using MediatR;
using Ordering.API.Data;
using Ordering.API.Models;
using Polly;
using Polly.Registry;
using static Catalog.API.Grpc.CatalogGrpc;

namespace Ordering.API.Features.Orders.Commands
{
    public record CreateOrderCommand(string CustomerId, List<OrderItem> Items) : IRequest<string>;

    public class CreateOrderHandler(IOrderingContext context, 
        CatalogGrpcClient catalogGrpcClient, 
        ResiliencePipelineProvider<string> pipelineProvider,
        IPublishEndpoint publishEndpoint)
        : IRequestHandler<CreateOrderCommand, string>
    {

        public async Task<string> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            // 1. Prepare the gRPC validation request payload
            var validationRequest = new GetProductsValidationRequest();
            foreach (var item in request.Items)
            {
                validationRequest.Products.Add(new ProductIdWithQuantity
                {
                    ProductId = item.ProductId.ToString(),
                    Quantity = item.Quantity
                });
            }

            // 2. Fetch your named resilience pipeline from DI storage
            var pipeline = pipelineProvider.GetPipeline("catalog-grpc-pipeline");

            // 3. Wrap the fast binary gRPC method inside the working ExecuteAsync strategy
            var validationResponse = await pipeline.ExecuteAsync(
                async token => await catalogGrpcClient.GetProductsValidationAsync(validationRequest, cancellationToken: token),
                cancellationToken);


            // Convert the validated products into a dictionary for quick lookup
            var validatedItems = validationResponse.ValidatedProducts.ToDictionary(p => p.ProductId);

            // 3. Re-calculate total pricing using real-time database figures from Catalog
            decimal realTimeTotal = 0;
            foreach (var item in request.Items)
            {
                if (validatedItems.TryGetValue(item.ProductId.ToString(), out var catalogProduct))
                {
                    if (!catalogProduct.IsInStock)
                    {
                        throw new Exception($"Transaction rejected: Product '{item.ProductName}' is currently out of stock!");
                    }

                    // Override incoming pricing with authoritative real-time database rates
                    item.Price = (decimal)catalogProduct.Price;
                    item.ProductName = catalogProduct.Name; // Ensure name accuracy
                    realTimeTotal += item.Price * item.Quantity;
                }
                else
                {
                    throw new Exception($"Transaction rejected: Product '{item.ProductId}' does not exist in the catalog.");
                }
            }

            var order = new Order
            {
                CustomerId = request.CustomerId,
                OrderDate = DateTime.UtcNow,
                Status = "Pending",
                Items = request.Items,
                TotalAmount = realTimeTotal
            };

            await context.Orders.InsertOneAsync(order, cancellationToken: cancellationToken);

            // 6. Publish the OrderPlaced event asynchronously to the message broker
            var orderPlacedEvent = new OrderPlaced {
                OrderId = order.Id,
                CustomerId = order.CustomerId,
                TotalPrice = order.TotalAmount,
                Items = order.Items.Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList(),
                CreatedAt = order.OrderDate
            };

            await publishEndpoint.Publish(orderPlacedEvent, cancellationToken);

            return order.Id;
        }
    }
}
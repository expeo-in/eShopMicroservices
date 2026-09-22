using MediatR;
using Ordering.API.Data;
using Ordering.API.Models;

namespace Ordering.API.Features.Orders.Commands
{
    public record CreateOrderCommand(string CustomerId, List<OrderItem> Items) : IRequest<string>;

    public class CreateOrderHandler(IOrderingContext context) : IRequestHandler<CreateOrderCommand, string>
    {
        public async Task<string> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var order = new Order
            {
                CustomerId = request.CustomerId,
                OrderDate = DateTime.UtcNow,
                Status = "Pending",
                Items = request.Items,
                TotalAmount = request.Items.Sum(item => item.Price * item.Quantity)
            };

            await context.Orders.InsertOneAsync(order, cancellationToken: cancellationToken);
            return order.Id;
        }
    }
}

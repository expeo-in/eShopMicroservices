using MediatR;
using MongoDB.Driver;
using Ordering.API.Data;
using Ordering.API.Models;

namespace Ordering.API.Features.Queries
{
    public record GetOrderByIdQuery(string Id) : IRequest<Order?>;

    public class GetOrderByIdHandler(IOrderingContext context) : IRequestHandler<GetOrderByIdQuery, Order?>
    {
        public async Task<Order?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            return await context.Orders
                .Find(o => o.Id == request.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}

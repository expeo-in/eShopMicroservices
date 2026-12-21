using MediatR;
using MongoDB.Driver;
using Ordering.API.Data;
using Ordering.API.Models;

namespace Ordering.API.Features.Queries
{
    public record GetAllOrdersQuery : IRequest<IEnumerable<Order>>;

    public class GetAllOrdersHandler(IOrderingContext context) : IRequestHandler<GetAllOrdersQuery, IEnumerable<Order>>
    {
        public async Task<IEnumerable<Order>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
        {
            return await context.Orders
                .Find(_ => true)
                .ToListAsync(cancellationToken);
        }
    }
}

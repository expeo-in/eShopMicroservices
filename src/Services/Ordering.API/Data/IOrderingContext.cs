using MongoDB.Driver;
using Ordering.API.Models;

namespace Ordering.API.Data
{
    public interface IOrderingContext
    {
        IMongoCollection<Order> Orders { get; }
    }
}

using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Ordering.API.Configurations;
using Ordering.API.Models;

namespace Ordering.API.Data
{
    public class OrderingContext : IOrderingContext
    {
        public IMongoCollection<Order> Orders { get; }

        public OrderingContext(IOptions<MongoDbSettings> settings)
        {
            // Use MongoUrl to safely parse authenticated credentials and connection properties
            var mongoUrl = new MongoUrl(settings.Value.ConnectionString);
            var client = new MongoClient(mongoUrl);

            var database = client.GetDatabase(settings.Value.DatabaseName);
            Orders = database.GetCollection<Order>(settings.Value.CollectionName);
        }
    }
}

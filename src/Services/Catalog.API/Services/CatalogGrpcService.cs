using Catalog.API.Data;
using Catalog.API.Grpc;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Services
{

    public class CatalogGrpcService : CatalogGrpc.CatalogGrpcBase
    {
        private readonly CatalogDbContext _dbContext;
        private readonly ILogger<CatalogGrpcService> _logger;

        public CatalogGrpcService(CatalogDbContext dbContext, ILogger<CatalogGrpcService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public override async Task<GetProductsValidationResponse> GetProductsValidation(
            GetProductsValidationRequest request,
            ServerCallContext context)
        {
            _logger.LogInformation("gRPC internal call received for product validation.");

            var response = new GetProductsValidationResponse();

            // Extract GUIDs from the incoming string-based proto array
            var productIds = request.Products
                .Select(p => Guid.TryParse(p.ProductId, out var guid) ? guid : Guid.Empty)
                .Where(id => id != Guid.Empty)
                .ToList();

            // Fetch matching products from PostgreSQL
            var dbProducts = await _dbContext.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);

            foreach (var requestedProduct in request.Products)
            {
                if (Guid.TryParse(requestedProduct.ProductId, out var prodGuid) && dbProducts.TryGetValue(prodGuid, out var product))
                {
                    // Simple mock inventory check: check if we have enough items (or assume true if database does not track it explicitly yet)
                    // If you implemented a StockQuantity column in step 3, use it here, e.g., product.StockQuantity >= requestedProduct.Quantity
                    bool inStock = true;

                    response.ValidatedProducts.Add(new ValidatedProductItem
                    {
                        ProductId = product.Id.ToString(),
                        Name = product.Name,
                        Price = (double)product.Price,
                        IsInStock = inStock,
                        CurrentStock = 100 // Mock value or map directly from your entity data
                    });
                }
                else
                {
                    // Product not found in Catalog Database
                    response.ValidatedProducts.Add(new ValidatedProductItem
                    {
                        ProductId = requestedProduct.ProductId,
                        IsInStock = false
                    });
                }
            }

            return response;
        }
    }
}

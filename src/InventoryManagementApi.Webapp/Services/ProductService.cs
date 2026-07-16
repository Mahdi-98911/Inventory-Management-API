using InventoryManagementApi.Models;
using InventoryManagementApi.Repositories;

namespace InventoryManagementApi.Services
{
    public class ProductService : IProductService
    {
        private readonly ILogger<ProductService> _logger;
        private readonly IProductRepository _repository;

        public ProductService(ILogger<ProductService> logger, IProductRepository repository)
        {
            _logger = logger;
            _repository = repository;
        }

        public async Task<Product> AddProductAsync(string name, string sku, decimal price,
                                                   int stockQuantity, int categoryId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty!");

            if (string.IsNullOrWhiteSpace(sku))
                throw new ArgumentException("SKU is required!");

            if (price <= 0)
                throw new ArgumentException("Price cannot be negative or zero!");

            if (stockQuantity < 0)
                throw new ArgumentException("Stock quantity cannot be negative!");

            if (await _repository.SkuUniquenessCheckAsync(sku))
                throw new InvalidOperationException($"SKU '{sku}' already exists!");

            var product = new Product
            {
                Name = name,
                SKU = sku,
                Price = price,
                StockQuantity = stockQuantity,
                CategoryId = categoryId
            };

            return await _repository.AddProductAsync(product);
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            var products = await _repository.GetAllProductsAsync();
            _logger.LogInformation("Retrieved {Count} products", products.Count);
            return products ?? new List<Product>();
        }

        public async Task<List<Product>> GetByCategoryIdAsync(int categoryId)
        {
            if (categoryId <= 0)
                throw new ArgumentException("Category ID cannot be negative or zero!");

            var products = await _repository.GetByCategoryAsync(categoryId);
            return products ?? new List<Product>();
        }

        public async Task<Product?> GetByProductIdAsync(int productId)
        {
            if (productId <= 0)
                throw new ArgumentException("Product ID cannot be negative or zero!");

            return await _repository.GetByProductIdAsync(productId);
        }

        // ==================== FIXED UPDATE ====================
        public async Task UpdateProductAsync(int id, string? name, string? sku,
                                           decimal? price, int? stockQuantity, int? categoryId)
        {
            if (id <= 0)
                throw new ArgumentException("You need to enter a valid ID!");

            var existingProduct = await _repository.GetByProductIdAsync(id);
            if (existingProduct == null)
                throw new KeyNotFoundException($"Product with ID {id} not found!");

            // Only update fields that were provided
            if (!string.IsNullOrWhiteSpace(name))
                existingProduct.Name = name;

            if (!string.IsNullOrWhiteSpace(sku))
                existingProduct.SKU = sku;

            if (price.HasValue && price.Value > 0)
                existingProduct.Price = price.Value;

            if (stockQuantity.HasValue && stockQuantity.Value >= 0)
                existingProduct.StockQuantity = stockQuantity.Value;

            if (categoryId.HasValue && categoryId.Value > 0)
                existingProduct.CategoryId = categoryId.Value;

            await _repository.UpdateProductAsync(existingProduct);
            _logger.LogInformation("Product {Id} updated successfully", id);
        }

        public async Task DeleteProductAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID cannot be zero or negative!");

            await _repository.DeleteProductAsync(id);
        }

        public async Task<List<Product>> GetFilteredAsync(decimal? minPrice, decimal? maxPrice, int? categoryId)
        {
            // Handle nulls safely
            decimal min = minPrice ?? 0;
            decimal max = maxPrice ?? decimal.MaxValue;
            int? catId = categoryId;

            if (min < 0 || max < 0)
                throw new ArgumentException("Price cannot be negative");

            return await _repository.GetFilteredAsync(min, max, catId);
        }
    }
}
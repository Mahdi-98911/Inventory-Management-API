using InventoryManagementApi.Models;

namespace InventoryManagementApi.Repositories
{
    public interface IProductRepository
    {
        Task<Product> AddProductAsync(Product product);
        Task<List<Product>> GetAllProductsAsync();
        Task<List<Product>> GetByCategoryAsync(int categoryId);
        Task<Product?> GetByProductIdAsync(int productId);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(int id);
        Task<List<Product>> GetLowStockAsync(int threshold);
        Task<List<Product>> GetFilteredAsync(decimal? minPrice, decimal? maxPrice, int? categoryId);
        Task<bool> SkuUniquenessCheckAsync(string sku);
    }
}

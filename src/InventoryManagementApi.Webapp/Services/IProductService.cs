using InventoryManagementApi.Models;

namespace InventoryManagementApi.Services
{
    public interface IProductService
    {
        Task<Product> AddProductAsync(string Name, string SKU, decimal Price, int StockQuantity, int CategoryId);
        Task<List<Product>> GetAllProductsAsync();
        Task<List<Product>> GetByCategoryIdAsync(int CategoryId);
        Task<Product?> GetByProductIdAsync(int ProductId);
        Task UpdateProductAsync(int id , string? Name, string? SKU, decimal? Price, int? StockQuantity, int? CategoryId);
        Task DeleteProductAsync(int id);
        Task<List<Product>> GetFilteredAsync(decimal? minPrice, decimal? maxPrice, int? categoryId);
    }
}

using InventoryManagementApi.Data;
using InventoryManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementApi.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Product> AddProductAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }
        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _context.Products.Include(p => p.Category).ToListAsync();
        }
        public async Task<List<Product>> GetByCategoryAsync(int categoryId)
        {
            return await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.CategoryId == categoryId)
                .OrderByDescending(p =>p.Price)
                .ToListAsync();
        }
        public async Task<Product?> GetByProductIdAsync(int productId)
        {
            return await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == productId);
        }
        public async Task UpdateProductAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteProductAsync(int id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if(product == null)
            {
                return;
            }
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
        public async Task<List<Product>> GetLowStockAsync(int threshold)
        {
            return await _context.Products
                 .Include(p => p.Category)
                 .Where(p => p.StockQuantity < threshold)
                 .ToListAsync();
        }
        public async Task<List<Product>> GetFilteredAsync(decimal? minPrice, decimal? maxPrice, int? categoryId)
        {
            return await _context.Products
        .AsNoTracking()
        .Include(p => p.Category)
        .Where(p => (!minPrice.HasValue || p.Price >= minPrice.Value) &&
                    (!maxPrice.HasValue || p.Price <= maxPrice.Value) &&
                    (!categoryId.HasValue || p.CategoryId == categoryId.Value))
        .OrderByDescending(p => p.Price)
        .ToListAsync();
        }
        public async Task<bool> SkuUniquenessCheckAsync(string sku)
        {
            return await _context.Products.AnyAsync(p => p.SKU == sku);
        }
    }
}

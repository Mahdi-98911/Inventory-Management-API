using InventoryManagementApi.Models;

namespace InventoryManagementApi.Services
{
    public interface ICategoryService
    {
        Task<Category> AddCategoryAsync(Category category);
        Task<List<Category>> GetAllCategoriesAsync();
        Task<Category?> GetCategoryByIdAsync(int id);
        Task UpdateCategoryAsync(int id , Category category);
        Task DeleteCategoryAsync(int id);
    }
}
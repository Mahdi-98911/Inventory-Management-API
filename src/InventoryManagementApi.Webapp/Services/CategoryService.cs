using InventoryManagementApi.Models;
using InventoryManagementApi.Repositories;

namespace InventoryManagementApi.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ILogger<CategoryService> _logger;
        private readonly ICategoryRepository _repository;

        public CategoryService(ILogger<CategoryService> logger, ICategoryRepository repository)
        {
            _logger = logger;
            _repository = repository;
        }

        public async Task<Category> AddCategoryAsync(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
                throw new ArgumentException("Category name cannot be empty!");

            // You can add more validation here (e.g., check if name already exists)

            await _repository.AddCategoryAsync(category);
            _logger.LogInformation("New category added: {CategoryName} (ID: {Id})",
                                   category.Name, category.Id);

            return category;
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            var categories = await _repository.GetAllCategoriesAsync();
            _logger.LogInformation("Retrieved {Count} categories", categories.Count);
            return categories;
        }

        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Category ID cannot be negative or zero!");

            var category = await _repository.GetCategoryByIdAsync(id);

            if (category == null)
                _logger.LogWarning("Category with ID {Id} not found", id);

            return category;
        }

        public async Task UpdateCategoryAsync(Category category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));

            if (category.Id <= 0)
                throw new ArgumentException("Invalid category ID");

            if (string.IsNullOrWhiteSpace(category.Name))
                throw new ArgumentException("Category name cannot be empty!");

            var existing = await _repository.GetCategoryByIdAsync(category.Id);
            if (existing == null)
                throw new KeyNotFoundException($"Category with ID {category.Id} not found");

            await _repository.UpdateCategoryAsync(category);
            _logger.LogInformation("Category {Id} updated successfully", category.Id);
        }

        public async Task DeleteCategoryAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Category ID cannot be negative or zero!");

            var category = await _repository.GetCategoryByIdAsync(id);
            if (category == null)
                throw new KeyNotFoundException($"Category with ID {id} not found");

            await _repository.DeleteCategoryAsync(id);
            _logger.LogInformation("Category {Id} deleted successfully", id);
        }
    }
}
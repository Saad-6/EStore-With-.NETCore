using EStore.DTOs;
using EStore.Entities;
using EStore.Models;

namespace EStore.Interfaces;
public interface ICategoryRepository
{
    Task<Response> AddCategory(Category category);
    Task<Response> UpdateCategory(Category category);
    Task<List<SimpleCategoryDTO>> GetCategoriesByIds(List<int> categoryIds);
    Task<List<CategoryEntity>> GetCategoriesByName(string query);
    Task<bool> DeleteCategory(int id);
    Task<CategoryEntity> GetCategoryById(int id);
    Task<bool> SeedCategoriesFromJsonAsync(string jsonFilePath);
    Task<(List<CategoryEntity>, int)> GetAllCategoriesAsync(int page = 1, int size = 10, string? query = null);
}

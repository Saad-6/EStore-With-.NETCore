using System.Text.Json;
using EStore.DTOs;
using EStore.Entities;
using EStore.Interfaces;
using EStore.Models;
using LinqToDB;

namespace EStore.Services;

public class CategoryRepository : ICategoryRepository
{
    private readonly IAltDataContext _dataContext;
    private readonly ILogRepository _logger;

    private readonly IFileHandler _fileHandler;
    private const string DIRECTORY = "StaticFiles";
    private const string SUB_DIRECTORY = "images/categories";
    private readonly IAppSettingsService _appSettingsService;

    private Response _response = new();

    public CategoryRepository(IAltDataContext dataContext, ILogRepository logger,IFileHandler fileHandler, IAppSettingsService appSettingsService)
    {
        _dataContext = dataContext;
        _logger = logger;
        _fileHandler = fileHandler;
        _appSettingsService = appSettingsService;
    }

    public async Task<Response> UpdateCategory(Category category)
    {
        try
        {
            var existingCategory = await _dataContext
                .Categories.FirstOrDefaultAsync(m => m.Id == category.Id);

            if (existingCategory == null)
            {
                _response.Success = false;
                _response.Error = "Category not found";
                return _response;
            }

            existingCategory.Name = category.Name;
            existingCategory.Description = category.Description;
            if (string.IsNullOrEmpty(category.Url)) // It means delete the existing image
            {
                 _fileHandler.DeleteFile(existingCategory?.ThumbNailUrl ?? "");
            }
            if(category.ImageFile != null)
            {
                var file = await _fileHandler.SaveFileAsync(category?.ImageFile, DIRECTORY, SUB_DIRECTORY);
                var fileName = (string)file.Data;
                existingCategory.ThumbNailUrl = fileName;
            }

            await _dataContext.UpdateAsync(existingCategory);
        }
        catch(Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            _response.Error = ex.Message;
            _response.Success = false;
        }

        return _response;
    }

    public async Task<List<SimpleCategoryDTO>> GetCategoriesByIds(List<int> categoryIds)
    {
        var categories = _dataContext.Categories.Where(m => categoryIds.Contains(m.Id));
        return await categories.Select(m => new SimpleCategoryDTO
        {
            Id = m.Id,
            ImageUrl = m.ThumbNailUrl,
            Name = m.Name
        }).ToListAsync();
    }
    public async Task<Response> AddCategory(Category category)
    {
        try
        {
            var newCategory = new CategoryEntity
            {
                Description = category.Description,
                Name = category.Name,
            };
            if(category.ImageFile != null)
            {
                var file = await _fileHandler.SaveFileAsync(category?.ImageFile, DIRECTORY, SUB_DIRECTORY);
                var fileName = (string)file.Data;
                newCategory.ThumbNailUrl = fileName;
            }

            await _dataContext.InsertAsync(newCategory);
        }
        catch(Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            _response.Error = ex.Message;
            _response.Success = false;
        }
        return _response;
    }

    public async Task<bool> DeleteCategory(int id)
    {
        try
        {
            var category = await _dataContext.Categories.FirstOrDefaultAsync(m=>m.Id == id);
            _fileHandler.DeleteFile(category.ThumbNailUrl);
            if (category == null) return false;

            await _dataContext.DeleteAsync(category);
            return true;
        }
        catch(Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            return false;
        }
    }
    
    public async Task<bool> SeedCategoriesFromJsonAsync(string jsonFilePath)
    {
        try
        {
            if (!File.Exists(jsonFilePath))
                return false;

            var json = await File.ReadAllTextAsync(jsonFilePath);
            var categories = JsonSerializer.Deserialize<List<CategoryEntity>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (categories == null || !categories.Any())
                return false;

            foreach (var category in categories)
            {
                // Optional: Check for duplicates by Name if needed
                var exists = await _dataContext.Categories.AnyAsync(c => c.Name == category.Name);
                if (!exists)
                {
                    await _dataContext.InsertAsync(category);
                }
            }

            return true;
        }
        catch (Exception ex)
        {
            await _logger.LogAsync($"Seeding failed: {ex.Message}");
            return false;
        }
    }


    public async Task<(List<CategoryEntity> , int)> GetAllCategoriesAsync(
        int page = 1, 
        int size = 10, 
        string? query = null)
    {
        int index = (page - 1) * size;

        var categoryQuery = _dataContext.Categories.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query))
        {
            query = query.ToLower();
            categoryQuery = categoryQuery.Where(c =>
                c.Name.ToLower().Contains(query) ||
                c.Description.ToLower().Contains(query));
        }

        var totalCount = await categoryQuery.CountAsync();

        var categories = await categoryQuery
            .Skip(index)
            .Take(size)
            .Select(m => new CategoryEntity
            {
                Id = m.Id,
                Name = m.Name,
                Description = m.Description,
                ThumbNailUrl = m.ThumbNailUrl.Contains("http", StringComparison.OrdinalIgnoreCase)
                    ? m.ThumbNailUrl
                    : $"{_appSettingsService.BaseUrl}/{m.ThumbNailUrl}",
            })
            .ToListAsync();

        return (categories, totalCount);
    }



    public async Task<List<CategoryEntity>> GetCategoriesByName(string query)
    {
        return await _dataContext.Categories
            .Where(c => c.Name.Contains(query))
            .ToListAsync();
    }

    public async Task<CategoryEntity> GetCategoryById(int id)
    {
        return await _dataContext.Categories.FirstOrDefaultAsync(m=>m.Id == id);
    }

}

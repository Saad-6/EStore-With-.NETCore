
using EStore.Interfaces;
using EStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EStore.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryRepository _categoryRepository;

    
    public CategoryController(ICategoryRepository categoryRepository)
    {
         _categoryRepository = categoryRepository;

    }

    [HttpGet]
    public async Task<IActionResult> GetCategories(
        [FromQuery] int page = 1,
        [FromQuery] int size = 10,
        [FromQuery] string query = ""
        )
    {
        var (categories, count) = await _categoryRepository.GetAllCategoriesAsync(page, size, query);
        
        return Ok(new
        {
            categories,
            count
        });
    }
    
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> AddCategory([FromForm] Category category)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
 

        var response = await _categoryRepository.AddCategory(category);

        if (!response.Success)
        {
            return BadRequest(new {message = response.Error});
        }

        return Ok();
    }

    [Authorize(Roles = "Admin")]
    [HttpPut]
    public async Task<IActionResult> UpdateCategory([FromForm] Category category)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var response = await _categoryRepository.UpdateCategory(category);

        if (!response.Success)
        {
            return BadRequest(new {message  = response.Error});
        }

        return Ok();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> RemoveCategory(int id)
    {
        if (id == 0)
        {
            return BadRequest();
        }

        await _categoryRepository.DeleteCategory(id);
        return Ok();

    }
}

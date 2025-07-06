using EStore.Code;
using EStore.Interfaces;
using EStore.Models;
using EStore.Models.Products;
using EStore.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EStore.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly IProductRepository _productRepository;

    public ProductController(IProductRepository productRepository)
    {
        _productRepository = productRepository;
   
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts(
        [FromQuery] int page = 1,
        [FromQuery] int size = 10,
        [FromQuery] string category = "all",
        [FromQuery] decimal? startPrice = null,
        [FromQuery] decimal? endPrice = null)
    {
        var products = await _productRepository.GetAllAsync(page,size,category, startPrice, endPrice);
        return Ok(products);
    }
    [HttpGet("simple")]
    public async Task<IActionResult> GetSimpleProducts(
        [FromQuery] int page = 1,
        [FromQuery] int size = 10,
        [FromQuery] string category = "all"
        
        )
    {
        try
        {
            // Get paginated products
            var products = await _productRepository.GetProductDTOs(page, size, category);
        
            // Get total count for pagination
            var totalCount = await _productRepository.GetProductsCountAsync();
        
            var result = new
            {
                Products = products,
                TotalCount = totalCount,
                Page = page,
                Size = size,
                TotalPages = (int)Math.Ceiling((double)totalCount / size)
            };

            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred while fetching products: {ex.Message}");
        }
    }

    [HttpPost("variants-and-options")]
    public async Task<IActionResult> GetVariantsAndOptions([FromForm] List<int> variantIds, [FromForm] List<int> optionIds)
    {
        var response = await _productRepository.GetVariantsAndOptions(variantIds, optionIds);
        if (response.Success)
        {
            return Ok(response.Data);
        }
        return BadRequest(response.Error);
    }

    [HttpGet("{slug}")]
    public async Task<IActionResult> GetProductBySlug(string slug)
    {
        Console.WriteLine($"HIT at {DateTime.Now}");
        var products = await _productRepository.GetProductBySlug(slug);
        return Ok(products);
    }

    [HttpGet("id/{id}")]
    public async Task<IActionResult> GetProductById(int id)
    {
        var products = await _productRepository.GetProductById(id);
        return Ok(products);
    }

    [HttpGet("recommendations/{slug}")]
    public async Task<IActionResult> GetProductRecommendations(string slug)
    {
        var products = await _productRepository.GetRandomProducts();
        return Ok(products);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> AddOrUpdateProduct([FromForm] ProductAPI product, [FromQuery] string operation)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        Response response;

        if (operation == Operation.Add.ToString().ToLower())
        {
            response = await _productRepository.SaveAsync(product);
        }
        else
        {
            response = await _productRepository.UpdateAsync(product);
        }
        if (response.Success)
        {
            return Ok(product);
        }
        return BadRequest(response.Error);
    }
    [HttpPost("Review/{productId}")]
    public async Task<IActionResult> AddReview([FromRoute] int productId, [FromBody] ReviewDTO reviewDto)
    {
        var response = await _productRepository.GiveReviewAsync(productId, reviewDto);

        if (response.Success)
        {
            return Ok();
        }

        return BadRequest(response);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{productId}")]
    public async Task<IActionResult> RemoveProduct(int productId)
    {
  
        Response response = await _productRepository.DeleteAsync(productId);
        if (response.Success) 
        {
            return Ok();
        }
        return BadRequest(response.Error);
    }
    // Add this method to your ProductController class

    [Authorize(Roles = "Admin")]
    [HttpPost("delete-range")]
    public async Task<IActionResult> DeleteRange([FromBody] List<int> productIds)
    {
        if (productIds == null || !productIds.Any())
        {
            return BadRequest("Product IDs list cannot be empty");
        }

        try
        {
            var response = await _productRepository.DeleteRange(productIds);
            if (response.Success)
            {
                return Ok(new { message = $"Successfully deleted {productIds.Count} products" });
            }
            return BadRequest(response.Error);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred while deleting products: {ex.Message}");
        }
    }

    // search endpoint
    [HttpGet("search")]
    public async Task<IActionResult> SearchProducts(
        [FromQuery] string query,
        [FromQuery] int page = 1,
        [FromQuery] int size = 10)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return BadRequest("Search query cannot be empty");
        }

        try
        {
            // Get search results with pagination
            var searchResults = await _productRepository.Search(query, page, size);
        
            // Get total count of search results (without pagination)
            var totalSearchCount = await _productRepository.GetSearchResultsCount(query);
        
            var result = new
            {
                Products = searchResults,
                TotalCount = totalSearchCount,
                Page = page,
                Size = size,
                TotalPages = (int)Math.Ceiling((double)totalSearchCount / size)
            };

            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred while searching products: {ex.Message}");
        }
    }
}

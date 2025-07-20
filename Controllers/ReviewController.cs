using EStore.Interfaces;
using EStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace EStore.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReviewController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }
    [HttpPost("Review/{productId}")]
    public async Task<IActionResult> AddReview([FromRoute] int productId, [FromBody] ReviewDTO reviewDto)
    {
        var response = await _reviewService.GiveReviewAsync(productId, reviewDto);

        if (response.Success)
        {
            return Ok();
        }

        return BadRequest(response);
    }
    
    [HttpGet]
    public async Task<IActionResult> GetReviewsAsync(
        [FromQuery] int productId = 0,
        [FromQuery] int page = 1,
        [FromQuery] int size = 10,
        [FromQuery] bool sortByHighestRated = true
        )
    {
        var (reviews, count) =  await _reviewService.GetReviewsAsync(productId, page, size , sortByHighestRated);
        return Ok(new
        {
            reviews,
            count
        });
    }
    

}
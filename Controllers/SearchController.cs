
using EStore.DTOs;
using EStore.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EStore.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SearchController : ControllerBase
{
    private readonly IProductRepository _productService;
    private readonly IFaqService _faqService;
    private readonly IReviewService  _reviewService;
    private readonly IPageService _pageService;

    public SearchController(
        IProductRepository productService,
        IFaqService faqService,
        IReviewService reviewService,
        IPageService pageService)
    {
        _productService = productService;
        _faqService = faqService;
        _reviewService = reviewService;
        _pageService = pageService;
    }
    
    [HttpGet]
    public async Task<IActionResult> Search(string query)
    {

        var searchPageDto = new SearchPageDTO();
        
        searchPageDto.Products = await _productService.Search(query);
        searchPageDto.Reviews = await _reviewService.Search(query);
        searchPageDto.FAQs =  await _faqService.Search(query);
        searchPageDto.PageCards = await _pageService.GetPageCardsAsync(searchQuery: query);
        
        return Ok(searchPageDto);
    }

}

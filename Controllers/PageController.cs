using Microsoft.AspNetCore.Mvc;
using EStore.Interfaces;
using EStore.DTOs;
using EStore.Models;

namespace EStore.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PageController : ControllerBase
{
    private readonly IPageService _pageService;

    public PageController(IPageService pageService)
    {
        _pageService = pageService;
    }

    // GET: api/page/cards?page=1&size=5&searchQuery=&latestFirst=true&pageType=BlogPost
    [HttpGet("cards")]
    public async Task<IActionResult> GetPageCards(
        [FromQuery] int page = 1,
        [FromQuery] int size = 5,
        [FromQuery] string? searchQuery = null,
        [FromQuery] bool latestFirst = true,
        [FromQuery] PageType pageType = PageType.BlogPost)
    {
        var result = await _pageService.GetPageCardsAsync(page, size, searchQuery, latestFirst, pageType);
        return Ok(result);
    }

    // GET: api/page/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetPageById(int id)
    {
        var page = await _pageService.GetPageDetailsByIdAsync(id);
        if (page == null)
            return NotFound();
        return Ok(page);
    }

    // GET: api/page/slug/about-us?type=StaticPage
    [HttpGet("slug/{slug}")]
    public async Task<IActionResult> GetPageBySlug(string slug, [FromQuery] PageType type = PageType.BlogPost)
    {
        var page = await _pageService.GetPageDetailsBySlugAsync(slug, type);
        if (page == null)
            return NotFound();
        return Ok(page);
    }

    // POST: api/page
    [HttpPost]
    public async Task<IActionResult> CreatePage([FromForm] PageCreateDTO dto,[FromForm] List<IFormFile> files)
    {
        if (files != null && files.Count > 0)
        {
            var section = dto.Sections.FirstOrDefault(m => m.SectionType == SectionType.Blog);
            if (section?.Blog != null)
            {
                section.Blog.ImagesInsideHtml = files;
            }
        }
        var result = await _pageService.CreatePageAsync(dto);
        if (!result.Success)
            return BadRequest(result);
        return Ok(result);
    }
    
    [HttpPut]
    public async Task<IActionResult> UpdatePage([FromForm] PageUpdateDTO dto, [FromForm] List<IFormFile> files)
    {
        try
        {
            var result = await _pageService.UpdatePageAsync(dto, files);
            return result.Success ? Ok(result) : BadRequest(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new Response{Error = "Internal server error"});
        }
    }

    // PUT: api/page
    //[HttpPut]
    //public async Task<IActionResult> UpdatePage([FromForm] PageCreateDTO dto)
    //{
    //    var result = await _pageService.UpdatePageAsync(dto);
    //    if (!result.Success)
    //        return BadRequest(result);
    //    return Ok(result);
    //}

    // DELETE: api/page/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePage(int id)
    {
        var result = await _pageService.DeletePageAsync(id);
        if (!result.Success)
            return NotFound(result);
        return Ok(result);
    }

    // PATCH: api/page/{id}/publish?status=true
    [HttpPatch("{id:int}/publish")]
    public async Task<IActionResult> SetPublishedStatus(int id, [FromQuery] bool status)
    {
        var result = await _pageService.SetPublishedStatusAsync(id, status);
        if (!result.Success)
            return BadRequest(result);
        return Ok(result);
    }

    // POST: api/page/{pageId}/section
    [HttpPost("{pageId:int}/section")]
    public async Task<IActionResult> AddSection(int pageId, [FromForm] SectionCreateDTO dto)
    {
        var result = await _pageService.AddSectionAsync(pageId, dto);
        if (!result.Success)
            return BadRequest(result);
        return Ok(result);
    }

    // PUT: api/page/section/{sectionId}
    [HttpPut("section/{sectionId:int}")]
    public async Task<IActionResult> UpdateSection(int sectionId, [FromForm] SectionCreateDTO dto)
    {
        var result = await _pageService.UpdateSectionAsync(sectionId, dto);
        if (!result.Success)
            return BadRequest(result);
        return Ok(result);
    }

    // DELETE: api/page/section/{sectionId}
    [HttpDelete("section/{sectionId:int}")]
    public async Task<IActionResult> DeleteSection(int sectionId)
    {
        var result = await _pageService.DeleteSectionAsync(sectionId);
        if (!result.Success)
            return BadRequest(result);
        return Ok(result);
    }

    // PATCH: api/page/{pageId}/sections/reorder-v2
    [HttpPatch("{pageId:int}/sections/reorder-v2")]
    public async Task<IActionResult> ReorderSectionsV2(int pageId, [FromBody] ReorderSectionsRequest request)
    {
        var result = await _pageService.ReorderSectionsV2Async(pageId, request.Sections);
        if (!result.Success)
            return BadRequest(result);
        return Ok(result);
    }
    
    // PATCH: api/page/{pageId}/sections/reorder
    [HttpPatch("{pageId:int}/sections/reorder")]
    public async Task<IActionResult> ReorderSections(int pageId, [FromBody] List<int> orderedSectionIds)
    {
        var result = await _pageService.ReorderSectionsAsync(pageId, orderedSectionIds);
        if (!result.Success)
            return BadRequest(result);
        return Ok(result);
    }
}

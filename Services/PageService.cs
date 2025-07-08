using EcommerceAPI.Models;
using EStore.Data;
using EStore.DTOs;
using EStore.Entities;
using EStore.Interfaces;
using EStore.Models;
using LinqToDB;

namespace EStore.Services;

public class PageService : IPageService
{
    private readonly ILogRepository _logger;
    private readonly IAltDataContext _dataContext;
    private readonly IFileHandler _fileHandler;
    private Response _response = new();
    private const string DIRECTORY = "StaticFiles";
    private const string SUB_DIRECTORY = "images/pages";

    public PageService(ILogRepository logger, IAltDataContext dataContext, IFileHandler fileHandler)
    {
        _logger = logger;
        _dataContext = dataContext;
        _fileHandler = fileHandler;
    }
    public async Task<List<PageCardDTO>> GetPageCardsAsync(int page = 1,
        int size = 5,
        string? searchQuery = null,
        bool latestFirst = true,
        PageType pageType = PageType.BlogPost)
    {
        var index = (page - 1) * size;
        var query = _dataContext.Pages.AsQueryable();
        query = query.Where(x => x.PageType == pageType);
        if (searchQuery != null)
        {
            query = query.Where(x => x.Title.Contains(searchQuery) || x.AuthorName.Contains(searchQuery));
        }
        query = query.Skip(index).Take(size);

        if (latestFirst)
        {
            query = query.OrderByDescending(x => x.UpdatedAt); 
        }
        else
        {
            query = query.OrderBy(x => x.UpdatedAt); 
        }

        var pageCards = await query.
            Select(m => new PageCardDTO(m)).ToListAsync();
        return pageCards;
    }

    public async Task<PageDetailDTO> GetPageDetailsByIdAsync(int id)
    {
        try
        {
            var page = _dataContext.Pages.FirstOrDefault(x => x.Id == id);
            if (page == null)
            {
                return null;
            }

            var seo = await _dataContext.SEOs.FirstOrDefaultAsync(x => x.Id == page.SEOId);
            var pageDetailDTO = new PageDetailDTO(page);
            if (seo != null)
            {
                var seoDto = new SEODTO(seo);
                pageDetailDTO.Seo = seoDto;
            }
            return pageDetailDTO;

        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            _response.Success = false;
            _response.Error = ex.Message;
            return null;
        }
    }

    public async Task<PageDetailDTO> GetPageDetailsBySlugAsync(string slug, PageType pageType = PageType.BlogPost)
    {
        try
        {
            var page = await _dataContext.Pages.
                FirstOrDefaultAsync(x => x.Slug == slug && x.PageType == pageType);
            if (page == null)
            {
                return null;
            }

            var seo = await _dataContext.SEOs.FirstOrDefaultAsync(x => x.Id == page.SEOId);
            var pageDetailDTO = new PageDetailDTO(page);
            if (seo != null)
            {
                var seoDto = new SEODTO(seo);
                pageDetailDTO.Seo = seoDto;
            }
            return pageDetailDTO;

        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            _response.Success = false;
            _response.Error = ex.Message;
            return null;
        }
    }

    public async Task<Response> CreatePageAsync(PageDetailDTO pageDetail)
    {
        await using (var transaction = await _dataContext.BeginTransactionAsync())
        {
            try
            {
                if (await SlugExistsAsync(pageDetail.Slug, pageDetail.PageType))
                {
                    _response.Success = false;
                    _response.Error = "Page Slug has to be unique";
                    return _response;
                }
                var page = new PageEntity
                {
                    AuthorName = pageDetail.AuthorName,
                    Title = pageDetail.Title,
                    Excerpt = pageDetail.Excerpt,
                    Content = pageDetail.Content,
                    IsPublished = pageDetail.IsPublished,
                    PublishedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    Tags = pageDetail.Tags,
                    Slug = pageDetail.Slug,
                    PageType = pageDetail.PageType
                };

                // If image is a url
                if (pageDetail.CoverImageUrl != null && pageDetail.CoverImageUrl.Contains("http"))
                {
                    page.CoverImageUrl = pageDetail.CoverImageUrl;
                }

                if (pageDetail.ImagesInsideHtml != null)
                {
                      foreach (var image in pageDetail?.ImagesInsideHtml)
                      {
                          await _fileHandler.SaveFileAsync(image, DIRECTORY, SUB_DIRECTORY);
                      }
                }


                // If image is a file
                if (pageDetail.CoverImageFile != null)
                {
                    _response = await _fileHandler.SaveFileAsync(pageDetail.CoverImageFile, DIRECTORY, SUB_DIRECTORY);
                    var url = (string)_response?.Data ?? "placeholder-img.png";
                    page.CoverImageUrl = url;
                }

                if (pageDetail.Seo != null)
                {
                    var seoId = await _dataContext.InsertWithInt32IdentityAsync(new SEOEntity()
                    {
                        MetaDescription = pageDetail.Seo.MetaDescription,
                        CanonicalUrl = pageDetail.Seo.CanonicalUrl,
                        MetaKeywords = pageDetail.Seo.MetaKeywords,
                        MetaTitle = pageDetail.Seo.MetaTitle,
                    });
                    page.SEOId = seoId;
                }

                await _dataContext.InsertAsync(page);
                await transaction.CommitAsync();
                return _response;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logger.LogAsync(ex.Message);
                _response.Success = false;
                _response.Error = ex.Message;
                return _response;
            }
        }
    }

    public async Task<Response> UpdatePageAsync(PageDetailDTO pageDetail)
    { 
        await using (var transaction = await _dataContext.BeginTransactionAsync())
        {
            try
            {
                var page = _dataContext.Pages.FirstOrDefault(x => x.Id == pageDetail.Id);
                if (page == null)
                {
                    _response.Success = false;
                    _response.Error = "Page not found";
                    return _response;
                }
                // Delete any existing image file if any
                if(!string.IsNullOrEmpty(pageDetail.CoverImageUrl))
                {
                    _fileHandler.DeleteFile(pageDetail.CoverImageUrl);
                }

                // If image is a url
                if (pageDetail.CoverImageUrl != null && pageDetail.CoverImageUrl.Contains("http"))
                {
                    // Delete any existing image file if any
                    _fileHandler.DeleteFile(pageDetail.CoverImageUrl);
                    page.CoverImageUrl = pageDetail.CoverImageUrl;
                }

                // If image is a file
                if (pageDetail.CoverImageFile != null)
                {
                    _response = await _fileHandler.SaveFileAsync(pageDetail.CoverImageFile, DIRECTORY, SUB_DIRECTORY);
                    var url = (string)_response?.Data ?? "placeholder-img.png";
                    page.CoverImageUrl = url;
                }

                if (pageDetail.Seo != null)
                {
                    var seo = await _dataContext.SEOs.FirstOrDefaultAsync(m=>m.Id == page.SEOId);
                    
                    // If it previously didn't exist, create it
                    if (seo == null)
                    {
                        seo = new SEOEntity();
                    }
                    seo.MetaDescription =  pageDetail.Seo.MetaDescription;
                    seo.CanonicalUrl = pageDetail.Seo.CanonicalUrl;
                    seo.MetaKeywords = pageDetail.Seo.MetaKeywords;
                    seo.MetaTitle = pageDetail.Seo.MetaTitle;
                    if (page.SEOId is null or 0)
                    {
                        var seoId = await _dataContext.InsertWithInt32IdentityAsync(seo);
                        page.SEOId = seoId;
                    }
                    else
                    {
                        await _dataContext.UpdateAsync(seo);
                    }
                }

                page.AuthorName = pageDetail.AuthorName;
                page.Excerpt = pageDetail.Excerpt;
                page.Content = pageDetail.Content;
                page.IsPublished = pageDetail.IsPublished;
                page.UpdatedAt = DateTime.UtcNow;
                page.Tags = pageDetail.Tags;
                page.Slug = pageDetail.Slug;
                page.PageType = pageDetail.PageType;
                
                await _dataContext.UpdateAsync(page);
                await transaction.CommitAsync();
                return _response;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _logger.LogAsync(ex.Message);
                _response.Success = false;
                _response.Error = ex.Message;
                return _response;
            }
        }
    }

    public async Task<Response> DeletePageAsync(int id)
    {
        try
        {
            var page = await _dataContext.Pages.FirstOrDefaultAsync(x => x.Id == id);

            if (page == null)
            {
                throw new Exception("Page not found");
            }
            var seo = await _dataContext.SEOs.FirstOrDefaultAsync(m=>m.Id == page.SEOId);
            if (seo != null)
            {
                await _dataContext.DeleteAsync(seo);
            }
            await _dataContext.DeleteAsync(page);
            return _response;
        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            _response.Success = false;
            _response.Error = ex.Message;
            return _response;
        }
    }

    public async Task<bool> SlugExistsAsync(string slug, PageType type, int? excludeId = null)
    {
        try
        {
            return await _dataContext.Pages
                .Where(x => x.Slug == slug && x.PageType == type && x.Id != excludeId)
                .AnyAsync();

        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            throw;
        }

    }

    public async Task<Response> SetPublishedStatusAsync(int id, bool status)
    {
        try
        {
            var page = _dataContext.Pages.FirstOrDefault(x => x.Id == id);
            if (page == null)
            {
                throw new Exception("Page not found");
            }
            page.IsPublished =  status;
            await _dataContext.UpdateAsync(page);

            return _response;
        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            _response.Success = false;
            _response.Error = ex.Message;
            return _response;
        }
    }

    public Task SeedDefaultPagesAsync()
    {
        throw new NotImplementedException();
    }
}
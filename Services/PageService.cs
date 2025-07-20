
using EcommerceAPI.Models;
using EStore.DTOs;
using EStore.Entities;
using EStore.Interfaces;
using EStore.Models;
using LinqToDB;

namespace EStore.Services;

public class PageService : IPageService
{
    private readonly ILogRepository _logger;
    private readonly IProductRepository _productService;
    private readonly ICategoryRepository _categoryService;
    private readonly IAppSettingsService _appSettings;
    private readonly IAltDataContext _dataContext;
    private readonly IFileHandler _fileHandler;
    private Response _response = new();
    private const string DIRECTORY = "StaticFiles";
    private const string SUB_DIRECTORY = "images/pages";

    public PageService(
        ILogRepository logger,
        IAltDataContext dataContext,
        IFileHandler fileHandler,
        IProductRepository productService,
        ICategoryRepository categoryService,
        IAppSettingsService appSettings)
    {
        _logger = logger;
        _dataContext = dataContext;
        _fileHandler = fileHandler;
        _productService = productService;
        _categoryService = categoryService;
        _appSettings = appSettings;
    }

    public async Task<List<PageCardDTO>> GetPageCardsAsync(int page = 1,
        int size = 5,
        string? searchQuery = null,
        bool latestFirst = true,
        PageType pageType = PageType.BlogPost)
    {
        try
        {
            var query = from p in _dataContext.Pages
                join bs in _dataContext.BlogSections on p.Id equals bs.PageId
                where p.PageType == pageType &&
                      (string.IsNullOrEmpty(searchQuery)
                       || bs.Title.Contains(searchQuery)
                       || (bs.Content != null && bs.Content.Contains(searchQuery))
                       || (bs.Excerpt != null && bs.Excerpt.Contains(searchQuery))
                       || p.Slug.Contains(searchQuery))
                select new { BlogSection = bs, Page = p };

            query = latestFirst
                ? query.OrderByDescending(x => x.BlogSection.PublishedDate)
                : query.OrderBy(x => x.BlogSection.PublishedDate);

            var result = await query
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync();

            return result.Select(x => new PageCardDTO(x.BlogSection, x.Page.Slug, x.Page.Id)).ToList();
        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            return new List<PageCardDTO>();
        }
    }

    public async Task<PageDetailDTO> GetPageDetailsByIdAsync(int id)
    {
        try
        {
            var page = await _dataContext.Pages.FirstOrDefaultAsync(x => x.Id == id);
            if (page == null) return null;

            var dto = new PageDetailDTO
            {
                Id = page.Id,
                Slug = page.Slug,
                IsPublished = page.IsPublished,
                PageType = page.PageType
            };

            // SEO
            if (page.SEOId.HasValue)
            {
                var seoEntity = await _dataContext.SEOs.FirstOrDefaultAsync(s => s.Id == page.SEOId.Value);
                if (seoEntity != null)
                {
                    dto.Seo = new SEODTO
                    {
                        MetaTitle = seoEntity.MetaTitle,
                        MetaDescription = seoEntity.MetaDescription,
                        MetaKeywords = seoEntity.MetaKeywords,
                        CanonicalUrl = seoEntity.CanonicalUrl
                    };
                }
            }

            // Sections
            var sections = new List<SectionDetailDTO>();

            // Blog sections
            var blogSections = await _dataContext.BlogSections
                .Where(s => s.PageId == id)
                .ToListAsync();
            foreach (var s in blogSections)
            {
                var sectionDto = new SectionDetailDTO
                {
                    Id = s.Id,
                    DisplayOrder = s.DisplayOrder,
                    IsVisible = s.IsVisible,
                    CssClasses = s.CssClasses,
                    CustomSettings = s.CustomSettings,
                    SectionType = s.SectionType
                };
                sectionDto.BlogSection = new BlogSectionDTO
                {
                    Title = s?.Title ?? "Title Not Found",
                    Content = s.Content,
                    AuthorName = s.AuthorName,
                    Tags = s.Tags,
                    CoverImageUrl = s.CoverImageUrl,
                    ShowAuthor = s.ShowAuthor,
                    ShowDate = s.ShowDate,
                    ShowTags = s.ShowTags
                };
                
                // Add to sections list
                sections.Add(sectionDto);
            }

            // Grid sections
            var gridSections = await _dataContext.GridSections
                .Where(s => s.PageId == id)
                .ToListAsync();
            foreach (var s in gridSections)
            {
                var sectionDto = new SectionDetailDTO
                {
                    Id = s.Id,
                    DisplayOrder = s.DisplayOrder,
                    IsVisible = s.IsVisible,
                    CssClasses = s.CssClasses,
                    CustomSettings = s.CustomSettings,
                    SectionType = s.SectionType
                };
                sectionDto.GridSection = new GridSectionDTO
                {
                    GridTitle = s.GridTitle,
                    GridType = s.GridType,
                    MaxItems = s.MaxItems,
                    FilterCriteria = s.FilterCriteria,
                    ShowPagination = s.ShowPagination
                };

                var gridContents = await _dataContext.GridContent
                    .Where(m=>m.GridSectionId == s.Id).ToListAsync();
                sectionDto.GridSection.GridContents.Products = await _productService
                    .GetProductsByIdsAsync(gridContents.Select(m=>m.ProductId ?? 0).
                        ToList());
                sectionDto.GridSection.GridContents.Categories = await _categoryService
                    .GetCategoriesByIds(gridContents.Select(m=>m.CategoryId ?? 0)
                        .ToList());
                
                // Add to sections list
                sections.Add(sectionDto);
            }

            // Carousel sections
            var carouselSection = await _dataContext.CarouselSections
                .Where(s => s.PageId == id)
                .FirstOrDefaultAsync();
            
                var carouselSectionDto = new SectionDetailDTO
                {
                    Id = carouselSection?.Id ?? 0,
                    DisplayOrder = carouselSection?.DisplayOrder ?? -1,
                    IsVisible = carouselSection?.IsVisible ?? false,
                    CssClasses = carouselSection?.CssClasses,
                    CustomSettings = carouselSection?.CustomSettings,
                    SectionType = carouselSection?.SectionType ?? SectionType.Carousel
                };
                // get hero items
                if (carouselSection?.Id != null)
                {
                    var settings = await _appSettings.GetGeneralSettingsAsync();
                    var items = await _dataContext.HeroCarousels
                        .Where(h => h.CarouselSectionId == carouselSection.Id)
                        .Select(h => new HeroCarouselDTO
                        {
                            Id = h.Id,
                            ImageUrl = h.ImageUrl.StartsWith("/") ? settings.URL + h.ImageUrl : settings.URL + "/" + h.ImageUrl,
                            Title = h.Title,
                            Subtitle = h.Subtitle,
                            ButtonText = h.ButtonText,
                            ButtonUrl = h.ButtonUrl,
                            CarouselSectionId = h.CarouselSectionId
                        }).ToListAsync();
                    carouselSectionDto.CarouselSection = new CarouselSectionDTO
                    {
                        AutoPlay = carouselSection?.AutoPlay ?? false,
                        AutoPlayInterval = carouselSection?.AutoPlayInterval ?? 0,
                        ShowDots = carouselSection?.ShowDots ?? false,
                        ShowArrows = carouselSection?.ShowArrows ?? false,
                        Height = carouselSection?.Height ?? 0,
                        Items = items
                    };
                    // Add to sections list
                    sections.Add(carouselSectionDto);
                }


            // Review section
            var reviewSection = await _dataContext.ReviewSections
                .Where(s => s.PageId == id)
                .FirstOrDefaultAsync();
            if (reviewSection != null)
            {
                var reviewContents = await _dataContext.ReviewContents.AsQueryable()
                    .Where(m => m.ReviewSectionId == reviewSection.Id).ToListAsync();
                var reviewDTOs = await _dataContext
                    .Reviews.Where(m=> reviewContents
                        .Select(n=> n.ReviewId)
                        .Contains(m.Id)).ToListAsync();

                var reviewSectionDto = new SectionDetailDTO
                {
                    Id = reviewSection.Id,
                    DisplayOrder = reviewSection.DisplayOrder,
                    IsVisible = reviewSection.IsVisible,
                    CssClasses = reviewSection.CssClasses,
                    CustomSettings = reviewSection.CustomSettings,
                    SectionType = reviewSection.SectionType
                };
                reviewSectionDto.ReviewSection = new ReviewSectionDTO
                {
                    MaxReviews = reviewSection.MaxReviews,
                    ShowRating = reviewSection.ShowRating,
                    ShowDate = reviewSection.ShowDate,
                    ShowImages = reviewSection.ShowImages,
                    MinRating = reviewSection.MinRating
                };
                reviewSectionDto.ReviewSection.Reviews = reviewDTOs.Select(m=> new Review
                {
                    Id = m.Id,
                    Comment = m.Comment,
                    Stars = m.Stars,
                    GivenBy =  "User"
                }).ToList();
                
                // Add to sections list
                sections.Add(reviewSectionDto);

            }
            
            dto.Sections = sections.OrderBy(s => s.DisplayOrder).ToList();
            return dto;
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
            var page = await _dataContext.Pages
                .FirstOrDefaultAsync(x => x.Slug == slug && x.PageType == pageType);
            if (page == null) return null;

            return await GetPageDetailsByIdAsync(page.Id);
        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            _response.Success = false;
            _response.Error = ex.Message;
            return null;
        }
    }

    public async Task<Response> CreatePageAsync(PageCreateDTO page)
    {
        await using (var transaction = await _dataContext.BeginTransactionAsync())
        {
            try
            {
                // SEO
                int? seoId = null;
                if (page.Seo != null)
                {
                    var seoEntity = new SEOEntity
                    {
                        MetaTitle = page.Seo.MetaTitle,
                        MetaDescription = page.Seo.MetaDescription,
                        MetaKeywords = page.Seo.MetaKeywords,
                        CanonicalUrl = page.Seo.CanonicalUrl
                    };
                    seoId = await _dataContext.InsertWithInt32IdentityAsync(seoEntity);
                }

                // Create page
                var pageEntity = new PageEntity
                {
                    Slug = page.Slug,
                    IsPublished = page.IsPublished,
                    PageType = page.PageType,
                    SEOId = seoId
                };
                var newPageId = await _dataContext.InsertWithInt32IdentityAsync(pageEntity);

                // Sections
                foreach (var section in page.Sections.OrderBy(s => s.DisplayOrder))
                {
                    switch (section.SectionType)
                    {
                        case SectionType.Blog:
                            var blogSection = new BlogSectionEntity
                            {
                                PageId = newPageId,
                                SectionType = section.SectionType,
                                DisplayOrder = section.DisplayOrder,
                                IsVisible = section.IsVisible,
                                CssClasses = section.CssClasses,
                                CustomSettings = section.CustomSettings,
                                Title = section?.Blog?.Title,
                                Content = section?.Blog?.Content,
                                AuthorName = section?.Blog?.AuthorName,
                                Tags = section?.Blog?.Tags,
                                ShowAuthor = section?.Blog?.ShowAuthor ?? false,
                                ShowDate = section.Blog.ShowDate,
                                ShowTags = section.Blog.ShowTags,
                                Excerpt = section.Blog.Excerpt,
                                PublishedDate = DateTime.UtcNow
                            };
                            
                            if (section.Blog.CoverImageFile != null)
                            {
                                var result = await _fileHandler.SaveFileAsync(section.Blog.CoverImageFile,DIRECTORY, SUB_DIRECTORY);
                                if (result.Success)
                                {
                                    blogSection.CoverImageUrl = (string)result.Data;
                                }
                            }
                            await _dataContext.InsertAsync(blogSection);
                            
                            if (section.Blog.ImagesInsideHtml != null && section.Blog.ImagesInsideHtml.Count > 0)
                            {
                                foreach (var img in section?.Blog?.ImagesInsideHtml)
                                {
                                    await _fileHandler.SaveFileAsync(img, DIRECTORY, SUB_DIRECTORY);
                                }
                            }


                            break;

                        case SectionType.Grid:
                            var gridSection = new GridSectionEntity
                            {
                                PageId = newPageId,
                                SectionType = section.SectionType,
                                DisplayOrder = section.DisplayOrder,
                                IsVisible = section.IsVisible,
                                CssClasses = section.CssClasses,
                                CustomSettings = section.CustomSettings,
                                GridTitle = section.Grid.GridTitle,
                                GridType = section.Grid.GridType,
                                MaxItems = section.Grid.MaxItems,
                                FilterCriteria = section.Grid.FilterCriteria,
                                ShowPagination = section.Grid.ShowPagination
                            };
                            var gridId = await _dataContext.InsertWithInt32IdentityAsync(gridSection);
                            if (section?.Grid?.GridContents?.Categories != null)
                            {
                                foreach (var categoryGridContent in section?.Grid?.GridContents?.Categories)
                                {
                                    await _dataContext.InsertAsync(new GridContentEntity()
                                        {
                                            CategoryId = categoryGridContent.Id,
                                            GridSectionId = gridId
                                        }
                                    );

                                }
                            }
                            if (section?.Grid?.GridContents?.Products != null)
                            {
                                foreach (var productGridContent in section?.Grid?.GridContents?.Products)
                                {
                                    await _dataContext.InsertAsync(new GridContentEntity()
                                        {
                                            
                                            CategoryId = productGridContent.Id,
                                            GridSectionId = gridId
                                        }
                                    );

                                }
                            }
                            break;

                        case SectionType.Carousel:
                            var carouselSection = new CarouselSectionEntity
                            {
                                PageId = newPageId,
                                SectionType = section.SectionType,
                                DisplayOrder = section.DisplayOrder,
                                IsVisible = section.IsVisible,
                                CssClasses = section.CssClasses,
                                CustomSettings = section.CustomSettings,
                                AutoPlay = section.Carousel.AutoPlay,
                                AutoPlayInterval = section.Carousel.AutoPlayInterval,
                                ShowDots = section.Carousel.ShowDots,
                                ShowArrows = section.Carousel.ShowArrows,
                                Height = section.Carousel.Height
                            };
                            var newCarouselId = await _dataContext.InsertWithInt32IdentityAsync(carouselSection);
                            // Hero items
                            if (section?.Carousel?.Items != null)
                            {
                                foreach (var item in section.Carousel.Items)
                                {
                                    var hero = new HeroCarouselEntity
                                    {
                                        CarouselSectionId = newCarouselId,
                                        ImageUrl = item.ImageUrl,
                                        Title = item.Title,
                                        Subtitle = item.Subtitle,
                                        ButtonText = item.ButtonText
                                    };
                                    await _dataContext.InsertAsync(hero);
                                }
                            }
                            break;

                        case SectionType.Review:
                            var reviewSection = new ReviewSectionEntity
                            {
                                PageId = newPageId,
                                SectionType = section.SectionType,
                                DisplayOrder = section.DisplayOrder,
                                IsVisible = section.IsVisible,
                                CssClasses = section.CssClasses,
                                CustomSettings = section.CustomSettings,
                                MaxReviews = section.ReviewSection.MaxReviews,
                                ShowRating = section.ReviewSection.ShowRating,
                                ShowDate = section.ReviewSection.ShowDate,
                                ShowImages = section.ReviewSection.ShowImages,
                                MinRating = section.ReviewSection.MinRating
                            };
                            var reviewSectionId = await _dataContext.InsertWithInt32IdentityAsync(reviewSection);
                            // Add new ReviewSections
                            if (section?.ReviewSection?.Reviews != null)
                            {
                                foreach (var rev in section.ReviewSection.Reviews)
                                {
                                    await _dataContext.InsertAsync(new ReviewContentEntity()
                                    {
                                        ReviewSectionId = reviewSectionId,
                                        ReviewId = rev.Id
                                    });
                                }
                            }
                            break;
                    }
                }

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

    public async Task<Response> UpdatePageAsync(PageCreateDTO page)
    {
        await using (var transaction = await _dataContext.BeginTransactionAsync())
        {
            try
            {
                if (!page.Id.HasValue) throw new Exception("Page Id is required");

                var existingPage = await _dataContext.Pages.FirstOrDefaultAsync(x => x.Id == page.Id.Value);
                if (existingPage == null) throw new Exception("Page not found");

                // Update SEO
                if (page.Seo != null)
                {
                    if (existingPage.SEOId.HasValue)
                    {
                        var seoEntity = await _dataContext.SEOs.FirstOrDefaultAsync(s => s.Id == existingPage.SEOId.Value);
                        if (seoEntity != null)
                        {
                            seoEntity.MetaTitle = page.Seo.MetaTitle;
                            seoEntity.MetaDescription = page.Seo.MetaDescription;
                            seoEntity.MetaKeywords = page.Seo.MetaKeywords;
                            await _dataContext.UpdateAsync(seoEntity);
                        }
                    }
                    else
                    {
                        var newSeo = new SEOEntity
                        {
                            MetaTitle = page.Seo.MetaTitle,
                            MetaDescription = page.Seo.MetaDescription,
                            MetaKeywords = page.Seo.MetaKeywords,
                        };
                        existingPage.SEOId = await _dataContext.InsertWithInt32IdentityAsync(newSeo);
                    }
                }

                // Update page properties
                existingPage.Slug = page.Slug;
                existingPage.IsPublished = page.IsPublished;
                existingPage.PageType = page.PageType;
                await _dataContext.UpdateAsync(existingPage);

                // Existing sections by type
                var existingBlogs = await _dataContext.BlogSections.Where(s => s.PageId == existingPage.Id).ToListAsync();
                var existingGrids = await _dataContext.GridSections.Where(s => s.PageId == existingPage.Id).ToListAsync();
                var existingCarousels = await _dataContext.CarouselSections.Where(s => s.PageId == existingPage.Id).ToListAsync();
                var existingReviews = await _dataContext.ReviewSections.Where(s => s.PageId == existingPage.Id).ToListAsync();

                // IDs to keep track
                var updatedBlogIds = new List<int>();
                var updatedGridIds = new List<int>();
                var updatedCarouselIds = new List<int>();
                var updatedReviewIds = new List<int>();

                // Process provided sections
                foreach (var section in page.Sections.OrderBy(s => s.DisplayOrder))
                {
                    switch (section.SectionType)
                    {
                        case SectionType.Blog:
                            if (section.Id.HasValue)
                            {
                                var blog = existingBlogs.FirstOrDefault(x => x.Id == section.Id.Value);
                                if (blog != null)
                                {
                                    // Update existing
                                    blog.DisplayOrder = section.DisplayOrder;
                                    blog.IsVisible = section.IsVisible;
                                    blog.CssClasses = section.CssClasses;
                                    blog.CustomSettings = section.CustomSettings;
                                    blog.Title = section.Blog.Title;
                                    blog.Content = section.Blog.Content;
                                    blog.AuthorName = section.Blog.AuthorName;
                                    blog.Tags = section.Blog.Tags;
                                    blog.ShowAuthor = section.Blog.ShowAuthor;
                                    blog.ShowDate = section.Blog.ShowDate;
                                    blog.ShowTags = section.Blog.ShowTags;
                                    blog.Excerpt = section.Blog.Excerpt;
                                    if (section.Blog.CoverImageFile != null)
                                    {
                                        var result = await _fileHandler.SaveFileAsync(section.Blog.CoverImageFile,DIRECTORY, SUB_DIRECTORY);
                                        if (result.Success)
                                            blog.CoverImageUrl = (string)result.Data;
                                    }
                                    await _dataContext.UpdateAsync(blog);
                                    updatedBlogIds.Add(blog.Id);
                                }
                            }
                            else
                            {
                                // Create new blog section
                                var newBlog = new BlogSectionEntity
                                {
                                    PageId = existingPage.Id,
                                    SectionType = section.SectionType,
                                    DisplayOrder = section.DisplayOrder,
                                    IsVisible = section.IsVisible,
                                    CssClasses = section.CssClasses,
                                    CustomSettings = section.CustomSettings,
                                    Title = section.Blog.Title,
                                    Content = section.Blog.Content,
                                    AuthorName = section.Blog.AuthorName,
                                    Tags = section.Blog.Tags,
                                    ShowAuthor = section.Blog.ShowAuthor,
                                    ShowDate = section.Blog.ShowDate,
                                    ShowTags = section.Blog.ShowTags,
                                    Excerpt = section.Blog.Excerpt
                                };
                                if (section.Blog.CoverImageFile != null)
                                {
                                    var result = await _fileHandler.SaveFileAsync(section.Blog.CoverImageFile,DIRECTORY, SUB_DIRECTORY );
                                    if (result.Success)
                                        newBlog.CoverImageUrl = (string)result.Data;
                                }
                                await _dataContext.InsertAsync(newBlog);
                            }
                            break;

                        case SectionType.Grid:
                            // Grid Already Exists (which will always be true since we don't currently support adding new)
                            if (section.Id.HasValue)
                            {
                                var grid = existingGrids.FirstOrDefault(x => x.Id == section.Id.Value);
                                if (grid != null)
                                {
                                    grid.DisplayOrder = section.DisplayOrder;
                                    grid.IsVisible = section.IsVisible;
                                    grid.CssClasses = section.CssClasses;
                                    grid.CustomSettings = section.CustomSettings;
                                    grid.GridTitle = section.Grid.GridTitle;
                                    grid.GridType = section.Grid.GridType;
                                    grid.MaxItems = section.Grid.MaxItems;
                                    grid.FilterCriteria = section.Grid.FilterCriteria;
                                    grid.ShowPagination = section.Grid.ShowPagination;
                                    await _dataContext.UpdateAsync(grid);
                                   
                                    // Delete all existing Grid Contents
                                    await _dataContext.GridContent
                                        .Where(m=>m.GridSectionId == grid.Id).DeleteAsync();
                                    
                                    // Now add each grid content present in dto Depending on the type (category/product)
                                    if (section?.Grid?.GridContents?.Categories != null)
                                    {
                                        foreach (var categoryGridContent in section?.Grid?.GridContents?.Categories)
                                        {
                                            await _dataContext.InsertAsync(new GridContentEntity()
                                                {
                                                    CategoryId = categoryGridContent.Id,
                                                    GridSectionId = grid.Id
                                                }
                                            );

                                        }
                                    }
                                    if (section?.Grid?.GridContents?.Products != null)
                                    {
                                        foreach (var productGridContent in section?.Grid?.GridContents?.Products)
                                        {
                                            await _dataContext.InsertAsync(new GridContentEntity()
                                                {
                                                    CategoryId = productGridContent.Id,
                                                    GridSectionId = grid.Id
                                                }
                                            );

                                        }
                                    }
                                    
                                    updatedGridIds.Add(grid.Id);
                                }
                            }
                            else
                            {
                                var newGrid = new GridSectionEntity
                                {
                                    PageId = existingPage.Id,
                                    SectionType = section.SectionType,
                                    DisplayOrder = section.DisplayOrder,
                                    IsVisible = section.IsVisible,
                                    CssClasses = section.CssClasses,
                                    CustomSettings = section.CustomSettings,
                                    GridTitle = section?.Grid?.GridTitle ?? "Grid title",
                                    GridType = section?.Grid?.GridType ?? GridType.Featured,
                                    MaxItems = section?.Grid?.MaxItems ?? 4,
                                    FilterCriteria = section?.Grid?.FilterCriteria,
                                    ShowPagination = section?.Grid?.ShowPagination ?? false,
                                };
                                await _dataContext.InsertAsync(newGrid);
                                
                                
                            }
                            break;

                        case SectionType.Carousel:
                            if (section.Id.HasValue)
                            {
                                var carousel = existingCarousels.FirstOrDefault(x => x.Id == section.Id.Value);
                                if (carousel != null)
                                {
                                    carousel.DisplayOrder = section.DisplayOrder;
                                    carousel.IsVisible = section.IsVisible;
                                    carousel.CssClasses = section.CssClasses;
                                    carousel.CustomSettings = section.CustomSettings;
                                    carousel.AutoPlay = section.Carousel.AutoPlay;
                                    carousel.AutoPlayInterval = section.Carousel.AutoPlayInterval;
                                    carousel.ShowDots = section.Carousel.ShowDots;
                                    carousel.ShowArrows = section.Carousel.ShowArrows;
                                    carousel.Height = section.Carousel.Height;
                                    await _dataContext.UpdateAsync(carousel);
                                    updatedCarouselIds.Add(carousel.Id);

                                    // Update hero items: delete old and re-add
                                    var existingHeroes = await _dataContext.HeroCarousels.Where(h => h.CarouselSectionId == carousel.Id).ToListAsync();
                                    foreach (var hero in existingHeroes)
                                        await _dataContext.DeleteAsync(hero);
                                    if (section?.Carousel?.Items != null)
                                    {
                                        foreach (var item in section.Carousel.Items)
                                        {
                                            var hero = new HeroCarouselEntity
                                            {
                                                CarouselSectionId = carousel.Id,
                                                ImageUrl = item.ImageUrl,
                                                Title = item.Title,
                                                Subtitle = item.Subtitle,
                                                ButtonText = item.ButtonText
                                            };
                                            await _dataContext.InsertAsync(hero);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                var newCarousel = new CarouselSectionEntity
                                {
                                    PageId = existingPage.Id,
                                    SectionType = section.SectionType,
                                    DisplayOrder = section.DisplayOrder,
                                    IsVisible = section.IsVisible,
                                    CssClasses = section.CssClasses,
                                    CustomSettings = section.CustomSettings,
                                    AutoPlay = section.Carousel.AutoPlay,
                                    AutoPlayInterval = section.Carousel.AutoPlayInterval,
                                    ShowDots = section.Carousel.ShowDots,
                                    ShowArrows = section.Carousel.ShowArrows,
                                    Height = section.Carousel.Height
                                };
                                var newCarouselId = await _dataContext.InsertWithInt32IdentityAsync(newCarousel);
                                if (section?.Carousel?.Items != null)
                                {
                                    foreach (var item in section.Carousel.Items)
                                    {
                                        var hero = new HeroCarouselEntity
                                        {
                                            CarouselSectionId = newCarouselId,
                                            ImageUrl = item.ImageUrl,
                                            Title = item.Title,
                                            Subtitle = item.Subtitle,
                                            ButtonText = item.ButtonText
                                        };
                                        await _dataContext.InsertAsync(hero);
                                    }
                                }
                            }
                            break;

                        case SectionType.Review:
                            if (section.Id.HasValue)
                            {
                                var review = existingReviews.FirstOrDefault(x => x.Id == section.Id.Value);
                                if (review != null)
                                {
                                    review.DisplayOrder = section.DisplayOrder;
                                    review.IsVisible = section.IsVisible;
                                    review.CssClasses = section.CssClasses;
                                    review.CustomSettings = section.CustomSettings;
                                    review.MaxReviews = section.ReviewSection.MaxReviews;
                                    review.ShowRating = section.ReviewSection.ShowRating;
                                    review.ShowDate = section.ReviewSection.ShowDate;
                                    review.ShowImages = section.ReviewSection.ShowImages;
                                    review.MinRating = section.ReviewSection.MinRating;
                                    await _dataContext.UpdateAsync(review);
                                    
                                    // Delete existing review sections
                                    await _dataContext.ReviewContents
                                        .Where(m=>m.ReviewSectionId == review.Id).DeleteAsync();
                                    
                                    // Add new ReviewSections
                                    if (section?.ReviewSection?.Reviews != null)
                                    {
                                        foreach (var rev in section.ReviewSection.Reviews)
                                        {
                                            await _dataContext.InsertAsync(new ReviewContentEntity()
                                            {
                                                ReviewSectionId = review.Id,
                                                ReviewId = rev.Id
                                            });
                                        }
                                    }
                                    
                                    updatedReviewIds.Add(review.Id);
                                }
                            }
                            else
                            {
                                var newReview = new ReviewSectionEntity
                                {
                                    PageId = existingPage.Id,
                                    SectionType = section.SectionType,
                                    DisplayOrder = section.DisplayOrder,
                                    IsVisible = section.IsVisible,
                                    CssClasses = section.CssClasses,
                                    CustomSettings = section.CustomSettings,
                                    MaxReviews = section.ReviewSection.MaxReviews,
                                    ShowRating = section.ReviewSection.ShowRating,
                                    ShowDate = section.ReviewSection.ShowDate,
                                    ShowImages = section.ReviewSection.ShowImages,
                                    MinRating = section.ReviewSection.MinRating
                                };
                                await _dataContext.InsertAsync(newReview);
                            }
                            break;
                    }
                }

                // Delete removed sections
                foreach (var blog in existingBlogs)
                {
                    if (!updatedBlogIds.Contains(blog.Id))
                    {
                        await _dataContext.DeleteAsync(blog);
                    }
                }
                foreach (var grid in existingGrids)
                {
                    if (!updatedGridIds.Contains(grid.Id))
                    {
                        await _dataContext.DeleteAsync(grid);
                    }
                }
                foreach (var carousel in existingCarousels)
                {
                    if (!updatedCarouselIds.Contains(carousel.Id))
                    {
                        // delete hero items first
                        var heroes = await _dataContext.HeroCarousels.Where(h => h.CarouselSectionId == carousel.Id).ToListAsync();
                        foreach (var hero in heroes)
                            await _dataContext.DeleteAsync(hero);
                        await _dataContext.DeleteAsync(carousel);
                    }
                }
                foreach (var review in existingReviews)
                {
                    if (!updatedReviewIds.Contains(review.Id))
                    {
                        await _dataContext.DeleteAsync(review);
                    }
                }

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
            if (page == null) throw new Exception("Page not found");

            // Delete sections and their related items
            var blogSections = await _dataContext.BlogSections.Where(s => s.PageId == id).ToListAsync();
            foreach (var s in blogSections)
                await _dataContext.DeleteAsync(s);

            var gridSections = await _dataContext.GridSections.Where(s => s.PageId == id).ToListAsync();
            foreach (var s in gridSections)
                await _dataContext.DeleteAsync(s);

            var carouselSections = await _dataContext.CarouselSections.Where(s => s.PageId == id).ToListAsync();
            foreach (var s in carouselSections)
            {
                // delete hero items
                var heroes = await _dataContext.HeroCarousels.Where(h => h.CarouselSectionId == s.Id).ToListAsync();
                foreach (var h in heroes)
                    await _dataContext.DeleteAsync(h);
                await _dataContext.DeleteAsync(s);
            }

            var reviewSections = await _dataContext.ReviewSections.Where(s => s.PageId == id).ToListAsync();
            foreach (var s in reviewSections)
                await _dataContext.DeleteAsync(s);

            // Delete SEO if exists
            if (page.SEOId.HasValue)
            {
                var seo = await _dataContext.SEOs.FirstOrDefaultAsync(s => s.Id == page.SEOId.Value);
                if (seo != null)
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

    public Task<bool> SlugExistsAsync(string slug, PageType type, int? excludeId = null)
    {
        throw new NotImplementedException();
    }

    public Task<Response> SetPublishedStatusAsync(int id, bool status)
    {
        throw new NotImplementedException();
    }

    public async Task<Response> AddSectionAsync(int pageId, SectionCreateDTO section)
    {
        try
        {
            var page = await _dataContext.Pages.FirstOrDefaultAsync(x => x.Id == pageId);
            if (page == null) throw new Exception("Page not found");

            switch (section.SectionType)
            {
                case SectionType.Blog:
                    var blogSection = new BlogSectionEntity
                    {
                        PageId = pageId,
                        SectionType = section.SectionType,
                        DisplayOrder = section.DisplayOrder,
                        IsVisible = section.IsVisible,
                        CssClasses = section.CssClasses,
                        CustomSettings = section.CustomSettings,
                        Title = section.Blog.Title,
                        Content = section.Blog.Content,
                        AuthorName = section.Blog.AuthorName,
                        Tags = section.Blog.Tags,
                        ShowAuthor = section.Blog.ShowAuthor,
                        ShowDate = section.Blog.ShowDate,
                        ShowTags = section.Blog.ShowTags,
                        Excerpt = section.Blog.Excerpt
                    };
                    if (section.Blog.CoverImageFile != null)
                    {
                        var result = await _fileHandler.SaveFileAsync(section.Blog.CoverImageFile, DIRECTORY, SUB_DIRECTORY );
                        if (result.Success)
                            blogSection.CoverImageUrl = (string)result.Data;
                    }
                    await _dataContext.InsertAsync(blogSection);
                    break;

                case SectionType.Grid:
                    var gridSection = new GridSectionEntity
                    {
                        PageId = pageId,
                        SectionType = section.SectionType,
                        DisplayOrder = section.DisplayOrder,
                        IsVisible = section.IsVisible,
                        CssClasses = section.CssClasses,
                        CustomSettings = section.CustomSettings,
                        GridTitle = section.Grid.GridTitle,
                        GridType = section.Grid.GridType,
                        MaxItems = section.Grid.MaxItems,
                        FilterCriteria = section.Grid.FilterCriteria,
                        ShowPagination = section.Grid.ShowPagination
                    };
                    await _dataContext.InsertAsync(gridSection);
                    break;

                case SectionType.Carousel:
                    var carouselSection = new CarouselSectionEntity
                    {
                        PageId = pageId,
                        SectionType = section.SectionType,
                        DisplayOrder = section.DisplayOrder,
                        IsVisible = section.IsVisible,
                        CssClasses = section.CssClasses,
                        CustomSettings = section.CustomSettings,
                        AutoPlay = section.Carousel.AutoPlay,
                        AutoPlayInterval = section.Carousel.AutoPlayInterval,
                        ShowDots = section.Carousel.ShowDots,
                        ShowArrows = section.Carousel.ShowArrows,
                        Height = section.Carousel.Height
                    };
                    var carouselId = await _dataContext.InsertWithInt32IdentityAsync(carouselSection);
                    if (section?.Carousel?.Items != null)
                    {
                        foreach (var item in section.Carousel.Items)
                        {
                            var hero = new HeroCarouselEntity
                            {
                                CarouselSectionId = carouselId,
                                ImageUrl = item.ImageUrl,
                                Title = item.Title,
                                Subtitle = item.Subtitle,
                                ButtonText = item.ButtonText
                            };
                            await _dataContext.InsertAsync(hero);
                        }
                    }
                    break;

                case SectionType.Review:
                    var reviewSection = new ReviewSectionEntity
                    {
                        PageId = pageId,
                        SectionType = section.SectionType,
                        DisplayOrder = section.DisplayOrder,
                        IsVisible = section.IsVisible,
                        CssClasses = section.CssClasses,
                        CustomSettings = section.CustomSettings,
                        MaxReviews = section.ReviewSection.MaxReviews,
                        ShowRating = section.ReviewSection.ShowRating,
                        ShowDate = section.ReviewSection.ShowDate,
                        ShowImages = section.ReviewSection.ShowImages,
                        MinRating = section.ReviewSection.MinRating
                    };
                    await _dataContext.InsertAsync(reviewSection);
                    break;
            }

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

    public async Task<Response> ReorderSectionsV2Async(int pageId, List<SectionOrderDTO> sections)
    {
        try
        {
            // Group sections by type to handle duplicates across different tables
            var carouselSections = sections.Where(s => s.SectionType == SectionType.Carousel).ToDictionary(s => s.SectionId, s => s.DisplayOrder);
            var gridSections = sections.Where(s => s.SectionType == SectionType.Grid).ToDictionary(s => s.SectionId, s => s.DisplayOrder);
            var blogSections = sections.Where(s => s.SectionType == SectionType.Blog).ToDictionary(s => s.SectionId, s => s.DisplayOrder);
            var reviewSections = sections.Where(s => s.SectionType == SectionType.Review).ToDictionary(s => s.SectionId, s => s.DisplayOrder);
            
            // Update all section types
            await UpdateCarouselSections(pageId, carouselSections);
            await UpdateGridSections(pageId, gridSections);
            await UpdateBlogSections(pageId, blogSections);
            await UpdateReviewSections(pageId, reviewSections);

            _response.Success = true;
            return _response;
        }
        catch (Exception ex)
        {
            _response.Success = false;
            _response.Error = ex.Message;
            await _logger.LogAsync("ReorderSectionsV2Async failed: " + ex.Message);
            return _response;
        }
    }

    private async Task UpdateCarouselSections(int pageId, Dictionary<int, int> displayOrderMap)
    {
        var sectionsToUpdate = await _dataContext.CarouselSections
            .Where(x => x.PageId == pageId && displayOrderMap.Keys.Contains(x.Id))
            .ToListAsync();

        foreach (var section in sectionsToUpdate)
        {
            section.DisplayOrder = displayOrderMap[section.Id];
            await _dataContext.UpdateAsync(section);
        }
    }

    private async Task UpdateGridSections(int pageId, Dictionary<int, int> displayOrderMap)
    {
        var sectionsToUpdate = await _dataContext.GridSections
            .Where(x => x.PageId == pageId && displayOrderMap.Keys.Contains(x.Id))
            .ToListAsync();

        foreach (var section in sectionsToUpdate)
        {
            section.DisplayOrder = displayOrderMap[section.Id];
            await _dataContext.UpdateAsync(section);
        }
    }

    private async Task UpdateBlogSections(int pageId, Dictionary<int, int> displayOrderMap)
    {
        var sectionsToUpdate = await _dataContext.BlogSections
            .Where(x => x.PageId == pageId && displayOrderMap.Keys.Contains(x.Id))
            .ToListAsync();

        foreach (var section in sectionsToUpdate)
        {
            section.DisplayOrder = displayOrderMap[section.Id];
            await _dataContext.UpdateAsync(section);
        }
    }

    private async Task UpdateReviewSections(int pageId, Dictionary<int, int> displayOrderMap)
    {
        var sectionsToUpdate = await _dataContext.ReviewSections
            .Where(x => x.PageId == pageId && displayOrderMap.Keys.Contains(x.Id))
            .ToListAsync();

        foreach (var section in sectionsToUpdate)
        {
            section.DisplayOrder = displayOrderMap[section.Id];
            await _dataContext.UpdateAsync(section);
        }
    }


    public async Task<Response> UpdateSectionAsync(int sectionId, SectionCreateDTO section)
    {
        try
        {
            switch (section.SectionType)
            {
                case SectionType.Blog:
                    var blogSection = await _dataContext.BlogSections.FirstOrDefaultAsync(s => s.Id == sectionId);
                    if (blogSection == null) throw new Exception("Blog section not found");
                    blogSection.DisplayOrder = section.DisplayOrder;
                    blogSection.IsVisible = section.IsVisible;
                    blogSection.CssClasses = section.CssClasses;
                    blogSection.CustomSettings = section.CustomSettings;
                    blogSection.Title = section.Blog.Title;
                    blogSection.Content = section.Blog.Content;
                    blogSection.AuthorName = section.Blog.AuthorName;
                    blogSection.Tags = section.Blog.Tags;
                    blogSection.ShowAuthor = section.Blog.ShowAuthor;
                    blogSection.ShowDate = section.Blog.ShowDate;
                    blogSection.ShowTags = section.Blog.ShowTags;
                    blogSection.Excerpt = section.Blog.Excerpt;
                    if (section.Blog.CoverImageFile != null)
                    {
                        var result = await _fileHandler.SaveFileAsync(section.Blog.CoverImageFile, DIRECTORY, SUB_DIRECTORY);
                        if (result.Success)
                            blogSection.CoverImageUrl = (string)result.Data;
                    }
                    await _dataContext.UpdateAsync(blogSection);
                    break;

                case SectionType.Grid:
                    var gridSection = await _dataContext.GridSections.FirstOrDefaultAsync(s => s.Id == sectionId);
                    if (gridSection == null) throw new Exception("Grid section not found");
                    gridSection.DisplayOrder = section.DisplayOrder;
                    gridSection.IsVisible = section.IsVisible;
                    gridSection.CssClasses = section.CssClasses;
                    gridSection.CustomSettings = section.CustomSettings;
                    gridSection.GridTitle = section?.Grid?.GridTitle;
                    gridSection.GridType = section?.Grid?.GridType ?? GridType.Featured;
                    gridSection.MaxItems = section?.Grid?.MaxItems ?? 8;
                    gridSection.FilterCriteria = section?.Grid?.FilterCriteria;
                    gridSection.ShowPagination = section?.Grid?.ShowPagination ?? false;
                    await _dataContext.UpdateAsync(gridSection);
                    // Remove all existing content
                        await _dataContext.GridContent
                            .Where(gc => gc.GridSectionId == section.Id)
                            .DeleteAsync();

                    // Combine product and category items into a single content list
                    var combinedContent = new List<GridContentEntity>();

                    if (section?.Grid.GridContents.Products != null)
                    {
                        combinedContent.AddRange(section.Grid.GridContents.Products.Select(pid => new GridContentEntity
                        {
                            ProductId = pid.Id,
                            GridSectionId = gridSection.Id
                        }));
                    }

                    if (section?.Grid.GridContents.Categories != null)
                    {
                        combinedContent.AddRange(section.Grid.GridContents.Categories.Select(pid => new GridContentEntity
                        {
                            CategoryId = pid.Id,
                            GridSectionId = sectionId
                        }));
                    }

                    if (combinedContent.Any())
                        await _dataContext.BulkCopyAsync(combinedContent);
                    
                    break;

                case SectionType.Carousel:
                    var carouselSection = await _dataContext.CarouselSections.FirstOrDefaultAsync(s => s.Id == sectionId);
                    if (carouselSection == null) throw new Exception("Carousel section not found");
                    
                    carouselSection.DisplayOrder = section.DisplayOrder;
                    carouselSection.IsVisible = section.IsVisible;
                    carouselSection.CssClasses = section.CssClasses;
                    carouselSection.CustomSettings = section.CustomSettings;
                    carouselSection.AutoPlay = section.Carousel.AutoPlay;
                    carouselSection.AutoPlayInterval = section.Carousel.AutoPlayInterval;
                    carouselSection.ShowDots = section.Carousel.ShowDots;
                    carouselSection.ShowArrows = section.Carousel.ShowArrows;
                    carouselSection.Height = section.Carousel.Height;
                    await _dataContext.UpdateAsync(carouselSection);
                    
                    // Smart merge strategy for carousel items
                    var existingHeroes = await _dataContext.HeroCarousels.Where(h => h.CarouselSectionId == sectionId).ToListAsync();
                    var incomingItems = section?.Carousel?.Items ?? new List<HeroCarouselDTO>();
                    
                    // REMOVAL HANDLING: Find items that exist in DB but not in incoming request
                    var incomingIds = incomingItems.Where(i => i.Id.HasValue).Select(i => i.Id.Value).ToList();
                    var heroesToDelete = existingHeroes.Where(h =>  h.Id != null && !incomingIds.Contains(h.Id.Value)).ToList();
                    
                    // Delete removed items and their images (this handles your removal case)
                    foreach (var hero in heroesToDelete)
                    {
                        if (!string.IsNullOrEmpty(hero.ImageUrl))
                        {
                            _fileHandler.DeleteFile(hero.ImageUrl); // Clean up image file
                        }
                        await _dataContext.DeleteAsync(hero); // Remove from database
                    }
                    
                    // Process incoming items
                    foreach (var item in incomingItems)
                    {
                        if (item.Id.HasValue) // Update existing
                        {
                            var existingHero = existingHeroes.FirstOrDefault(h => h.Id == item.Id.Value);
                            if (existingHero != null)
                            {
                                // Update properties
                                existingHero.Title = item.Title;
                                existingHero.Subtitle = item.Subtitle;
                                existingHero.ButtonText = item.ButtonText;
                                existingHero.ButtonUrl = item.ButtonUrl;
                                
                                // Handle image update only if new file provided
                                if (item.ImageFile != null)
                                {
                                    // Delete old image if exists
                                    if (!string.IsNullOrEmpty(existingHero.ImageUrl))
                                    {
                                        _fileHandler.DeleteFile(existingHero.ImageUrl);
                                    }
                                    
                                    // Save new image
                                    var result = await _fileHandler.SaveFileAsync(item.ImageFile, DIRECTORY, SUB_DIRECTORY);
                                    if (result.Success)
                                    {
                                        existingHero.ImageUrl = (string)result.Data;
                                    }
                                }
                                // If no new file, keep existing ImageUrl (preserve existing image)
                                
                                await _dataContext.UpdateAsync(existingHero);
                            }
                        }
                        else // Create new
                        {
                            var hero = new HeroCarouselEntity
                            {
                                CarouselSectionId = sectionId,
                                ImageUrl = item.ImageUrl,
                                Title = item.Title,
                                Subtitle = item.Subtitle,
                                ButtonText = item.ButtonText,
                                ButtonUrl = item.ButtonUrl
                            };
                            
                            if (item.ImageFile != null)
                            {
                                var result = await _fileHandler.SaveFileAsync(item.ImageFile, DIRECTORY, SUB_DIRECTORY);
                                if (result.Success)
                                {
                                    hero.ImageUrl = (string)result.Data;
                                }
                            }
                            
                            await _dataContext.InsertAsync(hero);
                        }
                    }
                    break;

                case SectionType.Review:
                    var reviewSection = await _dataContext.ReviewSections.FirstOrDefaultAsync(s => s.Id == sectionId);
                    if (reviewSection == null) throw new Exception("Review section not found");
                    reviewSection.DisplayOrder = section.DisplayOrder;
                    reviewSection.IsVisible = section.IsVisible;
                    reviewSection.CssClasses = section.CssClasses;
                    reviewSection.CustomSettings = section.CustomSettings;
                    reviewSection.MaxReviews = section.ReviewSection.MaxReviews;
                    reviewSection.ShowRating = section.ReviewSection.ShowRating;
                    reviewSection.ShowDate = section.ReviewSection.ShowDate;
                    reviewSection.ShowImages = section.ReviewSection.ShowImages;
                    reviewSection.MinRating = section.ReviewSection.MinRating;
                    await _dataContext.UpdateAsync(reviewSection);
                    
                    // Delete all exisitng review contents 
                    await _dataContext.ReviewContents
                        .Where(m=>m.ReviewSectionId == reviewSection.Id).DeleteAsync();
                    
                    // Then add each review content present in the dto
                    if(section?.ReviewSection?.Reviews != null)
                    {
                        foreach (var rev in section?.ReviewSection?.Reviews)
                        {
                            await _dataContext.InsertAsync(new ReviewContentEntity()
                            {
                                ReviewId = rev.Id,
                                ReviewSectionId =  reviewSection.Id
                            });
                        }
                    }
                    
                    break;
            }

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

    public async Task<Response> DeleteSectionAsync(int sectionId)
    {
        try
        {
            // Try Blog
            var blog = await _dataContext.BlogSections.FirstOrDefaultAsync(s => s.Id == sectionId);
            if (blog != null)
            {
                await _dataContext.DeleteAsync(blog);
                return _response;
            }
            // Try Grid
            var grid = await _dataContext.GridSections.FirstOrDefaultAsync(s => s.Id == sectionId);
            if (grid != null)
            {
                await _dataContext.DeleteAsync(grid);
                return _response;
            }
            // Try Carousel
            var carousel = await _dataContext.CarouselSections.FirstOrDefaultAsync(s => s.Id == sectionId);
            if (carousel != null)
            {
                var heroes = await _dataContext.HeroCarousels.Where(h => h.CarouselSectionId == sectionId).ToListAsync();
                foreach (var hero in heroes)
                    await _dataContext.DeleteAsync(hero);
                await _dataContext.DeleteAsync(carousel);
                return _response;
            }
            // Try Review
            var review = await _dataContext.ReviewSections.FirstOrDefaultAsync(s => s.Id == sectionId);
            if (review != null)
            {
                await _dataContext.DeleteAsync(review);
                return _response;
            }

            throw new Exception("Section not found");
        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.Message);
            _response.Success = false;
            _response.Error = ex.Message;
            return _response;
        }
    }

    public async Task<Response> ReorderSectionsAsync(int pageId, List<int> orderedSectionIds)
    {
        try
        {
            for (int i = 0; i < orderedSectionIds.Count; i++)
            {
                int id = orderedSectionIds[i];
                // Try each type
                var blog = await _dataContext.BlogSections.FirstOrDefaultAsync(s => s.Id == id && s.PageId == pageId);
                if (blog != null)
                {
                    blog.DisplayOrder = i;
                    await _dataContext.UpdateAsync(blog);
                    continue;
                }
                var grid = await _dataContext.GridSections.FirstOrDefaultAsync(s => s.Id == id && s.PageId == pageId);
                if (grid != null)
                {
                    grid.DisplayOrder = i;
                    await _dataContext.UpdateAsync(grid);
                    continue;
                }
                var carousel = await _dataContext.CarouselSections.FirstOrDefaultAsync(s => s.Id == id && s.PageId == pageId);
                if (carousel != null)
                {
                    carousel.DisplayOrder = i;
                    await _dataContext.UpdateAsync(carousel);
                    continue;
                }
                var review = await _dataContext.ReviewSections.FirstOrDefaultAsync(s => s.Id == id && s.PageId == pageId);
                if (review != null)
                {
                    review.DisplayOrder = i;
                    await _dataContext.UpdateAsync(review);
                    continue;
                }
            }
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

public async Task SeedDefaultPagesAsync()
{
    using(var transaction = _dataContext.BeginTransaction())
    {
        
        try
        {
            if (await _dataContext.Pages.AnyAsync(p => p.PageType == PageType.HomePage)) return;

            //var settings = await _dataContext.StoreSettings.FirstOrDefaultAsync();
            var settings = await _appSettings.GetGeneralSettingsAsync();
            if (settings == null) throw new InvalidOperationException("Store settings not found.");

            await SeedHomePageAsync(settings);
            await SeedStaticPageAsync("about-us", "About Us", "<p>We are a modern e-commerce platform committed to quality and service.</p>");
            await SeedStaticPageAsync("terms-and-conditions", "Terms and Conditions", "<p>Please read these terms and conditions carefully before using our platform.</p>");
            await transaction.CommitAsync();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            await _logger.LogAsync("SeedDefaultPagesAsync failed: " + ex.Message);
            throw;
        }
    }
}

private async Task SeedHomePageAsync(StoreSettingsEntity settings)
{
    var seoId = await _dataContext.InsertWithInt32IdentityAsync(new SEOEntity
    {
        MetaTitle = "Welcome to " + settings.SiteName,
        MetaDescription = "",
        MetaKeywords = "",
        CanonicalUrl = ""
    });

    var homePage = new PageEntity
    {
        Slug = "home",
        IsPublished = true,
        PageType = PageType.HomePage,
        SEOId = seoId
    };
    var homePageId = await _dataContext.InsertWithInt32IdentityAsync(homePage);

    await SeedCarouselSectionAsync(homePageId, 0);
    await SeedProductGridSectionAsync(homePageId, "Featured Products", GridType.Featured, 1);
    await SeedProductGridSectionAsync(homePageId, "New Arrivals", GridType.Latest, 2);
    await SeedCategoryGridSectionAsync(homePageId, 3);
    await SeedReviewSectionAsync(homePageId, 4);
}

private async Task SeedCarouselSectionAsync(int pageId, int displayOrder)
{
    var carouselSection = new CarouselSectionEntity
    {
        PageId = pageId,
        SectionType = SectionType.Carousel,
        DisplayOrder = displayOrder,
        IsVisible = true,
        CssClasses = "",
        AutoPlay = true,
        AutoPlayInterval = 4000,
        ShowArrows = true,
        ShowDots = true,
        Height = 480
    };
    var carouselId = await _dataContext.InsertWithInt32IdentityAsync(carouselSection);

    var heroImages = new[]
    {
        new HeroCarouselEntity { CarouselSectionId = carouselId, ImageUrl = $"/{SUB_DIRECTORY}/slide1.jpg", Title = "Welcome", Subtitle = "To our store", ButtonText = "Shop Now", ButtonUrl = "/products" },
        new HeroCarouselEntity { CarouselSectionId = carouselId, ImageUrl = $"/{SUB_DIRECTORY}/slide2.jpg", Title = "New Arrivals", Subtitle = "Check them out", ButtonText = "Explore", ButtonUrl = "/products" }
    };
    await _dataContext.BulkCopyAsync(heroImages);
}

private async Task SeedProductGridSectionAsync(int pageId, string title, GridType type, int displayOrder)
{
    var products = await _dataContext.Products
        .OrderByDescending(p => p.Id)
        .Take(8)
        .ToListAsync();

    var section = new GridSectionEntity
    {
        PageId = pageId,
        SectionType = SectionType.Grid,
        DisplayOrder = displayOrder,
        IsVisible = true,
        GridTitle = title,
        GridType = type,
        MaxItems = 8,
        ShowPagination = false,
        CssClasses = "",
        CustomSettings = null
    };
    var sectionId = await _dataContext.InsertWithInt32IdentityAsync(section);

    var contentList = products.Select(p => new GridContentEntity
    {
        ProductId = p.Id,
        GridSectionId = sectionId
    }).ToList();

    await _dataContext.BulkCopyAsync(contentList);
}

private async Task SeedCategoryGridSectionAsync(int pageId, int displayOrder)
{
    var categories = await _dataContext.Categories.Take(8).ToListAsync();
    var section = new GridSectionEntity
    {
        PageId = pageId,
        SectionType = SectionType.Grid,
        DisplayOrder = displayOrder,
        IsVisible = true,
        GridTitle = "Categories",
        GridType = GridType.Category,
        MaxItems = 8,
        ShowPagination = false,
        CssClasses = "",
        CustomSettings = null
    };
    var sectionId = await _dataContext.InsertWithInt32IdentityAsync(section);

    var contentList = categories.Select(c => new GridContentEntity
    {
        CategoryId = c.Id,
        GridSectionId = sectionId
    }).ToList();

    await _dataContext.BulkCopyAsync(contentList);
}

private async Task SeedReviewSectionAsync(int pageId, int displayOrder)
{
    var reviews = await _dataContext.Reviews.Take(5).ToListAsync();
    var section = new ReviewSectionEntity
    {
        PageId = pageId,
        SectionType = SectionType.Review,
        DisplayOrder = displayOrder,
        IsVisible = true,
        MaxReviews = 5,
        ShowRating = true,
        ShowDate = true,
        ShowImages = true,
        CssClasses = "",
        CustomSettings = null
    };
    var sectionId = await _dataContext.InsertWithInt32IdentityAsync(section);

    var reviewContent = reviews.Select(r => new ReviewContentEntity
    {
        ReviewId = r.Id,
        ReviewSectionId = sectionId
    }).ToList();

    await _dataContext.BulkCopyAsync(reviewContent);
}

private async Task SeedStaticPageAsync(string slug, string title, string htmlContent)
{
    if (await _dataContext.Pages.AnyAsync(p => p.Slug == slug)) return;

    var seoId = await _dataContext.InsertWithInt32IdentityAsync(new SEOEntity
    {
        MetaTitle = title,
        MetaDescription = string.Empty,
        MetaKeywords = string.Empty,
        CanonicalUrl = string.Empty
    });

    var page = new PageEntity
    {
        Slug = slug,
        IsPublished = true,
        PageType = PageType.StaticPage,
        SEOId = seoId
    };
    var pageId = await _dataContext.InsertWithInt32IdentityAsync(page);

    var section = new BlogSectionEntity
    {
        PageId = pageId,
        SectionType = SectionType.Blog,
        DisplayOrder = 0,
        IsVisible = true,
        Title = title,
        Content = htmlContent,
        ShowAuthor = false,
        ShowDate = false,
        ShowTags = false
    };
    await _dataContext.InsertAsync(section);
}

  
   public async Task<Response> UpdatePageAsync(PageUpdateDTO dto, List<IFormFile> files = null)
      { 
          using var transaction = await _dataContext.BeginTransactionAsync();
          try
          {
              
              // Update page entity
              var page = await _dataContext.Pages.FirstOrDefaultAsync(p => p.Id == dto.Id);
              if (page == null)
              {
                  _response.Success = false;
                  _response.Error = "Page not found";
                  return _response;
              }

  
              page.Slug = dto.Slug;
              page.IsPublished = dto.IsPublished;
              page.PageType = dto.PageType;
  
              // Update SEO if provided
              if (dto.Seo != null)
              {
                  if (page.SEOId.HasValue)
                  {
                      var seo = await _dataContext.SEOs.FirstOrDefaultAsync(s => s.Id == page.SEOId);
                      if (seo != null)
                      {
                          seo.MetaTitle = dto.Seo.MetaTitle;
                          seo.MetaDescription = dto.Seo?.MetaDescription ?? "Meta description";
                          seo.MetaKeywords = dto.Seo?.MetaKeywords ?? "Meta keywords";
                          seo.CanonicalUrl = dto.Seo?.CanonicalUrl ?? "Canonical Url";
                          await _dataContext.UpdateAsync(seo);
                      }
                  }
                  else
                  {
                      var newSeo = new SEOEntity
                      {
                          MetaTitle = dto.Seo.MetaTitle,
                          MetaDescription = dto.Seo.MetaDescription,
                          MetaKeywords = dto.Seo.MetaKeywords,
                          CanonicalUrl = dto.Seo.CanonicalUrl
                      };
                      var seoId = await _dataContext.InsertWithInt32IdentityAsync(newSeo);
                      page.SEOId = seoId;
                  }
              }
  
              await _dataContext.UpdateAsync(page);
  
              // Get existing sections for cleanup
              var existingCarouselSections = await _dataContext.CarouselSections
                  .Where(s => s.PageId == dto.Id)
                  .ToListAsync();
              var existingGridSections = await _dataContext.GridSections
                  .Where(s => s.PageId == dto.Id)
                  .ToListAsync();
              var existingBlogSections = await _dataContext.BlogSections
                  .Where(s => s.PageId == dto.Id)
                  .ToListAsync();
              var existingReviewSections = await _dataContext.ReviewSections
                  .Where(s => s.PageId == dto.Id)
                  .ToListAsync();
  
              var existingSectionIds = dto.Sections
                  .Where(s => s.Id.HasValue)
                  .Select(s => s.Id.Value)
                  .ToList();
  
              // Delete sections that are no longer in the update
              
              var carouselSectionsToDelete = existingCarouselSections
                  .Where(s => !existingSectionIds.Contains(s.Id))
                  .ToList();
              
              var gridSectionsToDelete = existingGridSections
                  .Where(s => !existingSectionIds.Contains(s.Id))
                  .ToList();
              
              var blogSectionsToDelete = existingBlogSections
                  .Where(s => !existingSectionIds.Contains(s.Id))
                  .ToList();
              
              var reviewSectionsToDelete = existingReviewSections
                  .Where(s => !existingSectionIds.Contains(s.Id))
                  .ToList();
  
              foreach (var section in carouselSectionsToDelete)
              {
                  await DeleteCarouselSectionAsync(section.Id);
              }
              foreach (var section in gridSectionsToDelete)
              {
                  await DeleteGridSectionAsync(section.Id);
              }
              foreach (var section in blogSectionsToDelete)
              {
                  await _dataContext.DeleteAsync(section);
              }
              foreach (var section in reviewSectionsToDelete)
              {
                  // Before deleting review section, delete review content assossiated with that rev section
                  await _dataContext
                      .ReviewContents.Where(m => m.ReviewSectionId == section.Id).DeleteAsync();
                  
                  // then delete the actual review section
                  await _dataContext.DeleteAsync(section);
              }
  
              // Process each section
              foreach (var sectionDto in dto.Sections)
              {
                  if (sectionDto.Id.HasValue)
                  {
                      await UpdateSectionAsync(sectionDto, files);
                  }
                  else
                  {
                      await CreateSectionAsync(dto.Id, sectionDto, files);
                  }
              }
  
              await transaction.CommitAsync();
              return _response;
          }
          catch (Exception ex)
          {
              await transaction.RollbackAsync();
              await _logger.LogAsync($"UpdatePageAsync failed: {ex.Message}");
              _response.Success = false;
              _response.Error = ex.Message;
              return _response;
          }
      }
  
      private async Task UpdateSectionAsync(SectionUpdateDTO dto, List<IFormFile> files)
      {
          switch (dto.SectionType)
          {
              case SectionType.Carousel:
                  await UpdateCarouselSectionAsync(dto, files);
                  break;
              case SectionType.Grid:
                  await UpdateGridSectionAsync(dto);
                  break;
              case SectionType.Blog:
                  await UpdateBlogSectionAsync(dto, files);
                  break;
              case SectionType.Review:
                  await UpdateReviewSectionAsync(dto);
                  break;
          }
      }
  
      private async Task UpdateCarouselSectionAsync(SectionUpdateDTO dto, List<IFormFile> files)
      {
          var section = await _dataContext.CarouselSections
              .FirstOrDefaultAsync(s => s.Id == dto.Id);
          
          if (section != null && dto.CarouselSection != null)
          {
              // Update carousel properties
              section.DisplayOrder = dto.DisplayOrder;
              section.IsVisible = dto.IsVisible;
              section.CssClasses = dto.CssClasses;
              section.CustomSettings = dto.CustomSettings;
              section.AutoPlay = dto.CarouselSection.AutoPlay;
              section.AutoPlayInterval = dto.CarouselSection.AutoPlayInterval;
              section.ShowDots = dto.CarouselSection.ShowDots;
              section.ShowArrows = dto.CarouselSection.ShowArrows;
              section.Height = dto.CarouselSection.Height;
  
              await _dataContext.UpdateAsync(section);
  
              // Update carousel items
              var existingItems = await _dataContext.HeroCarousels
                  .Where(h => h.CarouselSectionId == section.Id)
                  .ToListAsync();
  
              // Delete existing items
              if (existingItems.Any())
                  await _dataContext.DeleteAsync(existingItems);
  
              // Create new items
              var newItems = new List<HeroCarouselEntity>();
              foreach (var itemDto in dto.CarouselSection.Items)
              {
                  var imageUrl = itemDto.ImageUrl;
                  
                  // Handle new image upload
                  if (itemDto.ImageFile != null)
                  {
                      var res = await _fileHandler.SaveFileAsync(itemDto.ImageFile, DIRECTORY, SUB_DIRECTORY);
                      imageUrl = (string)res.Data;
                  }
  
                  newItems.Add(new HeroCarouselEntity
                  {
                      CarouselSectionId = section.Id,
                      ImageUrl = imageUrl,
                      Title = itemDto.Title,
                      Subtitle = itemDto.Subtitle,
                      ButtonText = itemDto.ButtonText,
                      ButtonUrl = itemDto.ButtonUrl
                  });
              }
  
              if (newItems.Any())
                  await _dataContext.BulkCopyAsync(newItems);
          }
      }
  
      private async Task UpdateGridSectionAsync(SectionUpdateDTO dto)
      {
          var section = await _dataContext.GridSections.FirstOrDefaultAsync(s => s.Id == dto.Id);

          if (section != null && dto.GridSection != null)
          {
              section.DisplayOrder = dto.DisplayOrder;
              section.IsVisible = dto.IsVisible;
              section.CssClasses = dto.CssClasses;
              section.CustomSettings = dto.CustomSettings;
              section.GridTitle = dto.GridSection.GridTitle;
              section.GridType = dto.GridSection.GridType;
              section.MaxItems = dto.GridSection.MaxItems;
              section.FilterCriteria = dto.GridSection.FilterCriteria;
              section.ShowPagination = dto.GridSection.ShowPagination;

              await _dataContext.UpdateAsync(section);

              // Remove all existing content
              var existingContent = await _dataContext.GridContent
                  .Where(gc => gc.GridSectionId == section.Id)
                  .ToListAsync();

              if (existingContent.Any())
                  await _dataContext.DeleteAsync(existingContent);

              // Combine product and category items into a single content list
              var combinedContent = new List<GridContentEntity>();

              if (dto.GridSection?.ProductIds != null)
              {
                  combinedContent.AddRange(dto.GridSection.ProductIds.Select(pid => new GridContentEntity
                  {
                      ProductId = pid,
                      GridSectionId = section.Id
                  }));
              }

              if (dto.GridSection?.CategoryIds != null)
              {
                  combinedContent.AddRange(dto.GridSection.CategoryIds.Select(cid => new GridContentEntity
                  {
                      CategoryId = cid,
                      GridSectionId = section.Id
                  }));
              }

              if (combinedContent.Any())
                  await _dataContext.BulkCopyAsync(combinedContent);
          }
      }

  
      private async Task UpdateBlogSectionAsync(SectionUpdateDTO dto, List<IFormFile> files)
      {
          var section = await _dataContext.BlogSections
              .FirstOrDefaultAsync(s => s.Id == dto.Id);
          
          if (section != null && dto.BlogSection != null)
          {
              section.DisplayOrder = dto.DisplayOrder;
              section.IsVisible = dto.IsVisible;
              section.CssClasses = dto.CssClasses;
              section.CustomSettings = dto.CustomSettings;
              section.Title = dto.BlogSection.Title;
              section.Excerpt = dto.BlogSection.Excerpt;
              section.Content = dto.BlogSection.Content;
              section.AuthorName = dto.BlogSection.AuthorName;
              section.PublishedDate = dto.BlogSection.PublishedDate;
              section.Tags = dto.BlogSection.Tags;
              section.ShowAuthor = dto.BlogSection.ShowAuthor;
              section.ShowDate = dto.BlogSection.ShowDate;
              section.ShowTags = dto.BlogSection.ShowTags;
  
              // Handle cover image upload
              if (dto.BlogSection.CoverImageFile != null)
              {
                  var res = await _fileHandler.SaveFileAsync(dto.BlogSection.CoverImageFile, DIRECTORY, SUB_DIRECTORY);
                  section.CoverImageUrl = (string)res.Data;
              }
              else if (!string.IsNullOrEmpty(dto.BlogSection.CoverImageUrl))
              {
                  section.CoverImageUrl = dto.BlogSection.CoverImageUrl;
              }
  
              await _dataContext.UpdateAsync(section);
              foreach (var img in files)
              {
                  await _fileHandler.SaveFileAsync(img, DIRECTORY, SUB_DIRECTORY);
              }
          }
      }
  
      private async Task UpdateReviewSectionAsync(SectionUpdateDTO dto)
      {
          var section = await _dataContext.ReviewSections
              .FirstOrDefaultAsync(s => s.Id == dto.Id);
          
          if (section != null && dto.ReviewSection != null)
          {
              section.DisplayOrder = dto.DisplayOrder;
              section.IsVisible = dto.IsVisible;
              section.CssClasses = dto.CssClasses;
              section.CustomSettings = dto.CustomSettings;
              section.MaxReviews = dto.ReviewSection.MaxReviews;
              section.ShowRating = dto.ReviewSection.ShowRating;
              section.ShowDate = dto.ReviewSection.ShowDate;
              section.ShowImages = dto.ReviewSection.ShowImages;
              section.MinRating = dto.ReviewSection.MinRating;
  
              await _dataContext.UpdateAsync(section);
              
              // Delete all review contents assosiated with this review section
              await _dataContext.ReviewContents
                  .Where(m=>m.ReviewSectionId == section.Id).DeleteAsync();
              
              // Then add each review content present in the dto
              if(dto?.ReviewSection?.Reviews != null)
              {
                  foreach (var rev in dto?.ReviewSection?.Reviews)
                  {
                      await _dataContext.InsertAsync(new ReviewContentEntity()
                      {
                          ReviewId = rev.Id,
                          ReviewSectionId =  section.Id
                      });
                  }
              }
              
              
          }
      }
  
      private async Task CreateSectionAsync(int pageId, SectionUpdateDTO dto, List<IFormFile> files)
      {
          switch (dto.SectionType)
          {
              case SectionType.Carousel:
                  await CreateCarouselSectionAsync(pageId, dto, files);
                  break;
              case SectionType.Grid:
                  await CreateGridSectionAsync(pageId, dto);
                  break;
              case SectionType.Blog:
                  await CreateBlogSectionAsync(pageId, dto, files);
                  break;
              case SectionType.Review:
                  await CreateReviewSectionAsync(pageId, dto);
                  break;
          }
      }
  
      private async Task CreateCarouselSectionAsync(int pageId, SectionUpdateDTO dto, List<IFormFile> files)
      {
          if (dto.CarouselSection == null) return;
  
          var section = new CarouselSectionEntity
          {
              PageId = pageId,
              SectionType = SectionType.Carousel,
              DisplayOrder = dto.DisplayOrder,
              IsVisible = dto.IsVisible,
              CssClasses = dto.CssClasses,
              CustomSettings = dto.CustomSettings,
              AutoPlay = dto.CarouselSection.AutoPlay,
              AutoPlayInterval = dto.CarouselSection.AutoPlayInterval,
              ShowDots = dto.CarouselSection.ShowDots,
              ShowArrows = dto.CarouselSection.ShowArrows,
              Height = dto.CarouselSection.Height
          };
  
          var sectionId = await _dataContext.InsertWithInt32IdentityAsync(section);
  
          var items = new List<HeroCarouselEntity>();
          foreach (var itemDto in dto.CarouselSection.Items)
          {
              var imageUrl = itemDto.ImageUrl;
              if (itemDto.ImageFile != null)
              {
                  var res = await _fileHandler.SaveFileAsync(itemDto.ImageFile, DIRECTORY, SUB_DIRECTORY);
                  imageUrl = (string)res.Data;
              }
  
              items.Add(new HeroCarouselEntity
              {
                  CarouselSectionId = sectionId,
                  ImageUrl = imageUrl,
                  Title = itemDto.Title,
                  Subtitle = itemDto.Subtitle,
                  ButtonText = itemDto.ButtonText,
                  ButtonUrl = itemDto.ButtonUrl
              });
          }
  
          if (items.Any())
              await _dataContext.BulkCopyAsync(items);
      }
  
      private async Task CreateGridSectionAsync(int pageId, SectionUpdateDTO dto)
      {
          if (dto.GridSection == null) return;
  
          var section = new GridSectionEntity
          {
              PageId = pageId,
              SectionType = SectionType.Grid,
              DisplayOrder = dto.DisplayOrder,
              IsVisible = dto.IsVisible,
              CssClasses = dto.CssClasses,
              CustomSettings = dto.CustomSettings,
              GridTitle = dto.GridSection.GridTitle,
              GridType = dto.GridSection.GridType,
              MaxItems = dto.GridSection.MaxItems,
              FilterCriteria = dto.GridSection.FilterCriteria,
              ShowPagination = dto.GridSection.ShowPagination
          };
  
          var sectionId = await _dataContext.InsertWithInt32IdentityAsync(section);
          // Now add each grid content
          // Combine product and category items into a single content list
          var combinedContent = new List<GridContentEntity>();

          if (dto.GridSection?.ProductIds != null)
          {
              combinedContent.AddRange(dto.GridSection.ProductIds.Select(pid => new GridContentEntity
              {
                  ProductId = pid,
                  GridSectionId = sectionId
              }));
          }

          if (dto.GridSection?.CategoryIds != null)
          {
              combinedContent.AddRange(dto.GridSection.CategoryIds.Select(cid => new GridContentEntity
              {
                  CategoryId = cid,
                  GridSectionId = sectionId
              }));
          }

          if (combinedContent.Any())
              await _dataContext.BulkCopyAsync(combinedContent);
          
      }
  
      private async Task CreateBlogSectionAsync(int pageId, SectionUpdateDTO dto, List<IFormFile> files)
      {
          if (dto.BlogSection == null) return;
  
          var coverImageUrl = dto.BlogSection.CoverImageUrl;
          if (dto.BlogSection.CoverImageFile != null)
          {
              var res = await _fileHandler.SaveFileAsync(dto.BlogSection.CoverImageFile, DIRECTORY, SUB_DIRECTORY);
              coverImageUrl = (string)res.Data; 
          }
  
          var section = new BlogSectionEntity
          {
              PageId = pageId,
              SectionType = SectionType.Blog,
              DisplayOrder = dto.DisplayOrder,
              IsVisible = dto.IsVisible,
              CssClasses = dto.CssClasses,
              CustomSettings = dto.CustomSettings,
              Title = dto.BlogSection.Title,
              Excerpt = dto.BlogSection.Excerpt,
              Content = dto.BlogSection.Content,
              CoverImageUrl = coverImageUrl,
              AuthorName = dto.BlogSection.AuthorName,
              PublishedDate = dto.BlogSection.PublishedDate,
              Tags = dto.BlogSection.Tags,
              ShowAuthor = dto.BlogSection.ShowAuthor,
              ShowDate = dto.BlogSection.ShowDate,
              ShowTags = dto.BlogSection.ShowTags
          };
  
          await _dataContext.InsertAsync(section);
      }
  
      private async Task CreateReviewSectionAsync(int pageId, SectionUpdateDTO dto)
      {
          if (dto.ReviewSection == null) return;
  
          var section = new ReviewSectionEntity
          {
              PageId = pageId,
              SectionType = SectionType.Review,
              DisplayOrder = dto.DisplayOrder,
              IsVisible = dto.IsVisible,
              CssClasses = dto.CssClasses,
              CustomSettings = dto.CustomSettings,
              MaxReviews = dto.ReviewSection.MaxReviews,
              ShowRating = dto.ReviewSection.ShowRating,
              ShowDate = dto.ReviewSection.ShowDate,
              ShowImages = dto.ReviewSection.ShowImages,
              MinRating = dto.ReviewSection.MinRating
          };
  
          var sectionId = await _dataContext.InsertWithInt32IdentityAsync(section);
                     // Then add each review content present in the dto
           if(dto?.ReviewSection?.Reviews != null)
           {
               foreach (var rev in dto?.ReviewSection?.Reviews)
               {
                   await _dataContext.InsertAsync(new ReviewContentEntity()
                   {
                       ReviewId = rev.Id,
                       ReviewSectionId =  sectionId
                   });
               }
           }
      }
  
      private async Task DeleteCarouselSectionAsync(int sectionId)
      {
          // Delete carousel items first
          var carouselItems = await _dataContext.HeroCarousels
              .Where(h => h.CarouselSectionId == sectionId)
              .ToListAsync();
          carouselItems.ForEach(m => _fileHandler.DeleteFile(m?.ImageUrl ?? ""));
          if (carouselItems.Any())
              await _dataContext.DeleteAsync(carouselItems);
  
          // Delete the section
          var section = await _dataContext.CarouselSections.FirstOrDefaultAsync(s => s.Id == sectionId);
          if (section != null)
              await _dataContext.DeleteAsync(section);
      }
  
      private async Task DeleteGridSectionAsync(int sectionId)
      {
          // Delete associated content first
          var gridContent = await _dataContext.GridContent
              .Where(gc => gc.GridSectionId == sectionId)
              .ToListAsync();

          if (gridContent.Any())
              await _dataContext.DeleteAsync(gridContent);

          // Then delete the grid section
          var section = await _dataContext.GridSections.FirstOrDefaultAsync(s => s.Id == sectionId);
          if (section != null)
              await _dataContext.DeleteAsync(section);
      }

  
  
  
}

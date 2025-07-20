using EcommerceAPI.Models;
using EStore.Models;

namespace EStore.DTOs;
public class PageUpdateDTO
{
    public int Id { get; set; }
    public string Slug { get; set; }
    public bool IsPublished { get; set; }
    public PageType PageType { get; set; }
    public SEODTO? Seo { get; set; }
    public List<SectionUpdateDTO> Sections { get; set; } = new();
}

public class SectionUpdateDTO
{
    public int? Id { get; set; } // Null for new sections
    public int DisplayOrder { get; set; }
    public bool IsVisible { get; set; }
    public SectionType SectionType { get; set; }
    public string? CssClasses { get; set; }
    public string? CustomSettings { get; set; }
    
    // Section-specific DTOs
    public CarouselUpdateDTO? CarouselSection { get; set; }
    public GridUpdateDTO? GridSection { get; set; }
    public BlogUpdateDTO? BlogSection { get; set; }
    public ReviewUpdateDTO? ReviewSection { get; set; }
}

public class CarouselUpdateDTO
{
    public bool AutoPlay { get; set; } = true;
    public int AutoPlayInterval { get; set; } = 5000;
    public bool ShowDots { get; set; } = true;
    public bool ShowArrows { get; set; } = true;
    public int? Height { get; set; }
    public List<HeroCarouselUpdateDTO> Items { get; set; } = new();
}

public class HeroCarouselUpdateDTO
{
    public int? Id { get; set; }
    public string? ImageUrl { get; set; }
    public string? Title { get; set; }
    public string? Subtitle { get; set; }
    public string? ButtonText { get; set; }
    public string? ButtonUrl { get; set; }
    public IFormFile? ImageFile { get; set; } // For new image uploads
}

public class GridUpdateDTO
{
    public string? GridTitle { get; set; }
    public GridType GridType { get; set; }
    public int MaxItems { get; set; } = 8;
    public string? FilterCriteria { get; set; }
    public bool ShowPagination { get; set; } = false;
    public List<int> ProductIds { get; set; } = new(); // For explicit product selection
    public List<int> CategoryIds { get; set; } = new(); // For explicit category selection
}

public class BlogUpdateDTO
{
    public string Title { get; set; }
    public string? Excerpt { get; set; }
    public string? Content { get; set; }
    public string? CoverImageUrl { get; set; }
    public string? AuthorName { get; set; }
    public DateTime? PublishedDate { get; set; }
    public string? Tags { get; set; }
    public bool ShowAuthor { get; set; } = true;
    public bool ShowDate { get; set; } = true;
    public bool ShowTags { get; set; } = true;
    public List<IFormFile>? ImagesInsideHtml { get; set; }
    public IFormFile? CoverImageFile { get; set; }
}

public class ReviewUpdateDTO
{
    public int MaxReviews { get; set; } = 5;
    public bool ShowRating { get; set; } = true;
    public bool ShowDate { get; set; } = true;
    public bool ShowImages { get; set; } = true;
    public int? MinRating { get; set; }
    public List<Review>? Reviews { get; set; } = new(); // For explicit review selection
}

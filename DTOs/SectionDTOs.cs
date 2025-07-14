using EStore.Entities;
using EStore.Models;

namespace EStore.DTOs;

public class SectionDTOs
{
    
}
public class BlogSectionDTO
{
    public string Title { get; set; }
    public string Content { get; set; }
    public string? AuthorName { get; set; }
    public string? Tags { get; set; }
    public IFormFile? CoverImageFile { get; set; }
    public List<IFormFile>? ImagesInsideHtml { get; set; }
    public string? CoverImageUrl { get; set; }
    public string? Excerpt { get; set; }

    public bool ShowAuthor { get; set; }
    public bool ShowDate { get; set; }
    public bool ShowTags { get; set; }
}

public class GridSectionDTO
{
    public string? GridTitle { get; set; }
    public GridType GridType { get; set; }
    public int MaxItems { get; set; } = 12;
    public string? FilterCriteria { get; set; }
    public bool ShowPagination { get; set; }
    
    public GridContentsDTO GridContents { get; set; } = new GridContentsDTO();
}

public class GridContentsDTO
{
    public IList<SimpleProductDTO>? Products { get; set; } = new List<SimpleProductDTO>();
    
    public IList<SimpleCategoryDTO>? Categories { get; set; } = new List<SimpleCategoryDTO>();
}


public class CarouselSectionDTO
{
    public bool AutoPlay { get; set; }
    public int AutoPlayInterval { get; set; }
    public bool ShowDots { get; set; }
    public bool ShowArrows { get; set; }
    public int? Height { get; set; }

    public List<HeroCarouselDTO> Items { get; set; } = new(); // If you want to nest items too
}

public class ReviewSectionDTO
{
    public int MaxReviews { get; set; }
    public bool ShowRating { get; set; }
    public bool ShowDate { get; set; }
    public bool ShowImages { get; set; }
    public int? MinRating { get; set; }
    
    public List<Review>? Reviews {get; set;} = new();
}

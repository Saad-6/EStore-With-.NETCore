using EcommerceAPI.Models;
using EStore.Models;

namespace EStore.DTOs;

public class PageCreateDTO
{
    public int? Id { get; set; }

    public string Slug { get; set; }
    public bool IsPublished { get; set; }
    public PageType PageType { get; set; }
    
    public SEODTO? Seo { get; set; }

    public List<SectionCreateDTO> Sections { get; set; } = new();
}
public class SectionCreateDTO
{
    public int? Id { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsVisible { get; set; } = true;
    public string? CssClasses { get; set; }
    public string? CustomSettings { get; set; }

    public SectionType SectionType { get; set; } // enum: Blog, Grid, Carousel, Review

    // One of the following will be populated based on SectionType:
    public BlogSectionDTO? Blog { get; set; }
    public GridSectionDTO? Grid { get; set; }
    public CarouselSectionDTO? Carousel { get; set; }
    public ReviewSectionDTO? ReviewSection { get; set; }
}
using EcommerceAPI.Models;
using EStore.Entities;
using EStore.Models;

namespace EStore.DTOs;

public class PageDetailDTO
{
    public int Id { get; set; }
    public string Slug { get; set; }
    public bool IsPublished { get; set; }
    public PageType PageType { get; set; }
    public SEODTO? Seo { get; set; }

    public List<SectionDetailDTO> Sections { get; set; } = new();
}

public class SectionDetailDTO
{
    public int Id { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsVisible { get; set; }
    public string? CssClasses { get; set; }
    public string? CustomSettings { get; set; }
    public SectionType SectionType { get; set; }

    public BlogSectionDTO? BlogSection { get; set; }
    public GridSectionDTO? GridSection { get; set; }
    public CarouselSectionDTO? CarouselSection { get; set; }
    public ReviewSectionDTO? ReviewSection { get; set; }
}

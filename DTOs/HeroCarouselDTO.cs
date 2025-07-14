namespace EStore.DTOs;

public class HeroCarouselDTO
{
    public int? Id { get; set; }

    public IFormFile? ImageFile {get; set;}
    public string? ImageUrl { get; set; }

    public string? Title { get; set; }

    public string? Subtitle { get; set; }

    public string? ButtonText { get; set; }
    public string? ButtonUrl { get; set; }

    public int CarouselSectionId { get; set; }
}

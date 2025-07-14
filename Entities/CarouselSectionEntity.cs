using LinqToDB.Mapping;
namespace EStore.Entities;

[Table(Name = "CarouselSectionEntity")]
public class CarouselSectionEntity : SectionEntity
{
    [PrimaryKey, Identity]
    [Column(Name = "Id")]
    public new int Id { get; set; }
    
    [Column(Name = "AutoPlay"), NotNull]
    public bool AutoPlay { get; set; } = true;

    [Column(Name = "AutoPlayInterval"), NotNull]
    public int AutoPlayInterval { get; set; } = 5000;

    [Column(Name = "ShowDots"), NotNull]
    public bool ShowDots { get; set; } = true;

    [Column(Name = "ShowArrows"), NotNull]
    public bool ShowArrows { get; set; } = true;

    [Column(Name = "Height"), Nullable]
    public int? Height { get; set; } // Carousel height in pixels
}
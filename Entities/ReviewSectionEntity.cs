using LinqToDB.Mapping;

namespace EStore.Entities;

[Table(Name = "ReviewSectionEntity")]
public class ReviewSectionEntity : SectionEntity
{
        [PrimaryKey, Identity]
        [Column(Name = "Id")]
        public new int Id { get; set; }
        
    [Column(Name = "MaxReviews"), NotNull]
    public int MaxReviews { get; set; } = 5;

    [Column(Name = "ShowRating"), NotNull]
    public bool ShowRating { get; set; } = true;

    [Column(Name = "ShowDate"), NotNull]
    public bool ShowDate { get; set; } = true;

    [Column(Name = "ShowImages"), NotNull]
    public bool ShowImages { get; set; } = true;

    [Column(Name = "MinRating"), Nullable]
    public int? MinRating { get; set; } // Only show reviews above this rating
}
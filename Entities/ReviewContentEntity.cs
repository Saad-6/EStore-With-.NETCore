using EStore.Models;

namespace EStore.Entities;
using LinqToDB.Mapping;

public class ReviewContentEntity: BaseEntity
{
    [PrimaryKey, Identity]
    [Column(Name = "Id")]
    public new int Id { get; set; }
    
    [Column(Name = "ReviewId"),NotNull]
    public int ReviewId { get; set; }
    [Column(Name = "ReviewSectionId"),NotNull]
    public int ReviewSectionId { get; set; }
}
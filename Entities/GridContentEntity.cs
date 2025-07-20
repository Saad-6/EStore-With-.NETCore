using EStore.Models;
using LinqToDB.Mapping;

namespace EStore.Entities;

[Table(Name = "GridContentEntity")]
public class GridContentEntity : BaseEntity
{
    [PrimaryKey, Identity]
    [Column(Name = "Id")]
    public new int Id { get; set; }

    [Column(Name = "ProductId"), Nullable]
    public int? ProductId { get; set; }
    
    [Column(Name = "CategoryId"), Nullable]
    public int? CategoryId { get; set; }
    
    [Column(Name = "GridSectionId"), NotNull]
    public int GridSectionId {get; set;}
}
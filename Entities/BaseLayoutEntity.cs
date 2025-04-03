using LinqToDB.Mapping;

namespace EStore.Entities;

[Table(Name = nameof(BaseLayoutEntity))]
public class BaseLayoutEntity
{
    [PrimaryKey, Identity]
    public int Id { get; set; }

    [Column(Name = "FontEntityId", CanBeNull = true)]
    public int FontEntityId { get; set; }

    [Column(Name = "TopStripEntityId", CanBeNull = true)]
    public int TopStripEntityId { get; set; }


}

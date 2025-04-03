using LinqToDB.Mapping;

namespace EStore.Entities;

[Table(Name = nameof(StripTextEntity))]
public class StripTextEntity
{
    [PrimaryKey, Identity]
    public int Id { get; set; }

    [Column(Name = "Text")]
    public string Text { get; set; }

    [Column(Name = "StripId")]
    public int StripId { get; set; }
}

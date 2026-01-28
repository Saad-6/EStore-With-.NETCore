using EStore.Models;
using LinqToDB.Mapping;

namespace EStore.Entities;

[Table(Name = "CurrencyEntity")]
public class CurrencyEntity : BaseEntity
{
    [PrimaryKey, Identity]
    public new int Id { get; set; }

    [Column(Name = "Code", CanBeNull = true)]
    public string Code { get; set; }

    [Column(Name = "Name", CanBeNull = true)]
    public string Name { get; set; }

    [Column(Name = "Symbol", CanBeNull = true)]
    public string Symbol { get; set; }

    [Column(Name = "LeftOriented", CanBeNull = true)]
    public bool LeftOriented { get; set; }
}

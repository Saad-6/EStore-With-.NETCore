using EStore.Models;
using LinqToDB.Mapping;

namespace EStore.Entities;

[Table(Name = nameof(FooterEntity))]
public class FooterEntity : BaseEntity
{
    [PrimaryKey, Identity]
    public new int Id { get; set; }

    [Column(Name = "AboutUsText", CanBeNull = true)]
    public string AboutUsText { get; set; }
}

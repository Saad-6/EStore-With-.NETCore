using EStore.Models;

namespace EStore.DTOs;

public class LinkDTO
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Url { get; set; }
    public string LinkType { get; set; }
    public int DisplayOrder { get; set; }
}

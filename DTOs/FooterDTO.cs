using EStore.Entities;

namespace EStore.DTOs;

public class FooterDTO
{
    public int Id { get; set; }
    
    public string StoreName { get; set; }
    public List<LinkDTO> CustomerServiceLinks { get; set; }
    public List<LinkDTO> QuickLinks { get; set; }
    public string AboutUs { get; set; }
    public List<IconEntity> Icons { get; set; }
}

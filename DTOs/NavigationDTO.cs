namespace EStore.DTOs;

public class NavigationDTO
{
    public int Id { get; set; }
    public string SiteName { get; set; }
    public string LogoUrl { get; set; }
    public List<LinkDTO> Links { get; set; }
    public bool IsSticky {  get; set; }
}

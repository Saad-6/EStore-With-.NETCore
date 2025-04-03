using EStore.Entities;

namespace EStore.DTOs;

public class StripDTO
{
    public int Id {  get; set; }
    public List<StripTextEntity> Texts { get; set; }
    public string BackgroundColor { get; set; }
    public string TextColor { get; set; }
    public bool IsActive { get; set; }
}

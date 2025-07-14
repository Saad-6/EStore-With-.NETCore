using EStore.Models;

namespace EStore.DTOs;

public class SectionOrderDTO
{
    public int SectionId { get; set; }
    public int DisplayOrder { get; set; }
    
    public SectionType SectionType { get; set; }
}

public class ReorderSectionsRequest
{
    public List<SectionOrderDTO> Sections { get; set; } = new();
}

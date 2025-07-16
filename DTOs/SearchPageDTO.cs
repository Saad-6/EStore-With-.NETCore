using EStore.Entities;
using EStore.Models;

namespace EStore.DTOs;

public class SearchPageDTO
{
    public IList<SimpleProductDTO>? Products { get; set; }
    public IList<PageCardDTO>? PageCards { get; set; }
    public IList<FAQEntity>? FAQs { get; set; }
    public IList<SearchReviewDTO>? Reviews { get; set; }
}
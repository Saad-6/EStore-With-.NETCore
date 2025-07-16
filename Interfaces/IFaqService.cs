using EStore.Entities;

namespace EStore.Interfaces;

public interface IFaqService
{
    Task<List<FAQEntity>> Search(string term);
}
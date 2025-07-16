using EStore.Entities;
using EStore.Interfaces;
using LinqToDB;

namespace EStore.Services;

public class FaqService:IFaqService
{
    private readonly IAltDataContext _context;

    public FaqService(IAltDataContext context)
    {
        _context = context;
    }
    public async Task<List<FAQEntity>> Search(string term)
    {
        var faqs = _context.FAQs;
        return await faqs.Where(m=> m.Question.Contains(term) || m.Answer.Contains(term))
            .ToListAsync();
    }
}
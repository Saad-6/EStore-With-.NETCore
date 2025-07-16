using EStore.Models;

namespace EStore.Interfaces;

public interface IReviewService
{
    Task<List<SearchReviewDTO>> Search(string query);
}
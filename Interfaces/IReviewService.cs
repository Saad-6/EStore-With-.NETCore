using EStore.Models;

namespace EStore.Interfaces;

public interface IReviewService
{
    Task<List<SearchReviewDTO>> Search(string query);
    Task<Response> GiveReviewAsync(int productId, ReviewDTO reviewDTO);

    Task<(List<Review>, int)> GetReviewsAsync(int productId = 0, int page = 1, int size = 5, bool sortByHighRated = true);

}
using EStore.Interfaces;
using EStore.Models;
using LinqToDB;
using EStore.Entities;

namespace EStore.Services;

public class ReviewService : IReviewService
{
    private readonly IAltDataContext _context;
    private readonly IProductRepository _productRepository;

    public ReviewService(IAltDataContext context, IProductRepository  productRepository)
    {
        _context = context;
        _productRepository = productRepository;
    }
    public async Task<List<SearchReviewDTO>> Search(string query)
    {
        // 1. Materialize filtered reviews
        var reviews = await _context.Reviews
            .Where(m => m.Comment.Contains(query))
            .ToListAsync();

        // 2. Extract distinct product & user IDs
        var productIds = reviews.Select(m => m.ProductId).Distinct().ToList();
        var userIds = reviews.Select(m => m.UserId).Distinct().ToList();

        // 3. Load needed users into memory safely
        var userNames =  _context.Users
            .AsEnumerable()
            .Where(u => userIds.Contains(u.Id.ToString()))
            .ToDictionary(u => u.Id, u => u.UserName); // this now works fine

        // 4. Load needed products through repo
        var productQuery = _context.Products.Where(p => productIds.Contains(p.Id));
        var products = await _productRepository.GetSimpleProductQuery(productQuery).ToListAsync();

        // 5. Materialize once for lookups
        var productDict = products.ToDictionary(p => p.Id);

        // 6. Build result
        var dto = reviews.Select(m => new SearchReviewDTO
        {
            Review = new Review
            {
                Comment = m.Comment,
                Stars = m.Stars,
                PostedAt = m.CreatedAt,
                GivenBy = userNames.GetValueOrDefault(Guid.Parse(m.UserId)) ?? "Unknown"
            },
            Product = productDict.GetValueOrDefault(m.ProductId)
        }).ToList();

        return dto;
    }
    
        public async Task<Response> GiveReviewAsync(int productId, ReviewDTO reviewDTO)
        {
            Response response = new();
    
            var product =  await _productRepository.GetProductById(productId);
    
            if(product == null || string.IsNullOrEmpty(reviewDTO.UserId))
            {
                response.Success = false;
                response.Error = "Product does not exist";
                return response;
            }
    
            var user = await _context.Users.FirstOrDefaultAsync(m => m.Id.ToString() == reviewDTO.UserId);
    
            if(user == null)
            {
                response.Success = false;
                response.Error = "User does not exist";
                return response;
            }
    
            var existingReview = await _context.Reviews.Where(m => m.UserId == user.Id.ToString() && m.ProductId == productId).ToListAsync();
            if(existingReview!= null && existingReview.Count > 0)
            {
                response.Success = false;
                response.Error = "You have already sumbitted a review for this order";
                return response;
            }
    
            try
            {
                await _context.InsertAsync(new ReviewEntity
                {
                    Comment = reviewDTO.Comment,
                    CreatedAt = DateTime.UtcNow,
                    UserId = reviewDTO.UserId,
                    ProductId = productId,
                    Stars = reviewDTO.Stars
                });
                response.Success = true;
            }
            catch(Exception ex)
            {
                response.Success = false;
                response.Error =ex.Message;
            }
            return response;
        }

        public async Task<(List<Review>, int)> GetReviewsAsync(
            int productId = 0,
            int page = 1,
            int size = 5,
            bool sortByHighRated = true)
        {
            int index = (page - 1) * size;

            // Base query
            var reviewQuery = _context.Reviews.AsQueryable();

            // Filter by product if needed
            if (productId > 0)
                reviewQuery = reviewQuery.Where(r => r.ProductId == productId);

            // Sorting
            reviewQuery = sortByHighRated
                ? reviewQuery.OrderByDescending(r => r.Stars).ThenByDescending(r => r.CreatedAt)
                : reviewQuery.OrderByDescending(r => r.CreatedAt);

            // Get total count (before pagination)
            var totalCount = await reviewQuery.CountAsync();

            // Materialize paginated results
            var reviews = await reviewQuery
                .Skip(index)
                .Take(size)
                .ToListAsync();

            // Pull required user IDs
            var userIds = reviews.Select(r => r.UserId).Distinct().ToList();

            // Build user ID → username map
            var userNames = _context.Users
                .AsEnumerable()
                .Where(u => userIds.Contains(u.Id.ToString()))
                .ToDictionary(u => u.Id.ToString(), u => u.UserName);

            // Map to domain model
            var result = reviews.Select(r => new Review
            {
                Id = r.Id,
                Stars = r.Stars,
                Comment = r.Comment,
                PostedAt = r.CreatedAt,
                GivenBy = userNames.GetValueOrDefault(r.UserId) ?? "Unknown"
            }).ToList();

            return (result, totalCount);
        }

}
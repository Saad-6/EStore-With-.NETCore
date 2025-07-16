using EStore.Interfaces;
using EStore.Models;
using System.Linq;
using EStore.DTOs;
using Microsoft.EntityFrameworkCore;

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

}
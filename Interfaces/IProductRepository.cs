using EStore.DTOs;
using EStore.Entities;
using EStore.Models;
using EStore.Models.Products;

namespace EStore.Interfaces;

public interface IProductRepository
{
    Task<Response> SaveAsync(ProductAPI product);
    Task<Response> UpdateAsync(ProductAPI product);
    Task<Response> DeleteAsync(int productId);
    Task<Response> DeleteRange(List<int> productIds);
    Task<List<SimpleProductDTO>> Search(string query, int page = 1, int size = 10);
    Task<Product> GetProductById(int id);
    Task<List<SimpleProductDTO>> GetProductsByIdsAsync(List<int> productIds);
    Task<List<Product>> GetAllAsync(int page = 1, int size = 10, string category = "all", decimal? startPrice = null, decimal? endprice = null);
    Task<List<SimpleProductDTO>> GetProductDTOsAsync(int page = 1, int size = 10, string category = "all", bool? latestFirst = null);
    IQueryable<SimpleProductDTO> GetSimpleProductQuery(IQueryable<ProductEntity> products);
    Task<Product> GetProductBySku(string sku);
    Task<Product> GetProductBySlug(string slug);
    Task<List<Product>> GetRandomProducts(int count = 3);
    Task<Response> GetVariantsAndOptions(List<int> variantIds, List<int> optionIds);
    Task<int> GetProductsCountAsync();
    Task<int> GetSearchResultsCount(string query);
}

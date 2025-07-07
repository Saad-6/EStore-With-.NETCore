using System.Text.Json;
using EStore.Data;
using EStore.Entities;
using EStore.Interfaces;
using LinqToDB;
using LinqToDB.Data;

namespace EStore.Services
{
    public class CatalogSeedService
    {
        private readonly IAltDataContext _context;
        
        public CatalogSeedService(IAltDataContext context)
        {
            _context = context;
        }

        public async Task SeedProductsAndCategoriesFromJsonAsync(string jsonFilePath)
        {
            try
            {
                // Check if products already exist
                bool productExists = await _context.Products.AnyAsync();
                if (productExists)
                {
                    return;
                }

                // Read and parse JSON file
                var jsonContent = await File.ReadAllTextAsync(jsonFilePath);
                var seedData = JsonSerializer.Deserialize<ProductSeedDataRoot>(jsonContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (seedData == null)
                {
                    return;
                }

                using var transaction = await _context.BeginTransactionAsync();

                try
                {
                    // 1. Seed Categories
                    await SeedCategoriesAsync(seedData.Categories);

                    // 2. Seed Products with SEO and Images
                    await SeedProductsAsync(seedData.Products);

                    await transaction.CommitAsync();
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    Console.WriteLine("Error During Product Seeding : ", ex.Message);
                    throw;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error During Product Seeding : ", ex.Message);
                throw;
            }
        }

        private async Task SeedCategoriesAsync(List<CategorySeedData> categories)
        {
            for (int i = 0; i < categories.Count; i++)
            {
                var categoryData = categories[i];
                var categoryId = i + 1; // Categories will have IDs 1, 2, 3, etc.

                var existingCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Name == categoryData.Name);

                if (existingCategory == null)
                {
                    var category = new CategoryEntity
                    {
                        Name = categoryData.Name,
                        Description = categoryData.Description,
                        ThumbNailUrl = categoryData.ThumbNailUrl
                    };

                    await _context.InsertAsync(category);
                }
            }

        }

        private async Task SeedProductsAsync(List<ProductSeedData> products)
        {
            foreach (var productData in products)
            {
                int seoId = 0;
                int productId = 0;
                int primaryImageId = 0;
                // Create SEO entity if provided
                SEOEntity? seoEntity = null;
                if (productData.Seo != null)
                {
                    seoEntity = new SEOEntity
                    {
                        MetaTitle = productData.Seo.MetaTitle,
                        MetaDescription = productData.Seo.MetaDescription,
                        MetaKeywords = productData.Seo.MetaKeywords,
                        CanonicalUrl = productData.Seo.CanonicalUrl
                    };
                    seoId = await _context.InsertWithInt32IdentityAsync(seoEntity);

                }
                
                // Add primary image
                ProductImageEntity? primaryImage = null;
                if (productData.PrimaryImage != null)
                {
                    primaryImage = new ProductImageEntity
                    {
                        Url = productData.PrimaryImage.Url,
                        AltText = productData.PrimaryImage.AltText,
                        //ProductId = productId
                    };
                    primaryImageId = await _context.InsertWithInt32IdentityAsync(primaryImage);
                    
                }

                // Create Product entity
                var product = new ProductEntity
                {
                    Name = productData.Name,
                    Description = productData.Description,
                    Price = productData.Price,
                    SKU = productData.Sku,
                    Stock = productData.Stock,
                    Brand = productData.Brand,
                    CategoryId = productData.CategoryId,
                    Slug = productData.Slug,
                    IsActive = productData.IsActive,
                    SEOId = seoId,
                    PrimaryImageId = primaryImageId,
                    DiscountId = 0
                };

                productId = await _context.InsertWithInt32IdentityAsync(product);
                
                // Add additional images
                if (productData.AdditionalImages != null)
                {
                    var listImage = new List<ProductImageEntity>();
                    foreach (var imageData in productData.AdditionalImages)
                    {
                        var image = new ProductImageEntity
                        {
                            Url = imageData.Url,
                            AltText = imageData.AltText,
                            ProductId = productId
                        };
                        listImage.Add(image);
                    }
                    await _context.BulkCopyAsync(listImage);
                }

                // Add variants and variant options
                if (productData.Variants != null)
                {
                    foreach (var variantData in productData.Variants)
                    {
                        int variantId = 0;
                        var variant = new VariantEntity
                        {
                            Name = variantData.Name,
                            DisplayType = variantData.DisplayType,
                            ProductId = productId
                        };
                        variantId = await _context.InsertWithInt32IdentityAsync(variant);
                        
                        // Add variant options
                        foreach (var optionData in variantData.Options)
                        {
                            int variantOptionId = 0;
                            var variantOption = new VariantOptionEntity
                            {
                                Value = optionData.Value,
                                PriceAdjustment = optionData.PriceAdjustment,
                                Stock = optionData.Stock,
                                SKU = optionData.Sku,
                                VariantEntityId = variantId
                            };
                            variantOptionId = await _context.InsertWithInt32IdentityAsync(variantOption);

                            // Add variant option images
                            if (optionData.Images != null)
                            {
                                foreach (var imageData in optionData.Images)
                                {
                                    var variantImage = new ProductImageEntity
                                    {
                                        Url = imageData.Url,
                                        AltText = imageData.AltText,
                                        ProductId = productId,
                                        VariantOptionsEntityId = variantOptionId
                                    };
                                    await _context.InsertAsync(variantImage);
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    // Updated Data Transfer Objects for JSON deserialization
    public class ProductSeedDataRoot
    {
        public List<CategorySeedData> Categories { get; set; } = new();
        public List<ProductSeedData> Products { get; set; } = new();
    }

    public class CategorySeedData
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ThumbNailUrl { get; set; } = string.Empty;
    }

    public class ProductSeedData
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Sku { get; set; } = string.Empty;
        public int Stock { get; set; }
        public string Brand { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string Slug { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public SEOSeedData? Seo { get; set; }
        public ImageSeedData? PrimaryImage { get; set; }
        public List<ImageSeedData>? AdditionalImages { get; set; }
        public List<VariantSeedData>? Variants { get; set; }
    }

    public class SEOSeedData
    {
        public string MetaTitle { get; set; } = string.Empty;
        public string MetaDescription { get; set; } = string.Empty;
        public string MetaKeywords { get; set; } = string.Empty;
        public string CanonicalUrl { get; set; } = string.Empty;
    }

    public class ImageSeedData
    {
        public string Url { get; set; } = string.Empty;
        public string AltText { get; set; } = string.Empty;
    }

    public class VariantSeedData
    {
        public string Name { get; set; } = string.Empty;
        public string DisplayType { get; set; } = string.Empty;
        public List<VariantOptionSeedData> Options { get; set; } = new();
    }

    public class VariantOptionSeedData
    {
        public string Value { get; set; } = string.Empty;
        public decimal PriceAdjustment { get; set; }
        public int Stock { get; set; }
        public string Sku { get; set; } = string.Empty;
        public List<ImageSeedData>? Images { get; set; }
    }
}

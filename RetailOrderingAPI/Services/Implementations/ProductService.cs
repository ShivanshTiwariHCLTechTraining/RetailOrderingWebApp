using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RetailOrdering.API.DTOs.Catalog;
using RetailOrderingAPI.Models;
using RetailOrdering.API.Repositories.Interfaces;
using RetailOrdering.API.Services.Interfaces;

namespace RetailOrdering.API.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository productRepo;

        public ProductService(IProductRepository productRepo)
        {
            this.productRepo = productRepo;
        }

        async Task<Product> IProductService.AddProduct(ProductDTO data)
        {
            var product = new Product
            {
                ProductName = data.ProductName,
                Size = data.Size,
                Price = data.Price,
                StockQuantity = data.StockQuantity,
                ImageUrl = data.ImageUrl,
                IsActive = data.IsActive,
                BrandId = data.BrandId,
                CategoryId = data.CategoryId,
                PackagingId = data.PackagingId
            };
            return await productRepo.AddProduct(product);
        }

        async Task<bool> IProductService.DeleteProduct(int id)
        {
            return await productRepo.DeleteProduct(id);
        }

        async Task<List<Product>> IProductService.GetAllProducts(int? brandId, int? categoryId, int? packagingId)
        {
            return await productRepo.GetAllProducts(brandId, categoryId, packagingId);
        }

        async Task<Product?> IProductService.GetProductById(int id)
        {
            return await productRepo.GetProductById(id);
        }

        async Task<Product?> IProductService.UpdateProduct(int id, ProductDTO data)
        {
            var product = new Product
            {
                ProductName = data.ProductName,
                Size = data.Size,
                Price = data.Price,
                StockQuantity = data.StockQuantity,
                ImageUrl = data.ImageUrl,
                IsActive = data.IsActive,
                BrandId = data.BrandId,
                CategoryId = data.CategoryId,
                PackagingId = data.PackagingId
            };
            return await productRepo.UpdateProduct(id, product);
        }
    }
}

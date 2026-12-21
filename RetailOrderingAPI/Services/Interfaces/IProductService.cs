using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RetailOrdering.API.DTOs.Catalog;
using RetailOrderingAPI.Models;

namespace RetailOrdering.API.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<Product>> GetAllProducts(int? brandId, int? categoryId, int? packagingId);
        Task<Product?> GetProductById(int id);
        Task<Product> AddProduct(ProductDTO data);
        Task<Product?> UpdateProduct(int id, ProductDTO data);
        Task<bool> DeleteProduct(int id);
    }
}

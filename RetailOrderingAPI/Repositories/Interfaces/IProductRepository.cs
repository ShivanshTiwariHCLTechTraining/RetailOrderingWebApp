using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RetailOrderingAPI.Models;

namespace RetailOrdering.API.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllProducts(int? brandId, int? categoryId, int? packagingId);
        Task<Product?> GetProductById(int id);
        Task<Product> AddProduct(Product product);
        Task<Product?> UpdateProduct(int id, Product product);
        Task<bool> DeleteProduct(int id);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RetailOrdering.API.Repositories.Interfaces;
using RetailOrderingAPI.Models;

namespace RetailOrdering.API.Repositories.Implementations
{
    public class ProductRepository : IProductRepository
    {
        private readonly RetailOrderingDbContext dbctxt;

        public ProductRepository(RetailOrderingDbContext dbctxt)
        {
            this.dbctxt = dbctxt;
        }

        async Task<Product> IProductRepository.AddProduct(Product product)
        {
            await dbctxt.Products.AddAsync(product);
            await dbctxt.SaveChangesAsync();
            return product;
        }

        async Task<bool> IProductRepository.DeleteProduct(int id)
        {
            var res = await dbctxt.Products.FindAsync(id);
            if (res != null)
            {
                dbctxt.Products.Remove(res);
                await dbctxt.SaveChangesAsync();
                return true;
            }
            return false;
        }

        async Task<List<Product>> IProductRepository.GetAllProducts(int? brandId, int? categoryId, int? packagingId)
        {
            var query = dbctxt.Products.Where(p => p.IsActive).AsQueryable();

            if (brandId.HasValue)
            {
                query = query.Where(p => p.BrandId == brandId.Value);
            }

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            if (packagingId.HasValue)
            {
                query = query.Where(p => p.PackagingId == packagingId.Value);
            }

            return await query.ToListAsync();
        }

        async Task<Product?> IProductRepository.GetProductById(int id)
        {
            return await dbctxt.Products.FindAsync(id);
        }

        async Task<Product?> IProductRepository.UpdateProduct(int id, Product product)
        {
            var res = await dbctxt.Products.FindAsync(id);
            if (res != null)
            {
                res.ProductName = product.ProductName;
                res.Size = product.Size;
                res.Price = product.Price;
                res.StockQuantity = product.StockQuantity;
                res.ImageUrl = product.ImageUrl;
                res.IsActive = product.IsActive;
                res.BrandId = product.BrandId;
                res.CategoryId = product.CategoryId;
                res.PackagingId = product.PackagingId;
                await dbctxt.SaveChangesAsync();
                return res;
            }
            return null;
        }
    }
}

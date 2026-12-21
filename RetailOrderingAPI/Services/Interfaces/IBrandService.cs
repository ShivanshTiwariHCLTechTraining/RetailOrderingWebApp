using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RetailOrdering.API.DTOs.Catalog;
using RetailOrderingAPI.Models;

namespace RetailOrdering.API.Services.Interfaces
{
    public interface IBrandService
    {
        Task<List<Brand>> GetAllBrands();
        Task<Brand?> GetBrandById(int id);
        Task<Brand> AddBrand(BrandDTO data);
        Task<Brand?> UpdateBrand(int id, BrandDTO data);
        Task<bool> DeleteBrand(int id);
    }
}

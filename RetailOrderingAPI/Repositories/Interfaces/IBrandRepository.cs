using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RetailOrderingAPI.Models;

namespace RetailOrdering.API.Repositories.Interfaces
{
    public interface IBrandRepository
    {
        Task<List<Brand>> GetAllBrands();
        Task<Brand?> GetBrandById(int id);
        Task<Brand> AddBrand(Brand brand);
        Task<Brand?> UpdateBrand(int id, Brand brand);
        Task<bool> DeleteBrand(int id);
    }
}

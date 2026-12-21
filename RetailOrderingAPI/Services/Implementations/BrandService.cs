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
    public class BrandService : IBrandService
    {
        private readonly IBrandRepository brandRepo;

        public BrandService(IBrandRepository brandRepo)
        {
            this.brandRepo = brandRepo;
        }

        async Task<Brand> IBrandService.AddBrand(BrandDTO data)
        {
            var brand = new Brand
            {
                BrandName = data.BrandName,
                IsActive = data.IsActive
            };
            return await brandRepo.AddBrand(brand);
        }

        async Task<bool> IBrandService.DeleteBrand(int id)
        {
            return await brandRepo.DeleteBrand(id);
        }

        async Task<List<Brand>> IBrandService.GetAllBrands()
        {
            return await brandRepo.GetAllBrands();
        }

        async Task<Brand?> IBrandService.GetBrandById(int id)
        {
            return await brandRepo.GetBrandById(id);
        }

        async Task<Brand?> IBrandService.UpdateBrand(int id, BrandDTO data)
        {
            var brand = new Brand
            {
                BrandName = data.BrandName,
                IsActive = data.IsActive
            };
            return await brandRepo.UpdateBrand(id, brand);
        }
    }
}

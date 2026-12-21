using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RetailOrdering.API.Repositories.Interfaces;
using RetailOrderingAPI.Models;

namespace RetailOrdering.API.Repositories.Implementations
{
    public class BrandRepository : IBrandRepository
    {
        private readonly RetailOrderingDbContext dbctxt;

        public BrandRepository(RetailOrderingDbContext dbctxt)
        {
            this.dbctxt = dbctxt;
        }

        async Task<Brand> IBrandRepository.AddBrand(Brand brand)
        {
            await dbctxt.Brands.AddAsync(brand);
            await dbctxt.SaveChangesAsync();
            return brand;
        }

        async Task<bool> IBrandRepository.DeleteBrand(int id)
        {
            var res = await dbctxt.Brands.FindAsync(id);
            if (res != null)
            {
                dbctxt.Brands.Remove(res);
                await dbctxt.SaveChangesAsync();
                return true;
            }
            return false;
        }

        async Task<List<Brand>> IBrandRepository.GetAllBrands()
        {
            return await dbctxt.Brands.ToListAsync();
        }

        async Task<Brand?> IBrandRepository.GetBrandById(int id)
        {
            return await dbctxt.Brands.FindAsync(id);
        }

        async Task<Brand?> IBrandRepository.UpdateBrand(int id, Brand brand)
        {
            var res = await dbctxt.Brands.FindAsync(id);
            if (res != null)
            {
                res.BrandName = brand.BrandName;
                res.IsActive = brand.IsActive;
                await dbctxt.SaveChangesAsync();
                return res;
            }
            return null;
        }
    }
}

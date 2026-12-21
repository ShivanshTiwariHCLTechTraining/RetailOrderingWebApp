using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RetailOrdering.API.Repositories.Interfaces;
using RetailOrderingAPI.Models;

namespace RetailOrdering.API.Repositories.Implementations
{
    public class PackagingTypeRepository : IPackagingTypeRepository
    {
        private readonly RetailOrderingDbContext dbctxt;

        public PackagingTypeRepository(RetailOrderingDbContext dbctxt)
        {
            this.dbctxt = dbctxt;
        }

        async Task<PackagingType> IPackagingTypeRepository.AddPackagingType(PackagingType packagingType)
        {
            await dbctxt.PackagingTypes.AddAsync(packagingType);
            await dbctxt.SaveChangesAsync();
            return packagingType;
        }

        async Task<bool> IPackagingTypeRepository.DeletePackagingType(int id)
        {
            var res = await dbctxt.PackagingTypes.FindAsync(id);
            if (res != null)
            {
                dbctxt.PackagingTypes.Remove(res);
                await dbctxt.SaveChangesAsync();
                return true;
            }
            return false;
        }

        async Task<List<PackagingType>> IPackagingTypeRepository.GetAllPackagingTypes()
        {
            return await dbctxt.PackagingTypes.ToListAsync();
        }

        async Task<PackagingType?> IPackagingTypeRepository.GetPackagingTypeById(int id)
        {
            return await dbctxt.PackagingTypes.FindAsync(id);
        }

        async Task<PackagingType?> IPackagingTypeRepository.UpdatePackagingType(int id, PackagingType packagingType)
        {
            var res = await dbctxt.PackagingTypes.FindAsync(id);
            if (res != null)
            {
                res.PackagingName = packagingType.PackagingName;
                res.IsActive = packagingType.IsActive;
                await dbctxt.SaveChangesAsync();
                return res;
            }
            return null;
        }
    }
}

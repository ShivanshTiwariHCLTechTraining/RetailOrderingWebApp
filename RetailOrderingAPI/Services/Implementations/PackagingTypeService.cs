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
    public class PackagingTypeService : IPackagingTypeService
    {
        private readonly IPackagingTypeRepository packagingRepo;

        public PackagingTypeService(IPackagingTypeRepository packagingRepo)
        {
            this.packagingRepo = packagingRepo;
        }

        async Task<PackagingType> IPackagingTypeService.AddPackagingType(PackagingTypeDTO data)
        {
            var packagingType = new PackagingType
            {
                PackagingName = data.PackagingName,
                IsActive = data.IsActive
            };
            return await packagingRepo.AddPackagingType(packagingType);
        }

        async Task<bool> IPackagingTypeService.DeletePackagingType(int id)
        {
            return await packagingRepo.DeletePackagingType(id);
        }

        async Task<List<PackagingType>> IPackagingTypeService.GetAllPackagingTypes()
        {
            return await packagingRepo.GetAllPackagingTypes();
        }

        async Task<PackagingType?> IPackagingTypeService.GetPackagingTypeById(int id)
        {
            return await packagingRepo.GetPackagingTypeById(id);
        }

        async Task<PackagingType?> IPackagingTypeService.UpdatePackagingType(int id, PackagingTypeDTO data)
        {
            var packagingType = new PackagingType
            {
                PackagingName = data.PackagingName,
                IsActive = data.IsActive
            };
            return await packagingRepo.UpdatePackagingType(id, packagingType);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RetailOrdering.API.DTOs.Catalog;
using RetailOrderingAPI.Models;

namespace RetailOrdering.API.Services.Interfaces
{
    public interface IPackagingTypeService
    {
        Task<List<PackagingType>> GetAllPackagingTypes();
        Task<PackagingType?> GetPackagingTypeById(int id);
        Task<PackagingType> AddPackagingType(PackagingTypeDTO data);
        Task<PackagingType?> UpdatePackagingType(int id, PackagingTypeDTO data);
        Task<bool> DeletePackagingType(int id);
    }
}

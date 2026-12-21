using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RetailOrderingAPI.Models;

namespace RetailOrdering.API.Repositories.Interfaces
{
    public interface IPackagingTypeRepository
    {
        Task<List<PackagingType>> GetAllPackagingTypes();
        Task<PackagingType?> GetPackagingTypeById(int id);
        Task<PackagingType> AddPackagingType(PackagingType packagingType);
        Task<PackagingType?> UpdatePackagingType(int id, PackagingType packagingType);
        Task<bool> DeletePackagingType(int id);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RetailOrdering.API.DTOs.Catalog;
using RetailOrderingAPI.Models;

namespace RetailOrdering.API.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllCategories();
        Task<Category?> GetCategoryById(int id);
        Task<Category> AddCategory(CategoryDTO data);
        Task<Category?> UpdateCategory(int id, CategoryDTO data);
        Task<bool> DeleteCategory(int id);
    }
}

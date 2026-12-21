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
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository categoryRepo;

        public CategoryService(ICategoryRepository categoryRepo)
        {
            this.categoryRepo = categoryRepo;
        }

        async Task<Category> ICategoryService.AddCategory(CategoryDTO data)
        {
            var category = new Category
            {
                CategoryName = data.CategoryName,
                IsActive = data.IsActive
            };
            return await categoryRepo.AddCategory(category);
        }

        async Task<bool> ICategoryService.DeleteCategory(int id)
        {
            return await categoryRepo.DeleteCategory(id);
        }

        async Task<List<Category>> ICategoryService.GetAllCategories()
        {
            return await categoryRepo.GetAllCategories();
        }

        async Task<Category?> ICategoryService.GetCategoryById(int id)
        {
            return await categoryRepo.GetCategoryById(id);
        }

        async Task<Category?> ICategoryService.UpdateCategory(int id, CategoryDTO data)
        {
            var category = new Category
            {
                CategoryName = data.CategoryName,
                IsActive = data.IsActive
            };
            return await categoryRepo.UpdateCategory(id, category);
        }
    }
}

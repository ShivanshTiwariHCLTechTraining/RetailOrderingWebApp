using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RetailOrdering.API.Repositories.Interfaces;
using RetailOrderingAPI.Models;

namespace RetailOrdering.API.Repositories.Implementations
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly RetailOrderingDbContext dbctxt;

        public CategoryRepository(RetailOrderingDbContext dbctxt)
        {
            this.dbctxt = dbctxt;
        }

        async Task<Category> ICategoryRepository.AddCategory(Category category)
        {
            await dbctxt.Categories.AddAsync(category);
            await dbctxt.SaveChangesAsync();
            return category;
        }

        async Task<bool> ICategoryRepository.DeleteCategory(int id)
        {
            var res = await dbctxt.Categories.FindAsync(id);
            if (res != null)
            {
                dbctxt.Categories.Remove(res);
                await dbctxt.SaveChangesAsync();
                return true;
            }
            return false;
        }

        async Task<List<Category>> ICategoryRepository.GetAllCategories()
        {
            return await dbctxt.Categories.ToListAsync();
        }

        async Task<Category?> ICategoryRepository.GetCategoryById(int id)
        {
            return await dbctxt.Categories.FindAsync(id);
        }

        async Task<Category?> ICategoryRepository.UpdateCategory(int id, Category category)
        {
            var res = await dbctxt.Categories.FindAsync(id);
            if (res != null)
            {
                res.CategoryName = category.CategoryName;
                res.IsActive = category.IsActive;
                await dbctxt.SaveChangesAsync();
                return res;
            }
            return null;
        }
    }
}

using E_commerceProductCatalogs.Domain.Entities;
using E_commerceProductCatalogs.Domain.IRepository;
using Microsoft.EntityFrameworkCore;

namespace E_commerceProductCatalogs.Infrastructure.Data.Repositories;

public class CategoryRepository(ApplicationDbContext dbContext) : ICategoryRepository
{
    public async Task<CategoryModel> CreateCategoryAsync(CategoryModel category)
    {
        await dbContext.Categories.AddAsync(category);
        await dbContext.SaveChangesAsync();
        return category;
    }

    public async Task<CategoryModel> DeleteCategoryAsync(CategoryModel category)
    { 
        dbContext.Remove(category);
        await dbContext.SaveChangesAsync();
        return category;
    }
    
    public async Task<CategoryModel> UpdateCategoryAsync(CategoryModel category)
    { 
        dbContext.Update(category);
        await dbContext.SaveChangesAsync();
        return category;
    }
    
    
    public async Task<CategoryModel> GetByIdAsync(int id)
    {
        return await dbContext.Categories
            .Include(x => x.Products)
            .FirstOrDefaultAsync(x => x.CategoryId == id) ?? throw new InvalidOperationException();
    }

    public async Task<List<CategoryModel>> GetAllCategoryAsync()
    {
        return await dbContext.Categories
            .Order()
            .Include(x => x.Products)
            .ToListAsync();
    }

   
}
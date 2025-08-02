using E_commerceProductCatalogs.Domain.Entities;

namespace E_commerceProductCatalogs.Domain.IRepository;

public interface ICategoryRepository
{
    Task<CategoryModel> CreateCategoryAsync(CategoryModel category);
    Task<CategoryModel> DeleteCategoryAsync(CategoryModel category);
    Task<CategoryModel> GetByIdAsync(int id);
    Task<List<CategoryModel>> GetAllCategoryAsync();
    Task<CategoryModel> UpdateCategoryAsync(CategoryModel category);
}
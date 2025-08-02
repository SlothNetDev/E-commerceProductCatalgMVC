using E_commerceProductCatalogs.Domain.Entities;

namespace E_commerceProductCatalogs.Domain.IRepository;

public interface IProductRepository
{
    Task<ProductModel> CreateProductAsync(ProductModel product);
    Task<ProductModel> DeleteProductAsync(ProductModel product);
    Task<ProductModel> GetByIdAsync(int id);
    Task<List<ProductModel> > GetAllAsync();
    Task<ProductModel> UpdateProductAsync(ProductModel product);
}
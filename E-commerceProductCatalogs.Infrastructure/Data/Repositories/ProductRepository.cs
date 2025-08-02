using E_commerceProductCatalogs.Domain.Entities;
using E_commerceProductCatalogs.Domain.IRepository;
using Microsoft.EntityFrameworkCore;

namespace E_commerceProductCatalogs.Infrastructure.Data.Repositories;

public class ProductRepository(ApplicationDbContext dbContext) : IProductRepository
{
    public async Task<ProductModel> CreateProductAsync(ProductModel product)
    {
        await dbContext.Products.AddAsync(product);
        await dbContext.SaveChangesAsync();
        return product;
    }

    public async Task<ProductModel> DeleteProductAsync(ProductModel product)
    {
        dbContext.Remove(product);
        await dbContext.SaveChangesAsync();
        return product;
    }

    public async Task<ProductModel> GetByIdAsync(int id)
    {
        return await dbContext.Products
            .FirstOrDefaultAsync(x => x.ProductId == id) ?? throw new InvalidOperationException();
    }

    public async Task<List<ProductModel>> GetAllAsync()
    {
        return await dbContext.Products
            .Order()
            .ToListAsync();
    }

    public async Task<ProductModel> UpdateProductAsync(ProductModel product)
    {
        dbContext.Update(product);
        await dbContext.SaveChangesAsync();
        return product;
    }
}
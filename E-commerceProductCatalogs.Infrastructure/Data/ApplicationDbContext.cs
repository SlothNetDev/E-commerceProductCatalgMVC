using E_commerceProductCatalogs.Domain.Entities;
using E_commerceProductCatalogs.Infrastructure.Data.Configuration;
using Microsoft.EntityFrameworkCore;

namespace E_commerceProductCatalogs.Infrastructure.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public virtual DbSet<CategoryModel> Categories { get; set; }
    public virtual DbSet<ProductModel> Products { get; set; }
    public virtual DbSet<ProductImage> ProductImages { get; set; }
    public virtual DbSet<ProductVariant> ProductVariants { get; set; }
    
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        //Apply all configuration
        builder.ApplyConfiguration(new CategoriesConfiguration());
        builder.ApplyConfiguration(new ProductConfiguration());
        builder.ApplyConfiguration(new ProductImageConfiguration());
        builder.ApplyConfiguration(new ProductVariantConfiguration());
    }
}
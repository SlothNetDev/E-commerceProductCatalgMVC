using E_commerceProductCatalogs.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_commerceProductCatalogs.Infrastructure.Data.Configuration;

public class ProductConfiguration : IEntityTypeConfiguration<ProductModel>
{
    public void Configure(EntityTypeBuilder<ProductModel> builder)
    {
        //table name
        builder.ToTable("Product");
        
        //add key
        builder.HasKey(x => x.ProductId);
        
        //add generate key + 1
        builder.Property(x => x.ProductId)
            .ValueGeneratedOnAdd();
        
        //max length of name
        builder.Property(x => x.Name)
            .IsRequired() 
            .HasMaxLength(100);
        
        //max length of description
        builder.Property(x => x.Description)
            .HasMaxLength(1000);
        
        //scale for decimal price and it's required
        builder.Property(x => x.Price)
            .HasPrecision(18, 2)
            .IsRequired();
        
        //set main prices
        builder.ToTable(x => 
            x.HasCheckConstraint("CK_Price", "[Price] <= 1000000"));
        
        //Stock Keeping Unit. It's a unique code used to identify and track your inventory
        builder.Property(x => x.SKU)
            .IsRequired()
            .HasMaxLength(100);
        
        
        //stock limit to 100,000
        builder.ToTable(x => 
            x.HasCheckConstraint("CK_Stock_Quantity", "[StockQuantity] <= 100000"));
        
        //stock is required
        builder.Property(x => x.StockQuantity)
            .IsRequired();
        
        
        //relationship for category to products
        builder.HasOne(x => x.Category) //with one category
            .WithMany(x => x.Products) //with many products
            .HasForeignKey(x => x.CategoryId) //foreignkey the categoryId
            .OnDelete(deleteBehavior: DeleteBehavior.Cascade); //when category delete, the product should follow
        
            
        
    }
}
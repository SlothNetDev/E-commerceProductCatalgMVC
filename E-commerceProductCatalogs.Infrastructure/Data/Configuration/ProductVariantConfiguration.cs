using E_commerceProductCatalogs.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_commerceProductCatalogs.Infrastructure.Data.Configuration;

public class ProductVariantConfiguration :  IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        //table name
        builder.ToTable("Product Variants");
        
        //set key
        builder.HasKey(x => x.ProductVariantId);
        
        builder.Property(x => x.ProductVariantId)
            .ValueGeneratedOnAdd(); // auto add value for id

        builder.Property(x => x.VariantType)
            .IsRequired()
            .HasMaxLength(120); //set 120 limmit
        
        builder.Property(x => x.VariantOption)
            .IsRequired()
            .HasMaxLength(120); //set 120 as limmit 
        
        //price modifier
        builder.Property(x => x.PriceModifier)
            .HasPrecision(18, 2);
        
        builder.ToTable(x => 
            x.HasCheckConstraint("CK_Price_Modifier", "[PriceModifier] <= 100000"));
        
        //stock limit to 100,000
        builder.ToTable(x => 
            x.HasCheckConstraint("CK_Stock_Quantity", "[StockQuantity] <= 100000"));
        
        //relationship
        builder.HasOne(x => x.Product) //with one product
            .WithMany(x => x.Variants) //with many variants
            .HasForeignKey(x => x.ProductId) //set foreignkey
            .OnDelete(DeleteBehavior.Cascade); //when product deleted all variant must deleted too
        


    }
}
using E_commerceProductCatalogs.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_commerceProductCatalogs.Infrastructure.Data.Configuration;

public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        //table name
        builder.ToTable("Product Image");
        
        //set the key
        builder.HasKey(x => x.ProductImageId);
        
        //set an image 
        builder.Property(x => x.ImageUrl)
            .HasMaxLength(2048) //length or url
            .IsRequired();
        
        builder.Property(x => x.AltText)
            .HasMaxLength(1000); //alt text max length
        
        //relationship for product
        builder.HasOne(x => x.Product) //1 product
            .WithMany(x => x.Images) // can add many images
            .HasForeignKey(x => x.ProductId) // set foreignkey
            .OnDelete(DeleteBehavior.Cascade);; //when product was deleted, the images too
        
        

    }
}
using E_commerceProductCatalogs.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_commerceProductCatalogs.Infrastructure.Data.Configuration;

public class CategoriesConfiguration : IEntityTypeConfiguration<CategoryModel>
{
    public void Configure(EntityTypeBuilder<CategoryModel> builder)
    {
        builder.ToTable("Category Table");
        
        builder.HasKey(x => x.CategoryId);
        
        builder.Property(x => x.CategoryId)
            .ValueGeneratedOnAdd();
        
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.ImageUrl)
            .HasMaxLength(2048); //generic max length of image url
        
        //parent category relationship
        builder.HasOne(x => x.ParentCategory) //one parent 
            .WithMany(x => x.SubCategories) // many children
            .HasForeignKey(x => x.ParentCategoryId) //foreignkey itself
            .OnDelete(deleteBehavior: DeleteBehavior.Restrict); //restrict delete
        
        

    }
}
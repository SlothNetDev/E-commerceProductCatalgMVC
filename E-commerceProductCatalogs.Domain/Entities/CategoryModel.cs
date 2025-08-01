namespace E_commerceProductCatalogs.Domain.Entities;

public class CategoryModel
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    
    public string? ImageUrl { get; set; }

    public int? ParentCategoryId { get; set; }
    public CategoryModel? ParentCategory { get; set; }
    
    public List<CategoryModel> SubCategories { get; set; } = new();
    public List<ProductModel> Products { get; set; } = new();
}
namespace E_commerceProductCatalogs.Domain.Entities;

public class ProductModel
{
    public int ProductId { get; set; }
    public string Name { get; set; } = null!;
    
    public string? Description { get; set; }
    public decimal Price { get; set; }
    
    public string SKU { get; set; } = null!;
    
    public int StockQuantity { get; set; }
    
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
    //1 to 1 relationship with category
    public int CategoryId { get; set; }
    public CategoryModel Category { get; set; } = null!;    
    
    //navigation
    public List<ProductImage> Images { get; set; } = new();
    public List<ProductVariant> Variants { get; set; } = new();
}
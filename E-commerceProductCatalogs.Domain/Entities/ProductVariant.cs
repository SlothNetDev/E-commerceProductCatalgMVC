namespace E_commerceProductCatalogs.Domain.Entities;

public class ProductVariant
{
    public int ProductVariantId { get; set; }
    
    public string VariantType { get; set; } = null!;   // e.g., "Size", "Color"
    
    public string VariantOption { get; set; } = null!; // e.g., "Large", "Red"
    
    public decimal PriceModifier { get; set; } = 0;
    
    public int StockQuantity { get; set; }
    
    //relationship 
    public int ProductId { get; set; }
    public ProductModel Product { get; set; } = null!;
}

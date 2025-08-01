namespace E_commerceProductCatalogs.Domain;

public class ProductVariant
{
    public int ProductVariantId { get; set; }
    public int ProductId { get; set; }
    public string Name { get; set; } = null!; // e.g., "Size"
    public string Value { get; set; } = null!; // e.g., "Large"
    public decimal PriceModifier { get; set; } = 0;
    public int StockQuantity { get; set; }

    public ProductModel Product { get; set; } = null!;
}

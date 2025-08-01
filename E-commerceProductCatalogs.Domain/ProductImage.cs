namespace E_commerceProductCatalogs.Domain;

public class ProductImage
{
    public int ProductImageId { get; set; }
    public int ProductId { get; set; }
    public string ImageUrl { get; set; } = null!;
    public bool IsMain { get; set; }
    public string? AltText { get; set; }

    public ProductModel Product { get; set; } = null!;
}

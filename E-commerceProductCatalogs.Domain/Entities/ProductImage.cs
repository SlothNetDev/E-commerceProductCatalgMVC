namespace E_commerceProductCatalogs.Domain.Entities;

public class ProductImage
{
    public int ProductImageId { get; set; }
    public string ImageUrl { get; set; } = null!;
    
    public bool IsMain { get; set; }
    public string? AltText { get; set; }
    
    //relationship for product and productImage
    public int ProductId { get; set; }
    public ProductModel Product { get; set; } = null!;
}

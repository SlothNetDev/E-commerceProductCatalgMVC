using System.ComponentModel.DataAnnotations;

namespace E_commerceProductCatalogs.Application.Features.Products.ProductDto;

public record UpdateProductRequest
{
    [StringLength(100,ErrorMessage = "Product Name cannot be longer than 100 characters")]
    public string? Name { get; init; } 
    
    [StringLength(1000,ErrorMessage = "Product Description cannot be longer than 1000 characters")]
    public string? Description { get; init; }
    
    [MaxLength(1_000_000,ErrorMessage = "Product Price cannot be longer than 1,000,000 characters")]
    public decimal? Price { get; init; }
    
    [StringLength(1000,ErrorMessage = "Product SKU cannot be longer than 1000 characters")]
    public string? SKU { get; init; }
    
    [StringLength(1000,ErrorMessage = "Product SKU cannot be longer than 1000 characters")]
    public int? StockQuantity { get; init; }
    
    [MaxLength(100_000,ErrorMessage = "Product Stock Quantity cannot be longer than 1,000,000 characters")]
    public bool? isAvailable { get; init; } = true;
}
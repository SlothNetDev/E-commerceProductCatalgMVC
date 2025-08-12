using System.ComponentModel.DataAnnotations;

namespace E_commerceProductCatalogs.Application.Features.Products.ProductDto;

public record CreateProductRequest( )
{
    [Required(ErrorMessage = "Product Name is required")]
    [StringLength(100,ErrorMessage = "Product Name cannot be longer than 100 characters")]
    public string Name { get; init; } 
    
    [StringLength(1000,ErrorMessage = "Product Description cannot be longer than 1000 characters")]
    public string? Description { get; init; }
    
    [Required(ErrorMessage = "Product Price is required")]
    [MaxLength(1_000_000,ErrorMessage = "Product Price cannot be longer than 1,000,000 characters")]
    public decimal Price { get; init; }
    
    [Required(ErrorMessage = "Product SKU is required")]
    [StringLength(1000,ErrorMessage = "Product SKU cannot be longer than 1000 characters")]
    public string SKU { get; init; }
    
    [Required(ErrorMessage = "Product Stock Quantity is required")]
    [MaxLength(100_000,ErrorMessage = "Product Stock Quantity cannot be longer than 1,000,000 characters")]
    public int StockQuantity { get; init; }
    
}
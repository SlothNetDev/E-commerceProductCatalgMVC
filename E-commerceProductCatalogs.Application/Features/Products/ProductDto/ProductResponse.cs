using E_commerceProductCatalogs.Domain.Entities;

namespace E_commerceProductCatalogs.Application.Features.Products.ProductDto;

public record ProductResponse(
    int ProductId ,
    string Name ,
    string? Description,
    decimal Price ,
    string SKU ,
    int StockQuant,
    bool IsActive 
    )
{
    public ProductResponse(ProductModel product):this(
        product.ProductId,
        product.Name,
        product.Description,
        product.Price,
        product.SKU,
        product.StockQuantity,
        product.IsActive
        )
    {
    }
}
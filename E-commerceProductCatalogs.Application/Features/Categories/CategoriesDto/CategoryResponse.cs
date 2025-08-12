using E_commerceProductCatalogs.Application.Features.Products.ProductDto;
using E_commerceProductCatalogs.Domain.Entities;

namespace E_commerceProductCatalogs.Application.Features.Categories.CategoriesDto;
/// <summary>
/// Category Response Value
/// </summary>
/// <param name="CategoryId"></param>
/// <param name="Name"></param>
/// <param name="Description"></param>
/// <param name="ImageUrl"></param>
public record CategoryResponse(
    int CategoryId  ,
    string Name,
    string? Description,
    string? ImageUrl 
    )
{
    public CategoryResponse(CategoryModel category) : this(
        category.CategoryId,
        category.Name,
        category.Description,
        category.ImageUrl
        )
    {
    }
};

/// <summary>
/// Category Response Value with Product Response
/// </summary>
/// <param name="CategoryId"></param>
/// <param name="Name"></param>
/// <param name="Description"></param>
/// <param name="ImageUrl"></param>
/// <param name="Products"></param>
public record CategoryResponseWithProduct(
    int CategoryId  ,
    string Name,
    string Description,
    string ImageUrl,
    List<ProductResponse> Products
    );
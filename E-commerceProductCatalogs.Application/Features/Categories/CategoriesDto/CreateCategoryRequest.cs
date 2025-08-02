using System.ComponentModel.DataAnnotations;

namespace E_commerceProductCatalogs.Application.Features.Categories.CategoriesDto;

/// <summary>
/// Category Create Request
/// </summary>
public record CreateCategoryRequest()
{
    [Required(ErrorMessage = "Category Name is required")]
    [StringLength(120)]
    public string Name { get; init; } = null!;
    
    [StringLength(1000, ErrorMessage = "Description Cannot be longer than 1000 characters")]
    public string? Description { get; init; }
    
    [StringLength(2048, ErrorMessage = "Image Url Cannot be longer than 2048 characters")]
    public string? ImageUrl { get; init; }
};
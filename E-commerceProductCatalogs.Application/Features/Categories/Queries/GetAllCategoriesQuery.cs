using E_commerceProductCatalogs.Application.Features.Categories.CategoriesDto;
using E_commerceProductCatalogs.Application.Features.Categories.Commands;
using E_commerceProductCatalogs.Application.Features.Products.ProductDto;
using E_commerceProductCatalogs.Domain.IRepository;
using E_commerceProductCatalogs.Domain.Wrapper;
using MediatR;
using Microsoft.Extensions.Logging;

namespace E_commerceProductCatalogs.Application.Features.Categories.Queries;

public record GetAllCategoriesQuery : IRequest<List<CategoryResponseWithProduct>>, IRequest<ResponseType<List<CategoryResponseWithProduct>>>;

public class GetAllCategoriesQueryHandler(ILogger<CreateCategoryCommandHandler> logger,
    ICategoryRepository dbContext) : IRequestHandler<GetAllCategoriesQuery, ResponseType<List<CategoryResponseWithProduct>>>
{
    public async Task<ResponseType<List<CategoryResponseWithProduct>>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var categories = await  dbContext.GetAllCategoryAsync();

            var categoriesdto = categories
                .Select(c => new CategoryResponseWithProduct(
                    c.CategoryId,
                    c.Name,
                    c.Description ?? string.Empty,
                    c.ImageUrl ?? string.Empty,
                    c.Products.Select(t => new ProductResponse(t)).ToList()))
                .ToList();
            
            if (!categories.Any())
            {
                /*logger.LogInformation("GA_CAT_004: No Categories found for user {ParsedUserId}.", domainUserId);*/
                return ResponseType<List<CategoryResponseWithProduct>>.SuccessResult(
                    new List<CategoryResponseWithProduct>(categoriesdto),
                    "No categories found. Consider creating one.");
            }
        
            /*logger.LogInformation("Successfully retrieved {Count} categories for user {UserId}", 
                categories.Count, domainUserId);*/
                
            return ResponseType<List<CategoryResponseWithProduct>>.SuccessResult(
                categoriesdto,
                "Successfully retrieved all categories.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return ResponseType<List<CategoryResponseWithProduct>>.Fail(
                "Failed to retrieve categories. Please try again later.");
        }
    }
}
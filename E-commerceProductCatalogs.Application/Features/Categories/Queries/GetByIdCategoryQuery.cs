using E_commerceProductCatalogs.Application.Features.Categories.CategoriesDto;
using E_commerceProductCatalogs.Application.Features.Categories.Commands;
using E_commerceProductCatalogs.Domain.IRepository;
using E_commerceProductCatalogs.Domain.Wrapper;
using MediatR;
using Microsoft.Extensions.Logging;

namespace E_commerceProductCatalogs.Application.Features.Categories.Queries;

public record GetByIdCategoryQuery(int id) : IRequest<ResponseType<CategoryResponse>>;

public class GetByIdCategoryQueryHandler(ILogger<CreateCategoryCommandHandler> logger,
    ICategoryRepository dbContext) : IRequestHandler<GetByIdCategoryQuery, ResponseType<CategoryResponse>>
{
    public async Task<ResponseType<CategoryResponse>> Handle(GetByIdCategoryQuery request, CancellationToken cancellationToken)
    {
        
        try
        {
            if (request.id == 0 || request.id < 0)
            {
                return ResponseType<CategoryResponse>.Fail(
                    "Id must be greater than or equal to zero, Id Don't exist");
            }
            var category = await dbContext.GetByIdAsync(request.id);
            /*logger.LogInformation("Successfully Get task {categoryId}", userDomain.UserId);*/

            return ResponseType<CategoryResponse>.SuccessResult(
                new CategoryResponse(category),
                "Task retrieved successfully");
            
        }
        catch (Exception ex)
        {
            /*logger.LogError(ex, "Error retrieving task {categoryId}", userDomain.UserId);*/
            return ResponseType<CategoryResponse>.Fail(
                ex.Message,
                "Failed to delete Category");
        }
    }
}

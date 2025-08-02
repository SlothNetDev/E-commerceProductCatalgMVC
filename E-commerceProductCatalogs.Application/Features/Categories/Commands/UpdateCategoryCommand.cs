using E_commerceProductCatalogs.Application.Features.Categories.CategoriesDto;
using E_commerceProductCatalogs.Domain.IRepository;
using E_commerceProductCatalogs.Domain.Wrapper;
using MediatR;
using Microsoft.Extensions.Logging;

namespace E_commerceProductCatalogs.Application.Features.Categories.Commands;

public record UpdateCategoryCommand(UpdateCategoryRequest dtoRequest) : IRequest<ResponseType<CategoryResponse>>;

public class UpdateCategoryCommandHandler(ILogger<CreateCategoryCommandHandler> logger,
    ICategoryRepository dbContext) : IRequestHandler<UpdateCategoryCommand, ResponseType<CategoryResponse>>
{
    public async Task<ResponseType<CategoryResponse>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var getbyId = await dbContext.GetByIdAsync(request.dtoRequest.CategoryId);
            
            getbyId.Name = request.dtoRequest.Name ?? string.Empty;
            getbyId.Description = request.dtoRequest.Description;
            getbyId.ImageUrl = request.dtoRequest.ImageUrl;

            await dbContext.UpdateCategoryAsync(getbyId);
            
            /*logger.LogInformation("Category {categoryId} updated successfully by user {userId}",
                categoryToUpdate.Id, categoryToUpdate.UserId);*/
            return ResponseType<CategoryResponse>.SuccessResult(
                new CategoryResponse(getbyId),
                "Category updated successfully");
        }
        catch (Exception ex)
        {
            /*logger.LogError(ex, "Failed to update category {categoryId}", request.dto.Id);*/
            return ResponseType<CategoryResponse>.Fail(
                ex.Message,
                "Failed to update category");
        }
    }
} 


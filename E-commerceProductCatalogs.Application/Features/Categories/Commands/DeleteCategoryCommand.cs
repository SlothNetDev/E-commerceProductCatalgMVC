using E_commerceProductCatalogs.Application.Features.Categories.CategoriesDto;
using E_commerceProductCatalogs.Domain.IRepository;
using E_commerceProductCatalogs.Domain.Wrapper;
using MediatR;
using Microsoft.Extensions.Logging;

namespace E_commerceProductCatalogs.Application.Features.Categories.Commands;

public record DeleteCategoryCommand(int id) : IRequest<ResponseType<CategoryResponse>>;

public class DeleteCategoryCommandHandler(ILogger<CreateCategoryCommandHandler> logger,
    ICategoryRepository dbContext) : IRequestHandler<DeleteCategoryCommand, ResponseType<CategoryResponse>>
{
    public async Task<ResponseType<CategoryResponse>> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var categoryDelete = dbContext.GetByIdAsync(request.id).Result;
            
            await dbContext.DeleteCategoryAsync(categoryDelete);
            /*logger.LogInformation("Successfully deleted category {categoryId}", categoryToDelete);*/
            return ResponseType<CategoryResponse>.SuccessResult(
                new CategoryResponse(categoryDelete),
                "Category deleted successfully");
        }
        catch (Exception ex)
        {
            /*logger.LogError(ex, "Error deleting category {categoryId}", categoryToDelete);*/
            return ResponseType<CategoryResponse>.Fail(
                ex.Message,
                "Failed to delete category");
        }
    }
}
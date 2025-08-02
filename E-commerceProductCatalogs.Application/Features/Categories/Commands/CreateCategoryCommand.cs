using E_commerceProductCatalogs.Application.Features.Categories.CategoriesDto;
using E_commerceProductCatalogs.Domain.Entities;
using E_commerceProductCatalogs.Domain.IRepository;
using E_commerceProductCatalogs.Domain.Wrapper;
using MediatR;
using Microsoft.Extensions.Logging;

namespace E_commerceProductCatalogs.Application.Features.Categories.Commands;

public record CreateCategoryCommand(CreateCategoryRequest dtoRequest) : IRequest<ResponseType<CategoryResponse>>;

public class CreateCategoryCommandHandler(ILogger<CreateCategoryCommandHandler> logger,
    ICategoryRepository dbContext) : IRequestHandler<CreateCategoryCommand, ResponseType<CategoryResponse>>
{
    public async Task<ResponseType<CategoryResponse>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var create = new CategoryModel
            {
                Name = request.dtoRequest.Name,
                Description = request.dtoRequest.Description,
                ImageUrl = request.dtoRequest.ImageUrl
            };
            await dbContext.CreateCategoryAsync(create);
            
            return ResponseType<CategoryResponse>.SuccessResult(
                new CategoryResponse(create),
                "Category created successfully");
        }
        catch (Exception ex)
        {
            /*logger.LogError(ex, "Failed to create category for user {userId}", userDomainId);*/
            return ResponseType<CategoryResponse>.Fail(
                ex.Message, 
                "Failed to create category");
        }
    }
}
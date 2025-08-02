/*using E_commerceProductCatalogs.Application.Features.Categories.CategoriesDto;
using E_commerceProductCatalogs.Application.Features.Categories.Commands;
using E_commerceProductCatalogs.Domain.IRepository;
using E_commerceProductCatalogs.Domain.Wrapper;
using MediatR;
using Microsoft.Extensions.Logging;

namespace E_commerceProductCatalogs.Application.Features.Categories.Queries;

public record GetAllCategoriesQuery : IRequest<ResponseType<CategoryResponse>>;

public class getAllCategoriesQueryHandler(ILogger<CreateCategoryCommandHandler> logger,
    ICategoryRepository dbContext) : IRequestHandler<GetAllCategoriesQuery, ResponseType<CategoryResponse>>
{
    public async Task<ResponseType<CategoryResponse>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var categories = dbContext.GetAllCategoryAsync().Result;
            
            var categoriesDto = categories
                .Select(x => CategoryResponse(
                    x.CategoryId))
        }
    }
}*/
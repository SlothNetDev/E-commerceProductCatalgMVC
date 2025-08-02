using System.Diagnostics;
using E_commerceProductCatalogs.Application.Features.Categories.CategoriesDto;
using E_commerceProductCatalogs.Application.Features.Categories.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace E_commerceProductCatalogs.ClientApp.Controllers;

public class CategoriesController(ILogger<CategoriesController> _logger,
    IMediator mediator) : Controller
{
    public IActionResult Index()
    {
        return View();
    }
    
    
    [HttpGet]
    public IActionResult CreateCategory()
    {
        return View();
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateCategoryAsync(CreateCategoryRequest request)
    {
        var result = await mediator.Send(new CreateCategoryCommand(request));
        if(!ModelState.IsValid)
        {
            return RedirectToAction(nameof(Index));
        }
        return View(result);
    }
}
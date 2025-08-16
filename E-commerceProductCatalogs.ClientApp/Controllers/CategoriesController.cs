using E_commerceProductCatalogs.Application.Features.Categories.CategoriesDto;
using E_commerceProductCatalogs.Application.Features.Categories.Commands;
using E_commerceProductCatalogs.Application.Features.Categories.Queries;
using Microsoft.AspNetCore.Mvc;
using E_commerceProductCatalogs.Infrastructure.Data;
using MediatR;

namespace E_commerceProductCatalogs.ClientApp.Controllers
{
      public class CategoriesController(ApplicationDbContext context,
        IMediator mediator) : Controller
    {
        // GET: Categories
        public async Task<IActionResult> Index()
        {
            var result = await mediator.Send(new GetAllCategoriesQuery());
            return View(result.Data);
        }

        // GET: Categories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            var result = await mediator.Send(new GetByIdCategoryQuery(id.Value));
            return View(result.Data);
        }

        // GET: Categories/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Categories/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCategoryRequest request)
        {
            if (ModelState.IsValid)
            {
                var result = await mediator.Send(new CreateCategoryCommand(request));
                return RedirectToAction(nameof(Index));
            }
            return View(request);
        }

        // GET: Categories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            var result = await mediator.Send(new GetByIdCategoryQuery(id.Value));
            if (!result.Success)
                return NotFound();

            var update = new UpdateCategoryRequest
            {
                CategoryId = result.Data.CategoryId,
                Name = result.Data.Name,
                Description = result.Data.Description,
                ImageUrl = result.Data.ImageUrl
            };
            return View(update);
        }

        // POST: Categories/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateCategoryRequest request)
        {
            if (ModelState.IsValid)
            {
                await mediator.Send(new UpdateCategoryCommand(request));
                return RedirectToAction(nameof(Index));
            }
            return View(request);
        }

        // GET: Categories/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await mediator.Send(new GetByIdCategoryQuery(id));
            if (!result.Success)
            {
                return NotFound();
            }
            return View(result.Data);
        }

        // POST: Categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result =  await mediator.Send(new DeleteCategoryCommand(id));
            return RedirectToAction(nameof(Index));
        }

        private bool CategoryModelExists(int id)
        {
            return context.Categories.Any(e => e.CategoryId == id);
        }
    }
}

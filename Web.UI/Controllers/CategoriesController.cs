using CORE.Abstracts.IServices;
using Microsoft.AspNetCore.Mvc;
namespace Web.UI.Controllers
{
    public class CategoriesController : AdminController
    {
        private readonly ICategoryService service;

        public CategoriesController(ICategoryService service)
        {
            this.service = service;
        }

        public IActionResult Index()
        {
            var categories = service.GetCategories();
            return View(categories);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return RedirectWithError("Kategori adı boş olamaz.");
            }
            var reply = await service.CreateCategoryAsync(name.Trim());
            ShowErrorIfFailed(reply);
            return RedirectToAction("Index");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return RedirectWithError("Kategori adı boş olamaz.");
            }
            var reply = await service.UpdateCategoryAsync(id, name.Trim());
            ShowErrorIfFailed(reply);
            return RedirectToAction("Index");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var reply = await service.DeleteCategoryAsync(id);
            ShowErrorIfFailed(reply);
            return RedirectToAction("Index");
        }
    }
}

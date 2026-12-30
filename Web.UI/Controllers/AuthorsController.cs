using CORE.Abstracts.IServices;
using Microsoft.AspNetCore.Mvc;
namespace Web.UI.Controllers
{
    public class AuthorsController : AdminController
    {
        private readonly IAuthorService service;
        public AuthorsController(IAuthorService service)
        {
            this.service = service;
        }

        public IActionResult Index()
        {
            var authors = service.GetAuthors();
            return View(authors);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string fullName, string? biography)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                return RedirectWithError("Yazar adı boş olamaz.");
            }
            var reply = await service.CreateAuthorAsync(fullName.Trim(), biography?.Trim());
            ShowErrorIfFailed(reply);
            return RedirectToAction("Index");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, string fullName, string? biography)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                return RedirectWithError("Yazar adı boş olamaz.");
            }
            var reply = await service.UpdateAuthorAsync(id, fullName.Trim(), biography?.Trim());
            ShowErrorIfFailed(reply);
            return RedirectToAction("Index");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var reply = await service.DeleteAuthorAsync(id);
            ShowErrorIfFailed(reply);
            return RedirectToAction("Index");
        }
    }
}

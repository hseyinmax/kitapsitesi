using CORE.Abstracts.IServices;
using Microsoft.AspNetCore.Mvc;
namespace Web.UI.Controllers
{
    public class PublishersController : AdminController
    {
        private readonly IPublisherService service;
        public PublishersController(IPublisherService service)
        {
            this.service = service;
        }

        public IActionResult Index()
        {
            var publishers = service.GetPublishers();
            return View(publishers);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return RedirectWithError("Yayınevi adı boş olamaz.");
            }

            var reply = await service.CreatePublisherAsync(name.Trim());
            ShowErrorIfFailed(reply);
            return RedirectToAction("Index");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return RedirectWithError("Yayınevi adı boş olamaz.");
            }
            var reply = await service.UpdatePublisherAsync(id, name.Trim());
            ShowErrorIfFailed(reply);
            return RedirectToAction("Index");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var reply = await service.DeletePublisherAsync(id);
            ShowErrorIfFailed(reply);
            return RedirectToAction("Index");
        }
    }
}

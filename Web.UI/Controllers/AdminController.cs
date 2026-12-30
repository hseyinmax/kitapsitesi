using CORE.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.UI.Controllers
{
    [Authorize(Roles = "Admin")]
    public abstract class AdminController : Controller
    {
        protected IActionResult RedirectWithError(string message)
        {
            TempData["Error"] = message;
            return RedirectToAction("Index");
        }

        protected void ShowErrorIfFailed(Reply reply)
        {
            if (!reply.IsSuccess)
            {
                TempData["Error"] = reply.Message;
            }
        }
    }
}

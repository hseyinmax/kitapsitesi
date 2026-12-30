using System.Security.Claims;
using CORE.Abstracts.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.UI.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly IOrderService service;

        public OrdersController(IOrderService service)
        {
            this.service = service;
        }

        public IActionResult Index()
        {
            var orders = User.IsInRole("Admin")
                ? service.GetOrders()
                : service.GetOrdersByUser(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return View(orders);
        }
    }
}

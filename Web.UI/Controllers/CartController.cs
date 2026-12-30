using System.Security.Claims;
using System.Text.Json;
using CORE.Abstracts.IServices;
using CORE.Concretes.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.UI.Controllers
{
    public class CartController : Controller
    {
        private readonly IBookService bookService;
        private readonly IOrderService orderService;

        public CartController(IBookService bookService, IOrderService orderService)
        {
            this.bookService = bookService;
            this.orderService = orderService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await GetItemsAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int id)
        {
            var book = await bookService.GetBookAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            var cart = GetCart();
            int quantity = 1;
            if (cart.ContainsKey(id))
                quantity = cart[id] + 1;

            if (quantity > book.Stock)
            {
                TempData["Error"] = "Stokta bu kadar kitap yok.";
            }
            else
            {
                cart[id] = quantity;
                SaveCart(cart);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Decrease(int id)
        {
            var cart = GetCart();
            if (cart.TryGetValue(id, out var quantity))
            {
                if (quantity > 1) cart[id] = quantity - 1;
                else cart.Remove(id);
                SaveCart(cart);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int id)
        {
            var cart = GetCart();
            cart.Remove(id);
            SaveCart(cart);
            return RedirectToAction("Index");
        }

        [Authorize]
        public async Task<IActionResult> Checkout()
        {
            var items = await GetItemsAsync();
            if (items.Count == 0)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Items = items;
            return View(new OrderCreateDto { Total = items.Sum(i => i.TotalPrice) });
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(OrderCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Items = await GetItemsAsync();
                return View(dto);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var reply = await orderService.CreateOrderAsync(userId, dto, GetCart());
            if (!reply.IsSuccess)
            {
                TempData["Error"] = reply.Message;
                return RedirectToAction("Index");
            }

            SaveCart([]);
            TempData["Success"] = "Siparişiniz alındı, teşekkürler.";
            return RedirectToAction("Index", "Orders");
        }

        private async Task<List<CartItemDto>> GetItemsAsync()
        {
            var cart = GetCart();
            var items = new List<CartItemDto>();
            foreach (var (bookId, quantity) in cart)
            {
                var book = await bookService.GetBookAsync(bookId);
                if (book != null)
                    items.Add(new CartItemDto { Book = book, Quantity = quantity });
            }

            // Satıştan kalkan kitapları oturumdan da çıkar.
            if (items.Count < cart.Count)
                SaveCart(items.ToDictionary(i => i.Book.Id, i => i.Quantity));

            return items;
        }

        private Dictionary<int, int> GetCart()
        {
            var json = HttpContext.Session.GetString("cart");
            if (json == null) return new Dictionary<int, int>();
            return JsonSerializer.Deserialize<Dictionary<int, int>>(json)!;
        }

        private void SaveCart(Dictionary<int, int> cart)
        {
            HttpContext.Session.SetString("cart", JsonSerializer.Serialize(cart));
        }
    }
}

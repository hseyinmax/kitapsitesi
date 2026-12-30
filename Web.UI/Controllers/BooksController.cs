using CORE.Abstracts.IServices;
using CORE.Concretes.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.UI.Controllers
{
    public class BooksController : AdminController
    {
        private readonly IBookService bookService;
        private readonly IAuthorService authorService;
        private readonly IPublisherService publisherService;
        private readonly ICategoryService categoryService;

        public BooksController(IBookService bookService, IAuthorService authorService, IPublisherService publisherService, ICategoryService categoryService)
        {
            this.bookService = bookService;
            this.authorService = authorService;
            this.publisherService = publisherService;
            this.categoryService = categoryService;
        }

        public IActionResult Index()
        {
            var books = bookService.GetBooks();
            return View(books);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var book = await bookService.GetBookAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        public IActionResult Create()
        {
            FillLists();
            return View(new BookCreateDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookCreateDto dto)
        {
            if (ModelState.IsValid)
            {
                var reply = await bookService.CreateBookAsync(dto);
                if (reply.IsSuccess)
                {
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", reply.Message);
            }

            FillLists();
            return View(dto);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var book = await bookService.GetBookAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            FillLists();
            return View(new BookEditDto
            {
                Id = book.Id,
                Title = book.Title,
                Description = book.Description,
                Isbn = book.Isbn,
                CoverImageUrl = book.CoverImageUrl,
                PageCount = book.PageCount,
                Price = book.Price,
                DiscountRate = book.DiscountRate,
                Stock = book.Stock,
                LoadedStock = book.Stock,
                AuthorId = book.AuthorId,
                PublisherId = book.PublisherId,
                CategoryId = book.CategoryId
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(BookEditDto dto)
        {
            if (ModelState.IsValid)
            {
                var reply = await bookService.UpdateBookAsync(dto);
                if (reply.IsSuccess)
                {
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", reply.Message);
            }

            FillLists();
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var reply = await bookService.DeleteBookAsync(id);
            ShowErrorIfFailed(reply);
            return RedirectToAction("Index");
        }

        private void FillLists()
        {
            ViewBag.Authors = new SelectList(authorService.GetAuthors(), "Id", "FullName");
            ViewBag.Publishers = new SelectList(publisherService.GetPublishers(), "Id", "Name");
            ViewBag.Categories = new SelectList(categoryService.GetCategories(), "Id", "Name");
        }
    }
}

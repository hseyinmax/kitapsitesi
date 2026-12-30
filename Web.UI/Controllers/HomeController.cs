using System.Diagnostics;
using CORE.Abstracts.IServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Web.UI.Models;

namespace Web.UI.Controllers;

public class HomeController : Controller
{
    private readonly IBookService bookService;
    private readonly ICategoryService categoryService;

    public HomeController(IBookService bookService, ICategoryService categoryService)
    {
        this.bookService = bookService;
        this.categoryService = categoryService;
    }

    public IActionResult Index(string? search, int? categoryId)
    {
        ViewBag.Search = search;
        ViewBag.Categories = new SelectList(categoryService.GetCategories(), "Id", "Name", categoryId);

        var books = bookService.SearchBooks(search, categoryId);
        return View(books);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
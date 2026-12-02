using Catalogue.Metier.Services;
using Microsoft.AspNetCore.Mvc;

namespace Catalogue.Web.Controllers
{
    public class CategoryController : Controller
    {
        private readonly CategoryService _categoryService;

        public CategoryController(CategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}

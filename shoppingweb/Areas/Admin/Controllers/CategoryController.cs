using Microsoft.AspNetCore.Mvc;

namespace shoppingweb.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
} 
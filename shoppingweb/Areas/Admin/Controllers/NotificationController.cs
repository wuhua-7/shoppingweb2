using Microsoft.AspNetCore.Mvc;

namespace shoppingweb.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class NotificationController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
} 
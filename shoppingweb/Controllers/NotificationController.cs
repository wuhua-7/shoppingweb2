using Microsoft.AspNetCore.Mvc;

namespace shoppingweb.Controllers
{
    public class NotificationController : Controller
    {
        public IActionResult Index()
        {
            // 這裡可以傳遞通知資料給 View
            return View();
        }
    }
} 
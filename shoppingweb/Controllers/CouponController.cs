using Microsoft.AspNetCore.Mvc;

namespace shoppingweb.Controllers
{
    public class CouponController : Controller
    {
        public IActionResult Index()
        {
            // 可依需求擴充優惠券資料來源
            return View();
        }
    }
} 
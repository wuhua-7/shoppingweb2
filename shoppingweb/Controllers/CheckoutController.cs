using Microsoft.AspNetCore.Mvc;
using shoppingweb.Models;

namespace shoppingweb.Controllers
{
    public class CheckoutController : Controller
    {
        public IActionResult Checkout()
        {
            // 這裡可擴充點數折抵、結帳流程
            return View();
        }
    }
} 
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using shoppingweb.Data;
using shoppingweb.Models;

namespace shoppingweb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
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

        // 測試資料庫連線
        public async Task<IActionResult> TestDatabase()
        {
            try
            {
                // 測試資料庫連線
                await _context.Database.CanConnectAsync();
                
                // 檢查 Identity 資料表是否存在
                var userCount = await _context.Users.CountAsync();
                
                ViewBag.Message = $"資料庫連線成功！目前有 {userCount} 個使用者。";
                ViewBag.Success = true;
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"資料庫連線失敗：{ex.Message}";
                ViewBag.Success = false;
            }
            
            return View();
        }
    }
}

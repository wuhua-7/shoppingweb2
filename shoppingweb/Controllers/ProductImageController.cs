using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using shoppingweb.Data;
using shoppingweb.Models;

namespace shoppingweb.Controllers
{
    public class ProductImageController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ProductImageController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int productId)
        {
            var images = await _context.ProductImages.Where(pi => pi.ProductId == productId).ToListAsync();
            ViewBag.ProductId = productId;
            return View(images);
        }
    }
} 
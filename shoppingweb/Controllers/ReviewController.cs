using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using shoppingweb.Data;
using shoppingweb.Models;

namespace shoppingweb.Controllers
{
    public class ReviewController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        public ReviewController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(int productId)
        {
            var reviews = await _context.Reviews.Include(r => r.User).Where(r => r.ProductId == productId).ToListAsync();
            ViewBag.ProductId = productId;
            return View(reviews);
        }

        [HttpPost]
        public async Task<IActionResult> Create(int productId, int rating, string comment)
        {
            var userId = _userManager.GetUserId(User)!;
            var review = new Review
            {
                ProductId = productId,
                UserId = userId,
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.Now
            };
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { productId });
        }
    }
} 
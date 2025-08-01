using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using shoppingweb.Data;
using System.Threading.Tasks;

namespace shoppingweb.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PointController : Controller
    {
        private readonly ApplicationDbContext _context;
        public PointController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
} 
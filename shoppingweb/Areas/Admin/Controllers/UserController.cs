using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using shoppingweb.Models;
using System.Threading.Tasks;

namespace shoppingweb.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        public UserController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var users = _userManager.Users;
            return View(users);
        }
    }
} 
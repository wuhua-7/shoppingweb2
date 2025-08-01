using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using shoppingweb.Data;
using shoppingweb.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace shoppingweb.Controllers
{
    public class UserController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        public UserController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");
            return View(user);
        }

        public async Task<IActionResult> Orders()
        {
            var userId = _userManager.GetUserId(User)!;
            var orders = await _context.Orders.Where(o => o.UserId == userId).ToListAsync();
            return View(orders);
        }

        public async Task<IActionResult> Points()
        {
            var userId = _userManager.GetUserId(User)!;
            var points = await _context.PointTransactions.Where(p => p.UserId == userId).ToListAsync();
            return View(points);
        }

        [HttpGet]
        public async Task<IActionResult> EditUserName()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");
            return View(model: user.UserName);
        }

        [HttpPost]
        public async Task<IActionResult> EditUserName(string newUserName)
        {
            if (string.IsNullOrWhiteSpace(newUserName))
            {
                ModelState.AddModelError("", "請輸入新的帳號名稱");
                return View(model: newUserName);
            }
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");
            // 檢查名稱是否重複
            var exist = await _userManager.FindByNameAsync(newUserName);
            if (exist != null && exist.Id != user.Id)
            {
                ModelState.AddModelError("", "此帳號名稱已被註冊");
                return View(model: newUserName);
            }
            user.UserName = newUserName;
            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "帳號名稱已更新！";
                return RedirectToAction("Profile");
            }
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);
            return View(model: newUserName);
        }

        [HttpPost]
        public async Task<IActionResult> UploadAvatar(string croppedAvatar)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");
            if (string.IsNullOrEmpty(croppedAvatar))
            {
                TempData["ErrorMessage"] = "請選擇並裁剪圖片";
                return RedirectToAction("Profile");
            }
            // 解析 base64
            var base64Data = croppedAvatar.Substring(croppedAvatar.IndexOf(",") + 1);
            var bytes = Convert.FromBase64String(base64Data);
            var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/avatars");
            if (!Directory.Exists(uploads))
                Directory.CreateDirectory(uploads);
            var fileName = $"{user.Id}_{DateTime.Now.Ticks}.jpg";
            var filePath = Path.Combine(uploads, fileName);
            await System.IO.File.WriteAllBytesAsync(filePath, bytes);
            user.Avatar = $"/uploads/avatars/{fileName}";
            await _userManager.UpdateAsync(user);
            TempData["SuccessMessage"] = "頭像已更新！";
            return RedirectToAction("Profile");
        }
    }
} 
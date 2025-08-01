using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using shoppingweb.Models;
using System.Threading.Tasks;

namespace shoppingweb.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        
        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string account, string password)
        {
            if (string.IsNullOrEmpty(account) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "請輸入帳號名稱/Email 和密碼");
                return View();
            }
            // 判斷是 Email 還是帳號名稱
            string? userName = account;
            if (account.Contains("@"))
            {
                var userByEmail = await _userManager.FindByEmailAsync(account);
                if (userByEmail != null && !string.IsNullOrEmpty(userByEmail.UserName))
                    userName = userByEmail.UserName;
                else
                    userName = null;
            }
            if (string.IsNullOrEmpty(userName))
            {
                ModelState.AddModelError("", "帳號不存在或格式錯誤");
                return View();
            }
            var result = await _signInManager.PasswordSignInAsync(userName, password, false, false);
            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Product");
            }
            ModelState.AddModelError("", "登入失敗，請檢查帳號名稱/Email 和密碼");
            return View();
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(string userName, string email, string password, string confirmPassword)
        {
            // 基本驗證
            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "請填寫所有必填欄位");
                return View();
            }
            if (password != confirmPassword)
            {
                ModelState.AddModelError("", "密碼與確認密碼不符");
                return View();
            }
            // 檢查 Email 是否已存在
            var existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser != null)
            {
                ModelState.AddModelError("", "此 Email 已被註冊");
                return View();
            }
            // 檢查 UserName 是否已存在
            var existingUserName = await _userManager.FindByNameAsync(userName);
            if (existingUserName != null)
            {
                ModelState.AddModelError("", "此帳號名稱已被註冊");
                return View();
            }
            // 建立新使用者
            var user = new ApplicationUser 
            { 
                UserName = userName, 
                Email = email,
                EmailConfirmed = true // 簡化流程，直接確認 Email
            };
            var result = await _userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                // 註冊成功，自動登入
                await _signInManager.SignInAsync(user, isPersistent: false);
                TempData["SuccessMessage"] = "註冊成功！歡迎加入我們。";
                return RedirectToAction("Index", "Product");
            }
            // 註冊失敗，顯示詳細錯誤
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
} 
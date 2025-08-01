using Microsoft.AspNetCore.Identity;

namespace shoppingweb.Models
{
    public class ApplicationUser : IdentityUser
    {
        public int Points { get; set; }
        public string? Address { get; set; }
        public string? Avatar { get; set; } // 頭像圖片路徑
        // 可擴充自訂欄位
    }
} 
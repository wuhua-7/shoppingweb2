using System;
using System.Collections.Generic;

namespace shoppingweb.Models
{
    public class Coupon
    {
        public int Id { get; set; }
        public string Code { get; set; } = default!;
        public decimal DiscountAmount { get; set; }
        public DateTime ExpiryDate { get; set; }
        public ICollection<UserCoupon> UserCoupons { get; set; } = default!;
    }
    public class UserCoupon
    {
        public int Id { get; set; }
        public string UserId { get; set; } = default!;
        public ApplicationUser User { get; set; } = default!;
        public int CouponId { get; set; }
        public Coupon Coupon { get; set; } = default!;
        public bool IsUsed { get; set; }
    }
} 
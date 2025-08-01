using System;
using System.Collections.Generic;

namespace shoppingweb.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; } = default!;
        public ApplicationUser User { get; set; } = default!;
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = default!;
        public ICollection<OrderDetail> OrderDetails { get; set; } = default!;
    }
} 
using System;

namespace shoppingweb.Models
{
    public class PointTransaction
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }
        public int Points { get; set; }
        public string? Description { get; set; }
        public DateTime TransactionDate { get; set; }
    }
} 
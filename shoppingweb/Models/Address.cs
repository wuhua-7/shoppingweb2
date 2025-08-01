namespace shoppingweb.Models
{
    public class Address
    {
        public int Id { get; set; }
        public string UserId { get; set; } = default!;
        public ApplicationUser User { get; set; } = default!;
        public string Recipient { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string FullAddress { get; set; } = default!;
        public bool IsDefault { get; set; }
    }
} 
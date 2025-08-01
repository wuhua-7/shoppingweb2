namespace shoppingweb.Models
{
    public class ProductImage
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; } = default!;
        public string ImageUrl { get; set; } = default!;
    }
} 
namespace nyatproje.Models
{
    public class CompositeProduct : Product
    {
        // Bir ürün, başka ürünlerden oluşabilir
        public List<Product> Components { get; set; } = new();
    }
}
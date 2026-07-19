namespace nyatproje.Models
{
    // Bir siparişin içindeki tek bir ürün satırını temsil eder.
    public class OrderItem
    {
        public int Id { get; set; }

        public string ProductName { get; set; } = "";

        public decimal PriceAtPurchase { get; set; }

        public int Quantity { get; set; }

        public int OrderId { get; set; }
    }
}
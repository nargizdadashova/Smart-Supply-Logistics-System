namespace nyatproje.Models
{
    public class Shipment
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

      
        public string CargoCompany { get; set; } = "";

        public string TrackingNumber { get; set; } = "";

        public double Price { get; set; }
    }
}
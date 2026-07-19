namespace nyatproje.Models
{
    public enum Role
    {
        Admin,
        WarehouseStaff,
        Customer,
        Courier
    }

    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Email { get; set; } = "";

        public string Password { get; set; } = "";

        public Role Role { get; set; }
    }
}
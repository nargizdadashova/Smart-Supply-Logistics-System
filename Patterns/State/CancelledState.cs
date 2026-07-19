using nyatproje.Models;

namespace nyatproje.Patterns.State
{
    public class CancelledState : IOrderState
    {
        public void Next(Order order) { }

        public void Cancel(Order order) { }

        public string GetStatus() => "Cancelled";
    }
}
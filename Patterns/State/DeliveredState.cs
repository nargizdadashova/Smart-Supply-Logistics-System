using nyatproje.Models;

namespace nyatproje.Patterns.State
{
    public class DeliveredState : IOrderState
    {
        public void Next(Order order)
        {
            // son durum
        }

        public void Cancel(Order order)
        {
            // cancel olunamaz
        }

        public string GetStatus() => "Delivered";
    }
}
using nyatproje.Models;

namespace nyatproje.Patterns.State
{
    public class ShippedState : IOrderState
    {
        public void Next(Order order)
        {
            order.SetState(new DeliveredState());
        }

        public void Cancel(Order order)
        {
            order.SetState(new ReturnedState());
        }

        public string GetStatus() => "Shipped";
    }
}
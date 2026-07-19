using nyatproje.Models;

namespace nyatproje.Patterns.State
{
    public class InPreparationState : IOrderState
    {
        public void Next(Order order)
        {
            order.SetState(new ShippedState());
        }

        public void Cancel(Order order)
        {
            order.SetState(new CancelledState());
        }

        public string GetStatus() => "In Preparation";
    }
}
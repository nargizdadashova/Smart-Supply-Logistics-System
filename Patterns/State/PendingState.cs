using nyatproje.Models;

namespace nyatproje.Patterns.State
{
    public class PendingState : IOrderState
    {
        public void Next(Order order)
        {
            order.SetState(new ApprovedState());
        }

        public void Cancel(Order order)
        {
            order.SetState(new CancelledState());
        }

        public string GetStatus() => "Pending";
    }
}
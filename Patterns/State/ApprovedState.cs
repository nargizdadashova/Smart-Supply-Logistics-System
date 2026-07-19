using nyatproje.Models;

namespace nyatproje.Patterns.State
{
    public class ApprovedState : IOrderState
    {
        public void Next(Order order)
        {
            order.SetState(new InPreparationState());
        }

        public void Cancel(Order order)
        {
            order.SetState(new CancelledState());
        }

        public string GetStatus() => "Approved";
    }
}
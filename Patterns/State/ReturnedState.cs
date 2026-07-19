using nyatproje.Models;

namespace nyatproje.Patterns.State
{
    public class ReturnedState : IOrderState
    {
        public void Next(Order order) { }

        public void Cancel(Order order) { }

        public string GetStatus() => "Returned";
    }
}
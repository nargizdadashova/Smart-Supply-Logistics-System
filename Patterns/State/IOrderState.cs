using nyatproje.Models;

namespace nyatproje.Patterns.State
{
    public interface IOrderState
    {
        void Next(Order order);
        void Cancel(Order order);
        string GetStatus();
    }
}
namespace nyatproje.Patterns.Strategy
{
    public interface IPaymentStrategy
    {
        // Ödeme işlemini gerçekleştiren metod
        void Pay(decimal amount);
    }
}

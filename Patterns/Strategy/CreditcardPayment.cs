using nyatproje.Patterns.Singleton;

namespace nyatproje.Patterns.Strategy
{
    public class CreditCardPayment : IPaymentStrategy
    {
        public void Pay(decimal amount)
        {
            Logger.GetInstance().Log($"{amount} TL kredi kartı ile ödendi.");
        }
    }
}
using nyatproje.Patterns.Singleton;

namespace nyatproje.Patterns.Strategy
{
    public class CryptoPayment: IPaymentStrategy
    {
        public void Pay(decimal amount)
        {
            Logger.GetInstance().Log($"{amount} TL kripto ile ödendi.");
        }
    }
}
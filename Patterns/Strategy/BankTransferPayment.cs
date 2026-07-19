using nyatproje.Patterns.Singleton;

namespace nyatproje.Patterns.Strategy
{
    public class BankTransferPayment : IPaymentStrategy
    {
        public void Pay(decimal amount)
        {
            Logger.GetInstance().Log($"{amount} TL banka havalesi ile ödendi.");
        }
    }
}
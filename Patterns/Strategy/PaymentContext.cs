using nyatproje.Patterns.Singleton;

namespace nyatproje.Patterns.Strategy
{
    public class PaymentContext
    {
        private IPaymentStrategy? _strategy;

        public void SetStrategy(IPaymentStrategy strategy)
        {
            _strategy = strategy;
        }

        public bool Pay(decimal amount)
        {
            if (_strategy == null)
            {
                Logger.GetInstance().Log("Payment failed");
                return false;
            }

            _strategy.Pay(amount);
            return true;
        }
    }
}
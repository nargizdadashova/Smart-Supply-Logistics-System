using nyatproje.Models;
using nyatproje.Patterns.State;
using nyatproje.Patterns.Strategy;
using nyatproje.Patterns.Singleton;

namespace nyatproje.Services
{
    public class CheckoutService
    {
        public bool ProcessCheckout(Order order, IPaymentStrategy paymentStrategy)
        {
                        
            order.InitState();

            if (order.Status != "Approved")
            {
                Logger.GetInstance().Log("Order is not approved!");
                return false;
            }

            var paymentContext = new PaymentContext();
            paymentContext.SetStrategy(paymentStrategy);

            bool paymentResult = paymentContext.Pay(order.TotalPrice);

            if (!paymentResult)
            {
                Logger.GetInstance().Log("Payment failed");
                return false;
            }

          //  order.SetState(new InPreparationState());

            return true;
        }
    }
}
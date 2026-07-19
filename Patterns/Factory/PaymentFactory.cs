using nyatproje.Patterns.Adapter;
using nyatproje.Patterns.Strategy;

namespace nyatproje.Patterns.Factory
{
    //dependancy inversion 
    // Üst seviye modüller , alt seviye modüllere doğrudan bağımlı olmamalıdır.
    public interface IPaymentFactory
    {
        IPaymentStrategy Create(string method);
    }

    public interface ICargoFactory
    {
        ICargoService Create(string company);
    }

    // Somut Fabrikalar
    public class PaymentFactory : IPaymentFactory
    {
        public IPaymentStrategy Create(string method)
        {
            return method switch
            {
                "CreditCard" => new CreditCardPayment(),
                "BankTransfer" => new BankTransferPayment(),
                "Crypto"=>new CryptoPayment(),

                _ => throw new ArgumentException("Invalid payment method")
            };
        }
    }

   
}
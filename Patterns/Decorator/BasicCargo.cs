namespace nyatproje.Patterns.Decorator
{
    public class BasicCargo : ICargoCost
    {
        private double _basePrice;

        public BasicCargo(double basePrice)
        {
            _basePrice = basePrice;
        }

        public double GetCost()
        {
            return _basePrice;
        }
    }
}
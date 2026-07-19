namespace nyatproje.Patterns.Decorator
{
  
    public abstract class CargoDecorator : ICargoCost
    {
        protected ICargoCost _cargoCost;

        public CargoDecorator(ICargoCost cargoCost)
        {
            _cargoCost = cargoCost;
        }

        public abstract double GetCost();
    }
}
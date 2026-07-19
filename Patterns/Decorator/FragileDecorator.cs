namespace nyatproje.Patterns.Decorator
{
    public class FragileDecorator : CargoDecorator
    {
        public FragileDecorator(ICargoCost cargoCost) : base(cargoCost) { }

        public override double GetCost()
        {
            
            return _cargoCost.GetCost() + 10.0;
        }
    }
}
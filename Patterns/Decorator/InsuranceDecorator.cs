namespace nyatproje.Patterns.Decorator
{
    

    public class InsuranceDecorator : CargoDecorator
    {
        public InsuranceDecorator(ICargoCost cargoCost) : base(cargoCost) { }

        public override double GetCost()
        {
         
            return _cargoCost.GetCost() + 50.0;
        }
    }
}
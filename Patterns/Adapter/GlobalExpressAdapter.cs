namespace nyatproje.Patterns.Adapter
{
    public class GlobalExpressAdapter: ICargoService
    {
      
        public string CreateTrackingNumber() => "GLBEXPRESS-" + Guid.NewGuid().ToString().Substring(0, 8);

        public double CalculatePrice(double weight, double distance)
        {
            
            return (weight * 3) + (distance * 0.1);
        }
    }
}

namespace nyatproje.Patterns.Adapter
{
    public class ArasAdapter : ICargoService
    {
      
        public string CreateTrackingNumber() => "ARAS-" + Guid.NewGuid().ToString().Substring(0, 8);

        public double CalculatePrice(double weight, double distance)
        {
            
            return (weight * 2.5) + (distance * 0.1);
        }
    }
}

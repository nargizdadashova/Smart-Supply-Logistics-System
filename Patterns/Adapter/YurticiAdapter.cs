namespace nyatproje.Patterns.Adapter
{
    public class YurticiAdapter : ICargoService
    {
        
        public string CreateTrackingNumber() => "YRT-" + Guid.NewGuid().ToString().Substring(0, 8);

        public double CalculatePrice(double weight, double distance)
        {
           
            return (weight * 2) + (distance * 0.2);
        }
    }
}

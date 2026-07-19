namespace nyatproje.Patterns.Adapter
{
    public interface ICargoService
    {
        string CreateTrackingNumber();
        double CalculatePrice(double weight, double distance);
    }
}

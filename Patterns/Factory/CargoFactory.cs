using nyatproje.Patterns.Adapter;
using nyatproje.Patterns.Factory;

public class CargoFactory : ICargoFactory
{
    public ICargoService Create(string company)
    {
        return company switch
        {
            "YurticiAdapter" => new YurticiAdapter(),
            "GlobalExpressAdapter" => new GlobalExpressAdapter(),
            "ArasAdapter" => new ArasAdapter(),
            _ => new ArasAdapter()


        };
    }
}
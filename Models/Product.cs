using nyatproje.Patterns.Observer;
namespace nyatproje.Models;
public abstract class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int Threshold { get; set; }

    private List<IStockObserver> _observers = new();

    // Dışarıdan observer eklemek için public metot
    public void AddObserver(IStockObserver observer)
    {
        _observers.Add(observer);
    }

    // Tüm gözlemcilere mesaj gönderir 
    protected void NotifyObservers(string message)
    {
        foreach (var obs in _observers)
        {
            obs.Update(message);
        }
    }
    // Kritik eşiğin altına düşülürse otomatik gözlemciler tetiklenir
    public virtual void DecreaseStock(int quantity)
    {
        Stock -= quantity;

        if (Stock <= Threshold)
        {
            NotifyObservers($"LOW STOCK: {Name} has {Stock} left");

        }
    }

    public virtual void IncreaseStock(int quantity)
    {
        Stock += quantity;
    }
}
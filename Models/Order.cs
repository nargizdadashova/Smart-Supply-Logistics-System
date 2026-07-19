namespace nyatproje.Models;
using nyatproje.Patterns.State;


// Sistemdeki bir siparişi temsil eden ana model sınıfı.
public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public decimal TotalPrice { get; set; }
    public string PaymentType { get; set; } = "";
    public string Status { get; set; } = "Pending";

    public List<OrderItem> Items { get; set; } = new();

    private IOrderState _state;

    
    public void InitState()
    {
        if (_state != null) return; // Zaten başlatılmışsa tekrar yapma


        _state = Status switch
        {
            "Pending" => new PendingState(),
            "Approved" => new ApprovedState(),
            "In Preparation" => new InPreparationState(),
            "Shipped" => new ShippedState(),
            "Delivered" => new DeliveredState(),
            "Returned" => new ReturnedState(),
            "Cancelled" => new CancelledState(),
            _ => new PendingState()
        };
    }

    // Dışarıdan durum değiştirmek için kullanılır 
    public void SetState(IOrderState state)
    {
        _state = state;
        Status = state.GetStatus();
    }

    // Siparişi bir sonraki aşamaya taşır
    // Hangi aşamaya geçileceğine State nesnesi karar verir — Order bilmez
    public void NextStep()
    {
        InitState(); // DB'den geliyorsa state'i yeniden kur
        _state.Next(this);
    }

    public void Cancel()
    {
        InitState(); // 
        _state.Cancel(this);
    }

    // Mevcut durumun string karşılığını döner (View'da badge olarak gösterilir)
    public string GetStatus()
    {
        InitState(); 
        return _state.GetStatus();
    }
}
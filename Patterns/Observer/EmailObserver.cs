using nyatproje.Patterns.Observer;
using nyatproje.Patterns.Singleton;

public static class NotificationCenter
{
    
    public static List<string> Messages = new();

    // Admin panel üçün purchasing alerts
    public static List<PurchasingAlert> PurchasingAlerts = new();
}

public class PurchasingAlert
{
    public string ProductName { get; set; } = "";
    public int CurrentStock { get; set; }
    public bool MessageSent { get; set; } = false;
}



public class EmailObserver : IStockObserver
{
    public void Update(string message)
    {
        // 1. Warehouse üçün mesaj
        NotificationCenter.Messages.Add($"[EMAIL] {message}");

 
        
        try
        {
            string productName = message.Replace("LOW STOCK: ", "").Split(" has")[0];

            var existing = NotificationCenter.PurchasingAlerts
                .FirstOrDefault(a => a.ProductName == productName);

            if (existing == null)
            {
                NotificationCenter.PurchasingAlerts.Add(new PurchasingAlert
                {
                    ProductName = productName,
                    CurrentStock = 0, 
                    MessageSent = false
                });
            }
        }
        catch
        {
            
        }

        Logger.GetInstance().Log($"EMAIL OBSERVER: {message} — Admin Alerts Updated.");
    }
}
namespace nyatproje.Patterns.Observer
{
   
    
  
    public class InternalNotificationObserver : IStockObserver
    {
        public void Update(string message)
        {
            NotificationCenter.Messages.Add($"[SYSTEM] {message}");
        }
    }
}
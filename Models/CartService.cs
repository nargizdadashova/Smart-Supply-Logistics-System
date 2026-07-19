using nyatproje.Models;
using nyatproje.Patterns.State;
using nyatproje.Patterns.Singleton;
using nyatproje.Patterns.Observer;

namespace nyatproje.Services
{
    public class CartService
    {
        public Order ConvertToOrder(Cart cart)
        {
            var order = new Order
            {
                UserId = cart.UserId,
                Items = new List<OrderItem>()
            };

            foreach (var item in cart.Items)
            {
                // Stok yeterliliği kontrolü — önce kontrol et, sonra düş
                if (item.Product.Stock < item.Quantity)
                {
                    throw new Exception($"Not enough stock for {item.Product.Name}");
                }

                // Sipariş satırını ekle
                order.Items.Add(new OrderItem
                {
                    ProductName = item.Product.Name,
                    PriceAtPurchase = item.Product.Price,
                    Quantity = item.Quantity
                });

                // Observer ekle — product değil item.Product kullan
                item.Product.AddObserver(new EmailObserver());
                item.Product.AddObserver(new InternalNotificationObserver());

                // Stoku düşür — threshold kontrolü ve Observer tetiklemesi
                // bu metodun içinde otomatik yapılıyor
                item.Product.DecreaseStock(item.Quantity);
            }

            // Toplam fiyat hesabı
            order.TotalPrice = order.Items
                .Sum(x => x.PriceAtPurchase * x.Quantity);

            // Sipariş durumunu Approved'a al
            order.SetState(new ApprovedState());

            Logger.GetInstance().Log("Cart converted to Order successfully.");
            return order;
        }
    }
}
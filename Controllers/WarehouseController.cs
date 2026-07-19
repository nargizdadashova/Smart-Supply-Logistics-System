using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using nyatproje.Data;
using nyatproje.Models;
using nyatproje.Patterns.Observer;
using nyatproje.Patterns.Singleton;
using System.Collections.Generic;
using System.Linq;

namespace nyatproje.Controllers
{
    public class WarehouseController : Controller
    {
        private readonly AppDbContext _context;

        public WarehouseController(AppDbContext context)
        {
            _context = context;
        }

        private bool IsWarehouse()
        {
            return HttpContext.Session.GetString("Role") == "WarehouseStaff";
        }

        
        // DASHBOARD
        
        public IActionResult Dashboard()
        {
            if (!IsWarehouse())
                return RedirectToAction("Login", "Account");

            // Yalnız "In Preparation" sifarişlərini göstər
            var orders = _context.Orders
                .Include(o => o.Items)
                .ToList();

            foreach (var o in orders)
                o.InitState();

            // Stok bildirişlərini yoxla və göstər
            var products = _context.Products.ToList();
            foreach (var p in products)
            {
                if (p.Stock <= p.Threshold)
                {
                    string msgText = $"LOW STOCK: {p.Name} has {p.Stock} left";
                    string sysMsgCheck = $"[SYSTEM] {msgText}";

                    
                    if (!NotificationCenter.Messages.Contains(sysMsgCheck))
                    {
                        
                        var observers = new List<IStockObserver>
                        {
                            new InternalNotificationObserver(),
                            new EmailObserver()
                        };

                        // Subject tum customerlere ayni metodu yayinliyor
                        foreach (var obs in observers)
                        {
                            obs.Update(msgText);
                        }
                    }
                }
            }

            // Products-u da view-a ötür (stok artırma üçün)
            ViewBag.Products = products;

            return View(orders);
        }

        [HttpPost]
        public IActionResult ShipOrder(int orderId)
        {
            if (!IsWarehouse())
                return RedirectToAction("Login", "Account");

            var order = _context.Orders
                .Include(o => o.Items)
                .FirstOrDefault(o => o.Id == orderId);

            if (order == null)
                return NotFound();

            order.InitState();
            order.NextStep(); // InPreparation → Shipped

            // LOG 
            Logger.GetInstance().Log(
                $"ORDER SHIPPED: Order #{order.Id} → Status: {order.GetStatus()}"
            );

            _context.SaveChanges();

            return RedirectToAction("Dashboard");
        }

        
        // INCREASE STOCK
        
        [HttpPost]
        public IActionResult IncreaseStock(int productId, int amount)
        {
            if (!IsWarehouse())
                return RedirectToAction("Login", "Account");

            var product = _context.Products
                .FirstOrDefault(p => p.Id == productId);

            if (product == null)
                return NotFound();

            product.Stock += amount;

            Logger.GetInstance().Log(
                $"STOCK UPDATED: {product.Name} | New Stock: {product.Stock}"
            );

            // Observer pattern - stok hələ də aşağıdırsa bildiriş göndər/yenilə
            if (product.Stock <= product.Threshold)
            {
                string msgText = $"LOW STOCK: {product.Name} has {product.Stock} left";

                var observers = new List<IStockObserver>
                {
                    new InternalNotificationObserver(),
                    new EmailObserver()
                };

                foreach (var obs in observers)
                {
                    obs.Update(msgText);
                }
            }
            else
            {
                // Stok bərpa olundu - həm Warehouse mesajını, həm də Admin panel alertini silirik
                var sysMsg = $"[SYSTEM] LOW STOCK: {product.Name} has {product.Stock - amount} left";
                var emailMsg = $"[EMAIL] LOW STOCK: {product.Name} has {product.Stock - amount} left";

                NotificationCenter.Messages.Remove(sysMsg);
                NotificationCenter.Messages.Remove(emailMsg);

                // Admin purchasing siyahısından da təmizləyirik
                var alert = NotificationCenter.PurchasingAlerts
                    .FirstOrDefault(a => a.ProductName == product.Name);
                if (alert != null)
                {
                    NotificationCenter.PurchasingAlerts.Remove(alert);
                }
            }

            _context.SaveChanges();
            return RedirectToAction("Dashboard");
        }
    }
}
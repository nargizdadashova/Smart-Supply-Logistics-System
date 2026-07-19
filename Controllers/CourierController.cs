using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using nyatproje.Data;
using nyatproje.Models;
using nyatproje.Patterns.Singleton;

namespace nyatproje.Controllers
{
    public class CourierController : Controller
    {
        private readonly AppDbContext _context;

        public CourierController(AppDbContext context)
        {
            _context = context;
        }

        private bool IsCourier()
        {
            return HttpContext.Session.GetString("Role") == "Courier";
        }

       
        // DASHBOARD
        
        public IActionResult Dashboard()
        {
            if (!IsCourier())
                return RedirectToAction("Login", "Account");

            // Yalnız Shipped sifarişlərini göstər
            var orders = _context.Orders
                .Include(o => o.Items)
                .ToList();

            foreach (var o in orders)
                o.InitState();

            // Hər sifarişin shipment məlumatını da göstər
            var shipments = _context.Shipments.ToList();
            ViewBag.Shipments = shipments;

            return View(orders);
        }

        // =========================
        // DELIVER ORDER
        // Shipped → Delivered
        // =========================
        [HttpPost]
        public IActionResult DeliverOrder(int orderId)
        {
            if (!IsCourier())
                return RedirectToAction("Login", "Account");

            var order = _context.Orders
                .Include(o => o.Items)
                .FirstOrDefault(o => o.Id == orderId);

            if (order == null)
                return NotFound();

            order.InitState();

            // Yalnız Shipped statusunda işləyir
            if (order.GetStatus() != "Shipped")
            {
                TempData["Error"] = "Only Shipped orders can be delivered!";
                return RedirectToAction("Dashboard");
            }

            order.NextStep(); // Shipped → Delivered
            Logger.GetInstance().Log(
    $"ORDER DELIVERED: Order #{order.Id} → Delivered by Courier"
);
            _context.SaveChanges();

            return RedirectToAction("Dashboard");
        }

        
        // RETURN ORDER
        // Shipped → Returned
        
        [HttpPost]
        public IActionResult ReturnOrder(int orderId)
        {
            if (!IsCourier())
                return RedirectToAction("Login", "Account");

            var order = _context.Orders
                .Include(o => o.Items)
                .FirstOrDefault(o => o.Id == orderId);

            if (order == null)
                return NotFound();

            order.InitState();

   
            // Kargodaki ürün iptal edilemez, sadece iade edilebilir"
            if (order.GetStatus() != "Shipped")
            {
                TempData["Error"] = "Only Shipped orders can be returned!";
                return RedirectToAction("Dashboard");
            }

            order.Cancel(); 
            Logger.GetInstance().Log(
    $"ORDER RETURNED: Order #{order.Id} → Returned by Courier"
);
            _context.SaveChanges();

            return RedirectToAction("Dashboard");
        }
    }
}
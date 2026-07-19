using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using nyatproje.Data;
using nyatproje.Models;
using nyatproje.Patterns.Factory;
using nyatproje.Patterns.Adapter;
using nyatproje.Patterns.Strategy;
using nyatproje.Patterns.Decorator;
using nyatproje.Patterns.Singleton;
using nyatproje.Patterns.Observer;
using nyatproje.Services;

namespace nyatproje.Controllers
{
    public class OrderController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IPaymentFactory _paymentFactory;
        private readonly ICargoFactory _cargoFactory;
        private readonly CartService _cartService;

        public OrderController(AppDbContext context, IPaymentFactory paymentFactory, ICargoFactory cargoFactory)
        {
            _context = context;
            _paymentFactory = paymentFactory;
            _cargoFactory = cargoFactory;
            _cartService = new CartService();
        }

        [HttpPost]
        public IActionResult PlaceOrder(string paymentMethod, string cargoCompany, double weight, double distance, bool addInsurance = false, bool addFragile = false)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            // Sepeti ve ürünleri veritabanından çek
            var cart = _context.Carts
                .Include(c => c.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefault(c => c.UserId == userId);

            if (cart == null || !cart.Items.Any()) return Content("Cart is empty");

            // Stok düşürme + Observer tetikleme + sipariş oluşturma
            // CartService içinde halloluyor — Controller bu detayı bilmiyor
            Order order;
            try
            {
                order = _cartService.ConvertToOrder(cart);
                order.PaymentType = paymentMethod;
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Checkout");
            }

            // Ödeme — Strategy Pattern
            decimal productTotal = order.TotalPrice;
            IPaymentStrategy payment = _paymentFactory.Create(paymentMethod);
            payment.Pay(productTotal);

            // Kargo — Adapter Pattern
            ICargoService cargoService = _cargoFactory.Create(cargoCompany);
            string trackingNumber = cargoService.CreateTrackingNumber();
            double baseCargoPrice = cargoService.CalculatePrice(weight, distance);

            // Kargo ek hizmetler — Decorator Pattern
            ICargoCost cargoCost = new BasicCargo(baseCargoPrice);
            if (addInsurance) cargoCost = new InsuranceDecorator(cargoCost);
            if (addFragile) cargoCost = new FragileDecorator(cargoCost);

            double finalCargoPrice = cargoCost.GetCost();

            // Toplam fiyata kargo ekle
            order.TotalPrice = productTotal + (decimal)finalCargoPrice;

            _context.Orders.Add(order);
            _context.SaveChanges();

            // Kargo kaydı
            var shipment = new Shipment
            {
                OrderId = order.Id,
                CargoCompany = cargoCompany,
                TrackingNumber = trackingNumber,
                Price = finalCargoPrice
            };
            _context.Shipments.Add(shipment);

            // Sepeti temizle
            _context.CartItems.RemoveRange(cart.Items);
            _context.SaveChanges();

            Logger.GetInstance().Log($"Order #{order.Id} placed via {cargoCompany}");

            return RedirectToAction("MyOrders");
        }

        public IActionResult Checkout()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var cart = _context.Carts
                .Include(c => c.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefault(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { Items = new List<CartItem>() };
            }

            return View(cart);
        }

        public IActionResult MyOrders()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var orders = _context.Orders
                .Include(o => o.Items)
                .Where(o => o.UserId == userId)
                .ToList();
            return View(orders);
        }
    }
}
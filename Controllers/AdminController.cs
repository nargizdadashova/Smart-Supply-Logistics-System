using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using nyatproje.Data;
using nyatproje.Models;
using nyatproje.Patterns.Observer;
using nyatproje.Patterns.Singleton;

namespace nyatproje.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // Kullanıcının Admin rolüne sahip olup olmadığını kontrol eden yardımcı metod
        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "Admin";
        }

        // Admin panelinin ana sayfası; tüm siparişleri ve durumlarını listeler
        public IActionResult Dashboard()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var orders = _context.Orders
                .Include(o => o.Items)
                .ToList();

            // Her sipariş için durum desenini (State Pattern) başlatır
            foreach (var o in orders)
                o.InitState();

            return View(orders);
        }

        // Yeni ürün oluşturma sayfasını görüntüleyen GET metodu
        [HttpGet]
        public IActionResult CreateProduct()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            // Basit ürünleri (SimpleProduct) seçim listesi için getirir
            ViewBag.SimpleProducts = _context.Products
                .OfType<SimpleProduct>()
                .ToList();

            return View();
        }

        // Formdan gelen verilerle yeni ürün  oluşturan POST metodu
        [HttpPost]
        public IActionResult CreateProduct(
    string name,
    decimal? price,
    int stock,
    int threshold,
    string type,
    List<int>? componentIds)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            Product product;

            // Basit ürün oluşturma mantığı
            if (type == "Simple")
            {
                product = new SimpleProduct
                {
                    Name = name,
                    Price = price ?? 0,
                    Stock = stock,
                    Threshold = threshold
                };
                // Stok takibi için Observer desenini ekler
                product.AddObserver(new EmailObserver());
            }
            else // Kompozit (birden fazla bileşenden oluşan) ürün oluşturma mantığı
            {
                componentIds = componentIds ?? new List<int>();

                var components = _context.Products
                    .OfType<SimpleProduct>()
                    .Where(p => componentIds.Contains(p.Id))
                    .ToList();

                product = new CompositeProduct
                {
                    Name = name,
                    // Fiyat ve stok bilgisi alt bileşenlerden hesaplanır
                    Price = components.Sum(p => p.Price),
                    Stock = components.Any() ? components.Min(p => p.Stock) : 0,
                    Threshold = 1,
                    Components = components.Cast<Product>().ToList()
                };
                // Her bir alt bileşen için gözlemci ekler
                foreach (var c in components)
                {
                    c.AddObserver(new EmailObserver());
                }
            }

            _context.Products.Add(product);
            _context.SaveChanges();

            return RedirectToAction("Dashboard");
        }

        // Belirli bir ürünü veritabanından silen metod
        [HttpPost]
        public IActionResult DeleteProduct(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var product = _context.Products.Find(id);

            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }

            return RedirectToAction("Dashboard");
        }

        // Siparişi bir sonraki aşamaya (Örn: Onaylandı -> Hazırlanıyor) taşıyan metod
        [HttpPost]
        public IActionResult MoveToNext(int orderId)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var order = _context.Orders
                .Include(o => o.Items)
                .FirstOrDefault(o => o.Id == orderId);

            if (order == null)
                return NotFound();

            order.InitState();

            // İş kuralı: Sadece 'Approved' durumundaki siparişler ilerletilebilir
            if (order.GetStatus() != "Approved")
            {
                TempData["Error"] = "Only Approved orders can be moved to In Preparation!";
                return RedirectToAction("Dashboard");
            }

            order.NextStep();
            _context.SaveChanges();

            return RedirectToAction("Dashboard");
        }

        // Siparişi iptal durumuna getiren metod
        [HttpPost]
        public IActionResult CancelOrder(int orderId)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var order = _context.Orders
                .Include(o => o.Items)
                .FirstOrDefault(o => o.Id == orderId);

            if (order == null)
                return NotFound();

            order.InitState();
            order.Cancel();

            _context.SaveChanges();

            return RedirectToAction("Dashboard");
        }

        // Stok yetersizliği durumunda satın alma departmanına bildirim gönderen metod
        [HttpPost]
        public IActionResult SendToPurchasing(string productName)
        {
            var alert = NotificationCenter.PurchasingAlerts
                .FirstOrDefault(a => a.ProductName == productName);

            if (alert != null)
            {
                alert.MessageSent = true;

                // Singleton deseni kullanılarak loglama işlemi yapılır
                Logger.GetInstance().Log(
                    $"PURCHASING NOTIFIED: A purchase order message has been sent " +
                    $"to the purchasing department for product '{productName}'."
                );
            }

            return RedirectToAction("Dashboard");
        }
    }
}
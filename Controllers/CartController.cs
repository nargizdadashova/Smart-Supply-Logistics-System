using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using nyatproje.Data;
using nyatproje.Models;

namespace nyatproje.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _context;

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        // Sepet sayfasını görüntüleyen ana metod
        public IActionResult Index()
        {
            // Oturumdan kullanıcı ID bilgisini alır
            var userId = HttpContext.Session.GetInt32("UserId");

            // Kullanıcı giriş yapmamışsa giriş sayfasına yönlendirir
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Kullanıcıya ait sepeti, ürün bilgileriyle birlikte veritabanından getirir
            var cart = _context.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefault(c => c.UserId == userId.Value);

            return View(cart);
        }

        // Sepete yeni ürün ekleyen veya mevcut ürünün miktarını artıran metod
        public IActionResult Add(int productId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Kullanıcının mevcut sepetini kontrol eder
            var cart = _context.Carts
                .Include(c => c.Items)
                .FirstOrDefault(c => c.UserId == userId.Value);

            // Eğer kullanıcının henüz bir sepeti yoksa yeni bir tane oluşturur
            if (cart == null)
            {
                cart = new Cart { UserId = userId.Value };
                _context.Carts.Add(cart);
                _context.SaveChanges();
            }

            // Eklenmek istenen ürünün sepette zaten olup olmadığını kontrol eder
            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);

            if (item != null)
            {
                // Ürün zaten varsa miktarını bir artırır
                item.Quantity++;
            }
            else
            {
                // Ürün yoksa sepete yeni bir öğe olarak ekler
                cart.Items.Add(new CartItem
                {
                    ProductId = productId,
                    Quantity = 1
                });
            }

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // Belirli bir ürünü sepetten tamamen çıkaran metod
        public IActionResult Remove(int itemId)
        {
            var item = _context.CartItems.FirstOrDefault(i => i.Id == itemId);

            if (item != null)
            {
                _context.CartItems.Remove(item);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // Sepetteki tüm ürünleri temizleyen metod
        public IActionResult Clear()
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");

            var cart = _context.Carts
                .Include(c => c.Items)
                .FirstOrDefault(c => c.UserId == userId);

            if (cart != null)
            {
                // Sepete bağlı tüm öğeleri toplu halde siler
                _context.CartItems.RemoveRange(cart.Items);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
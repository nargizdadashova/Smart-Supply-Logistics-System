using Microsoft.AspNetCore.Mvc;
using nyatproje.Data;
using nyatproje.Models;
using System.Linq;

namespace nyatproje.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        
        // REGISTER PAGE
        
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

       
       
        [HttpPost]
        public IActionResult Register(string name, string email, string password)
        {
            var exists = _context.Users.FirstOrDefault(x => x.Email == email);

            if (exists != null)
            {
                ViewBag.Error = "User already exists!";
                return View();
            }

            var user = new User
            {
                Name = name,
                Email = email,
                Password = password,
                Role = Role.Customer
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        
        // LOGIN PAGE
       
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _context.Users.FirstOrDefault(x => x.Email == email && x.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Invalid login!";
                return View();
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("Role", user.Role.ToString());

            return RedirectToAction("Index", "Product");
        }

        
        // LOGOUT
       
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
using Microsoft.EntityFrameworkCore;
using nyatproje.Data;
using nyatproje.Patterns.Factory;

namespace nyatproje
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 🔥 DATABASE CONNECTION
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                )
            );

            // MVC
            builder.Services.AddControllersWithViews();

            // 🔥 SESSION (for login, role etc.)
            builder.Services.AddSession();
            // Dependency Injection Kayıtları (DIP'nin çalışması için şart)
            builder.Services.AddScoped<IPaymentFactory, PaymentFactory>();
            builder.Services.AddScoped<ICargoFactory, CargoFactory>();

            var app = builder.Build();

            // Pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            // 🔥 SESSION must be BEFORE authorization
            app.UseSession();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
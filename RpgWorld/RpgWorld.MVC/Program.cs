using Microsoft.EntityFrameworkCore;
using RpgWorld.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Реєструємо DbContext
builder.Services.AddDbContext<RpgWorldContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"),
        // Вказуємо, де знаходяться міграції
        b => b.MigrationsAssembly("RpgWorld.Infrastructure")));

// Додаємо сервіси MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Налаштовуємо маршрутизацію для MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
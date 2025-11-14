using Microsoft.EntityFrameworkCore;
using RpgWorld.Infrastructure.Data;
using RpgWorld.Infrastructure.Repositories;
using RpgWorld.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Реєструємо DbContext
builder.Services.AddDbContext<RpgWorldContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"),
        // Вказуємо, де знаходяться міграції
        b => b.MigrationsAssembly("RpgWorld.Infrastructure")));

// Реєструємо Репозиторій (дженерик)
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Реєструємо CRUD сервіс (дженерик)
builder.Services.AddScoped(typeof(ICrudServiceAsync<>), typeof(CrudServiceAsync<>));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
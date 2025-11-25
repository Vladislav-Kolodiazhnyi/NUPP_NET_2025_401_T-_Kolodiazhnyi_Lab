using Microsoft.AspNetCore.Identity;
using Microsoft.OpenApi.Models;
using RpgWorld.Infrastructure.Models;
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

// Налаштування Identity та Авторизації
builder.Services.AddAuthorization();

// Підключаємо Identity API та підтримку Ролей
builder.Services.AddIdentityApiEndpoints<AppUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<RpgWorldContext>();

// Реєструємо Репозиторій (дженерик)
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Реєструємо CRUD сервіс (дженерик)
builder.Services.AddScoped(typeof(ICrudServiceAsync<>), typeof(CrudServiceAsync<>));

builder.Services.AddControllers();

// Налаштування Swagger для підтримки JWT
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "RpgWorld API", Version = "v1" });

    // Визначаємо схему безпеки (Bearer)
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Введіть токен",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "bearer"
    });

    // Вимагаємо безпеку для контролерів
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new List<string>()
        }
    });
});

var app = builder.Build();

// if (app.Environment.IsDevelopment())
// {
//     app.UseSwagger();
//     app.UseSwaggerUI();
// }

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

// Вмикаємо перевірку токенів
app.UseAuthentication();
app.UseAuthorization();

// Створюємо маршрути Identity (/register, /login)
app.MapGroup("/api/identity").MapIdentityApi<AppUser>();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<RpgWorldContext>();
        context.Database.Migrate();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred creating the DB.");
    }
}

app.Run();
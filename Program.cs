using CraftsShopApi.Data;
using CraftsShopApi.Models;
using CraftsShopApi.Services;
using Microsoft.EntityFrameworkCore;
using System;

var builder = WebApplication.CreateBuilder(args);

// 1. Конфигурация строки подключения из appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// 2. Регистрация собственного сервиса (Scoped)
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

// 3. Инициализация БД с тестовыми данными
using (var scope = app.Services.CreateScope())
{
    await SeedData.InitializeAsync(scope.ServiceProvider);
}

// 4. GET /api/products - основной endpoint
app.MapGet("/api/products", async (AppDbContext db, IProductService productService) =>
{
    var products = await db.CraftProducts.ToListAsync();
    var processedProducts = await productService.ProcessProductsAsync(products);

    // Получение пользовательских настроек
    var appName = app.Configuration["AppSettings:AppName"];
    var version = app.Configuration["AppSettings:Version"];

    return Results.Json(new
    {
        appVersion = version,
        serviceInfo = productService.GetServiceInfo(),
        products = processedProducts
    });
});

// 5. Дополнительный endpoint для конфигурации
app.MapGet("/api/config", (IConfiguration config) =>
{
    return Results.Json(new
    {
        appName = config["AppSettings:AppName"],
        version = config["AppSettings:Version"],
        maxItems = config["AppSettings:MaxItems"],
        connectionString = config.GetConnectionString("DefaultConnection")
    });
});

app.Run();
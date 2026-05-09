using CraftsShopApi.Models;

namespace CraftsShopApi.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await context.Database.EnsureCreatedAsync();

        if (!context.CraftProducts.Any())
        {
            context.CraftProducts.AddRange(
                new CraftProduct { Name = "Акварельные краски", Category = "Краски", Price = 450, StockQuantity = 25 },
                new CraftProduct { Name = "Кисти синтетика №6", Category = "Кисти", Price = 180, StockQuantity = 40 },
                new CraftProduct { Name = "Холст на подрамнике 30x40", Category = "Холсты", Price = 890, StockQuantity = 12 },
                new CraftProduct { Name = "Набор цветной бумаги", Category = "Бумага", Price = 250, StockQuantity = 60 },
                new CraftProduct { Name = "Пластилин 12 цветов", Category = "Лепка", Price = 320, StockQuantity = 35 }
            );
            await context.SaveChangesAsync();
        }
    }
}

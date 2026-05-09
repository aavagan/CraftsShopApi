using CraftsShopApi.Models;

namespace CraftsShopApi.Services;

public class ProductService : IProductService
{
    public async Task<List<CraftProduct>> ProcessProductsAsync(List<CraftProduct> products)
    {
        // Пример обработки: сортировка по цене и добавление вычисляемого поля
        return await Task.Run(() => products.OrderBy(p => p.Price).ToList());
    }

    public string GetServiceInfo()
    {
        return "Product Service v1.0 - обрабатывает товары для творчества";
    }
}
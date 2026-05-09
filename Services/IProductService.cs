using CraftsShopApi.Models;

namespace CraftsShopApi.Services;

public interface IProductService
{
    Task<List<CraftProduct>> ProcessProductsAsync(List<CraftProduct> products);
    string GetServiceInfo();
}
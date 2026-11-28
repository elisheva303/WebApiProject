using Repositories.Models;

namespace Service
{
    public interface IProductService
    {
        Task<(List<Product> items, int totalcount)> GetProducts(int position, int skip, string? desc, int?[] categoryids, int? minprice, int? maxprice);
    }
}
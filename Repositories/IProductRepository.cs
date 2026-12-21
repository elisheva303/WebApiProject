using Entities;

namespace Repositories
{
    public interface IProductRepository
    {
        Task<(List<Product> Items, int TotalCount)> GetProducts(int position, int skip, string? desc, int?[] categoryids, int? minprice, int? maxprice);
        Task<List<Product>> GetProductsByIds(IEnumerable<int> ids);
    }
}
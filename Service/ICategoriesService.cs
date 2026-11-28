using Repositories.Models;

namespace Service
{
    public interface ICategoriesService
    {
        Task<IEnumerable<Category>> GetCategories();
    }
}
using Entities;

namespace Repositories
{
    public interface IUserRepository
    {
        Task<User> AddUser(User user);
        Task<User?> GetUserById(int id);
        Task<User?> GetUser(LoginUser loginuser);
        Task UpdateUser(int id, User updateuser);
    }
}

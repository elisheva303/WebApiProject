using Entities;
using Repositories.Models;

namespace Repositories
{
    public interface IUserRepository
    {
        Task<User> AddUser(User user);
        //The assignment asks all functions to use async/await: return Task<User> in the interface too
        User GetUser(LoginUser loginuser);
        Task UpdateUser(int id, User updateuser);
    }
}
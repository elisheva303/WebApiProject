using Entities;
using Repositories.Models;

namespace Service
{
    public interface IUserServic
    {
        Task<User> AddUser(User user);
        //The assignment asks all functions to use async/await: return Task<User> in the interface too
        User GetUser(LoginUser logInUser);
        Task UpdateUser(int id, User updateuser);
    }
}
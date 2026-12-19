using Entities;

namespace Service
{
    public interface IUserService
    {
        Task<User> AddUser(User user);
        Task<User?> GetUserById(int id);
        Task<User?> GetUser(LoginUser logInUser);
        Task UpdateUser(int id, User updateuser);
    }
}

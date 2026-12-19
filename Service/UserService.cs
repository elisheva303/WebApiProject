using Entities;
using Repositories;

namespace Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository userRepository;

        public UserService(IUserRepository userRepository)
        {
            this.userRepository = userRepository;
        }

        public async Task<User> AddUser(User user)
        {
            return await userRepository.AddUser(user);
        }

        public async Task<User?> GetUserById(int id)
        {
            return await userRepository.GetUserById(id);
        }

        public async Task<User?> GetUser(LoginUser logInUser)
        {
            return await userRepository.GetUser(logInUser);
        }

        public async Task UpdateUser(int id, User updateuser)
        {
            await userRepository.UpdateUser(id, updateuser);
        }
    }
}

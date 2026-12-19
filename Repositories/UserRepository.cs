using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Models;

namespace Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly shopContext _context;

        public UserRepository(shopContext context)
        {
            _context = context;
        }

        public async Task<User> AddUser(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User?> GetUserById(int id)
        {
            return await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User?> GetUser(LoginUser loginuser)
        {
            return await _context.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == loginuser.Email && u.Password == loginuser.Password);
        }

        public async Task UpdateUser(int id, User updateuser)
        {
            _context.Users.Update(updateuser);
            await _context.SaveChangesAsync();
        }
    }
}

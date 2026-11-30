using Entities;
using Repositories.Models;
using System.Text.Json;
//using User = Entities.User;




namespace Repositories
{
    public class UserRepository : IUserRepository
    {
        shopeContext _context;
        public UserRepository(shopeContext context)
        {
            _context = context;
        }
        public async Task<User> AddUser(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }
        //The assignment asks all functions to use async/await: return Task<User> and await FirstOrDefaultAsync()
        public  User GetUser(LoginUser loginuser)
        {
            //The assignment asks all functions to use async/await: use await FirstOrDefaultAsync() instead of FirstOrDefault()
            User user = _context.Users.FirstOrDefault(u => u.Email == loginuser.Email && u.Password == loginuser.Password);
            return user;
            //User user = _context.Users.ToList().Find(u => u.Email == loginuser.Email && u.Password == loginuser.Password);
            //return user;
        }
        public async Task UpdateUser(int id, User updateuser)
        {
            _context.Users.Update(updateuser);
            await _context.SaveChangesAsync();
        }
    }

}

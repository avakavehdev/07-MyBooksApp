using Microsoft.EntityFrameworkCore;
using MyBooksData.Models;

namespace MyBooksData.Data.Repository
{
    public class UserRepository
    {
        private MyDbContext _myDbContext;
        public UserRepository(MyDbContext myDbContext)
        {
            _myDbContext = myDbContext;
        }

        public async Task SaveUserAsync(User user)
        {
            _myDbContext.Users.Add(user);
            await _myDbContext.SaveChangesAsync();
        }

        public async Task<User?> GetUserByEmailAndPassword(string _email, string _password)
        {
            return await _myDbContext.Users.FirstOrDefaultAsync(x => x.Email == _email && x.PasswordHash == _password);
        }
    }
}

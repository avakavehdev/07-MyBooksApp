using Microsoft.EntityFrameworkCore;
using MyBooksData.Models;

namespace MyBooksData.Data.Repository
{
    public class AuthorRepository
    {
        private MyDbContext _myDbContext;
        public AuthorRepository(MyDbContext myDbContext)
        {
            _myDbContext = myDbContext;
        }

        public async Task SaveAuthorAsync(Author author)
        {
            _myDbContext.Authors.Add(author);
            await _myDbContext.SaveChangesAsync();
        }

        public async Task<List<Author>> GetAuthorAsync()
        {
            return await _myDbContext.Authors.ToListAsync();
        }

        public async Task<List<Author>> GetAuthorsWithBooksAsync()
        {
            return await _myDbContext.Authors.Include(x => x.Books).ToListAsync();
        }
    }
}

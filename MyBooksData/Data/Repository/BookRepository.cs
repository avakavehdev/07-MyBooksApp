using Microsoft.EntityFrameworkCore;
using MyBooksData.Models;

namespace MyBooksData.Data.Repository
{
    public class BookRepository
    {
        private MyDbContext _myDbContext;  // null  

        public BookRepository(MyDbContext myDbContext)  // myDbContext ye moteghayere null e
        {
            _myDbContext = myDbContext;
        }

        public async Task SaveBookAsync(Book book)
        {
            _myDbContext.Books.Add(book);
            await _myDbContext.SaveChangesAsync();
        }
        public async Task UpdateBookAsync(Book book)
        {
            _myDbContext.Books.Update(book);
            await _myDbContext.SaveChangesAsync();
        }

        public async Task DeleteBookAsync(Book book)
        {
            _myDbContext.Books.Remove(book);
            await _myDbContext.SaveChangesAsync();
        }

        public async Task<List<Book>> GetBook()
        {
            return await _myDbContext.Books.ToListAsync();
        }

        public async Task<List<Book>> FindBooksWithAuthorAndCategory()
        {
            return await _myDbContext.Books.Include(x => x.Author).Include(x => x.Category).ToListAsync();
        }
    }
}

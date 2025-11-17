using Microsoft.AspNetCore.Mvc;
using MyBooksData.Data;
using MyBooksData.Data.Repository;
using MyBooksData.Models;

namespace MyBooksApi.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]

    //server  ==> API
    public class BooksController : ControllerBase
    {
        BookRepository bookRepository;
        public BooksController(SQLServerDbContext db)
        {
            bookRepository = new BookRepository(db);
        }

        public async Task<IActionResult> GetBooks()
        {
            List<Book> books = await bookRepository.GetBook();
            return Ok(books);
        }

        [HttpPost(nameof(book))]
        public async Task<IActionResult> SaveBook(Book book)
        {
            await bookRepository.SaveBookAsync(book);
            return Ok();
        }

        [HttpPut(nameof(book))]
        public async Task<IActionResult> UpdateBook([FromBody] Book book)
        {
            await bookRepository.SaveBookAsync(book);
            return Ok();
        }
    }
}

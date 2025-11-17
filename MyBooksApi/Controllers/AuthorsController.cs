using Microsoft.AspNetCore.Mvc;
using MyBooksData.Data;
using MyBooksData.Data.Repository;
using MyBooksData.Models;

namespace MyBooksApi.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        AuthorRepository authorRepository;
        public AuthorsController(SQLServerDbContext db)
        {
            authorRepository = new AuthorRepository(db);
        }

        public async Task<IActionResult> GetAuthors()
        {
            List<Author> authors = await authorRepository.GetAuthorAsync();
            return Ok(authors);
        }

        [HttpPost]
        public async Task<IActionResult> SaveAuthors([FromBody] Author author_)
        {
            await authorRepository.SaveAuthorAsync(author_);
            return Ok();
        }
    }
}

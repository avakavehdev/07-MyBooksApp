using Microsoft.AspNetCore.Mvc;
using MyBooksData.Data;
using MyBooksData.Data.Repository;
using MyBooksData.Models;

namespace MyBooksApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        UserRepository userRepository;
        public UsersController(SQLServerDbContext db)
        {
            userRepository = new UserRepository(db);
        }

        [HttpPost]
        public async Task<IActionResult> SaveUser([FromBody] User user)
        {
            await userRepository.SaveUserAsync(user);
            return Ok();
        }

        public async Task<IActionResult> GetUser(string email, string passwort)
        {
            User? user = await userRepository.GetUserByEmailAndPassword(email, passwort);
            return Ok(user);
        }
    }
}

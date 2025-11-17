using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyBooksData.Data;
using MyBooksData.Data.Repository;
using MyBooksData.Models;

namespace MyBooksApi.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        CategoryRepository categoryRepository;
        public CategoriesController(SQLServerDbContext db)
        {
            categoryRepository = new CategoryRepository(db);
        }
        public async Task<IActionResult> GetCategories()
        {
            List<Category> categories = await categoryRepository.GetCategoriesAsync();
            return Ok(categories);
        }

        [HttpPost(nameof(category))]
        public async Task<IActionResult> SaveCategories(Category category)
        {
            await categoryRepository.SaveCategoryAsync(category);
            return Ok();
        }
    }
}

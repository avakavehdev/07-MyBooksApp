using Microsoft.EntityFrameworkCore;
using MyBooksData.Models;

namespace MyBooksData.Data.Repository
{
    public class CategoryRepository
    {
        private MyDbContext _myDbContext;
        public CategoryRepository(MyDbContext myDbContext)
        {
            _myDbContext = myDbContext;
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            return await _myDbContext.Categories.ToListAsync();
        }

        public async Task SaveCategoryAsync(Category category)
        {
            _myDbContext.Categories.Add(category);
            await _myDbContext.SaveChangesAsync();
        }

    }
}

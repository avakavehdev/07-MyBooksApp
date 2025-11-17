using Microsoft.EntityFrameworkCore;

namespace MyBooksData.Data
{
    public class SQLServerDbContext : MyDbContext
    {
        public SQLServerDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {

        }
    }
}

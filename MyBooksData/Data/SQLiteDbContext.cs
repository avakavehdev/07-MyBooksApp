using Microsoft.EntityFrameworkCore;

namespace MyBooksData.Data
{
    public class SQLiteDbContext : MyDbContext
    {
        public SQLiteDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {
            Database.Migrate();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) => optionsBuilder.UseSqlite();
    }
}

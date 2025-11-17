using Microsoft.EntityFrameworkCore;
using MyBooksApp;
using MyBooksData.Models;

namespace MyBooksData.Data
{
    public class MyDbContext : DbContext

    {
        public DbSet<User> Users { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<ReadingSession> ReadingSessions { get; set; }
        public DbSet<UserProgress> UserProgresses { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<Achievement> Achievements { get; set; }
        public DbSet<Friend> Friends { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Category> Categories { get; set; }


        public MyDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {
        }
    }
}


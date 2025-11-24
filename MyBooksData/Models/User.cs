namespace MyBooksData.Models
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Email { get; set; }
        public string DisplayName { get; set; }
        public string PasswordHash { get; set; } // or use external identity provider
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public IEnumerable<Book> Books { get; set; }
    }
}

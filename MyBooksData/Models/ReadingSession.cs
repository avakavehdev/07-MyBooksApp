namespace MyBooksData.Models
{
    public class ReadingSession
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }     // FK to User
        public User User { get; set; }
        public Guid BookId { get; set; }     // FK to Book

        public DateTime Date { get; set; } = DateTime.Today;
        public int PagesRead { get; set; }
    }
}


namespace MyBooksData.Models
{
    public class Friend
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }     // FK to User
        public User User { get; set; }
        public string Username { get; set; }
        public int Streak { get; set; }
        public int XP { get; set; }
    }
}

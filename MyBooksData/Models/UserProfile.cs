namespace MyBooksData.Models
{
    public class UserProfile
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }     // FK to User
        public User User { get; set; }
        public int TotalXP { get; set; }
        public int CurrentStreak { get; set; }
        public int MaxStreak { get; set; }

        public int StreakFreezesAvailable { get; set; } = 1;
        public bool IsStreakFrozenToday { get; set; } = false;
    }
}

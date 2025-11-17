using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBooksData.Models
{
    public class UserProgress
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime Date { get; set; } = DateTime.Today;
        public Guid UserId { get; set; }     // FK to User
        public User User { get; set; }

        public bool IsReadToday { get; set; } = false;
        public int XP { get; set; } = 0;
        public int Streak { get; set; } = 0;

        public bool UsedStreakFreeze { get; set; } = false;
    }
}

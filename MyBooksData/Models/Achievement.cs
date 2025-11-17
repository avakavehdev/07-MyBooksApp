using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBooksData.Models
{
    public class Achievement
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }     // FK to User
        public User User { get; set; }

        public string Title { get; set; }             // e.g., "7-Day Streak"
        public string Description { get; set; }
        public DateTime EarnedDate { get; set; } = DateTime.Now;
    }

}

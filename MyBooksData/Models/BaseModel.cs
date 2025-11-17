using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBooksData.Models
{
    public class BaseModel
    {
        public DateTime LasteUpdated { get; set; }
        public DateTime RegDate { get; set; }
        public bool Archived { get; set; }

    }
}

using System.ComponentModel.DataAnnotations;

namespace MyBooksData.Models
{
    public class Category
    {
        [Key]
        public Guid ID { get; set; } = Guid.NewGuid();
        [Required]
        public string Name { get; set; }
        public string? Description { get; set; }
        public ICollection<Book> Books { get; set; }
    }
}

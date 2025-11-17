using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MyBooksData.Models
{
    public class Book : INotifyPropertyChanged
    {
        public Guid Id { get; set; } = Guid.NewGuid();  // Shared across all users

        private string title;
        public string Title
        {
            get { return title; }
            set { title = value; OnPropertyChanged(); }
        }

        private int totalPages;
        public int TotalPages
        {
            get { return totalPages; }
            set { totalPages = value; OnPropertyChanged(); }
        }

        private int lastOpenedPage;

        public int LastOpenedPage
        {
            get { return lastOpenedPage; }
            set { lastOpenedPage = value; OnPropertyChanged(); }
        }

        private byte[]? image;
        public byte[]? Image
        {
            get { return image; }
            set { image = value; OnPropertyChanged(); }
        }

        private string pdfPath;

        public string PDFPath
        {
            get { return pdfPath; }
            set { pdfPath = value; OnPropertyChanged(); }
        }

        public Guid? UserId { get; set; }     // FK to User
        public User? User { get; set; }

        [ForeignKey(nameof(AuthorID))]
        public Guid AuthorID { get; set; }
        private Author author;

        [JsonIgnore]
        public Author Author
        {
            get { return author; }
            set { author = value; OnPropertyChanged(); }
        }

        [ForeignKey(nameof(CategoryID))]
        public Guid CategoryID { get; set; }
        private Category category;

        [JsonIgnore]
        public Category Category
        {
            get { return category; }
            set { category = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}

using MyBooksData.Models;
using System.Collections.ObjectModel;

namespace MyBooksApp.Views.BooksManagement;

public partial class ViewAllBooksPage : ContentPage
{
    public ViewAllBooksPage(ObservableCollection<Book> books)
    {
        InitializeComponent();
        BooksCollection.ItemsSource = books;
    }

    private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
    {
        Book selectedBook = (Book)e.Parameter;

        if (selectedBook == null || selectedBook.PDFPath == "") return;

        PdfViewerPage p = new(selectedBook);
        Navigation.PushAsync(p);
    }

    private void TapGestureRecognizer_Tapped_ViewAllBooks(object sender, TappedEventArgs e)
    {

    }
}
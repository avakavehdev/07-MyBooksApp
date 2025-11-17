using MyBooksApp.Views.BooksManagement;
using MyBooksData;
using MyBooksData.Models;
using Newtonsoft.Json;
using System.Collections.ObjectModel;

namespace MyBooksApp.Views;

public partial class HomePage : ContentPage
{
    public ObservableCollection<Book> RecentBooks { get; set; } = new();
    public ObservableCollection<Author> Authors { get; set; } = new();

    public HomePage()
    {
        InitializeComponent();
        BindingContext = this;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        RecentBooks.Clear();
        Authors.Clear();

        //List<Book> DBbooks = await App.BookRepository.FindBooksWithAuthorAndCategory();
        HttpResponseMessage bookResult = await HttpClientHelper.GetAsync("Books", "GetBooks");
        List<Book> books = JsonConvert.DeserializeObject<List<Book>>(await bookResult.Content.ReadAsStringAsync());

        //List<Author> DBauthors = await App.AuthorRepository.GetAuthorsWithBooksAsync();
        HttpResponseMessage authorResult = await HttpClientHelper.GetAsync("Authors", "GetAuthors");
        if (authorResult.StatusCode != System.Net.HttpStatusCode.OK)
        {
            await DisplayAlert("Connection Error!", "Warning", "");
        }
        List<Author> authors = JsonConvert.DeserializeObject<List<Author>>(await authorResult.Content.ReadAsStringAsync());

        foreach (var item in books)
        {
            RecentBooks.Add(item);
        }
        foreach (var item in authors)
        {
            Authors.Add(item);
        }
    }

    private void BookCollection_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {

    }

    private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
    {
        Book selectedBook = (Book)e.Parameter;

        if (selectedBook == null || selectedBook.PDFPath == "") return;

        PdfViewerPage p = new(selectedBook);
        Navigation.PushAsync(p);
    }

    private void AuthorCollection_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {

    }

    private void TapGestureRecognizer_Tapped_ViewAllBooks(object sender, TappedEventArgs e)
    {
        ViewAllBooksPage v = new(RecentBooks);
        Navigation.PushAsync(v);
    }
}
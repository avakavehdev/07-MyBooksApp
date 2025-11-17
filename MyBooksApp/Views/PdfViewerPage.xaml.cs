using MyBooksData.Models;

namespace MyBooksApp.Views;

public partial class PdfViewerPage : ContentPage
{
    private Book _book;
    public PdfViewerPage(Book book)
    {
        InitializeComponent();
        _book = book;

        if (!string.IsNullOrWhiteSpace(book.PDFPath) && File.Exists(book.PDFPath))
        {
            var stream = File.OpenRead(book.PDFPath);  // Momkene ye milion 0 ya 1 bashe. Data'ye pdf ro be surate ye alame 0 ya 1 mifahme.
            pdfViewer.LoadDocument(stream);   // Inja 0 ya 1 ro tabdil mikne be pdf ke ma mifahmnim va loadesh mikne.
            pdfViewer.GoToPage(_book.LastOpenedPage);
        }
        else
        {
            DisplayAlert("Error", "PDF file not found.", "OK");
        }
    }
    protected async override void OnDisappearing()
    {
        base.OnDisappearing();
        _book.LastOpenedPage = pdfViewer.PageNumber;
        await App.BookRepository.UpdateBookAsync(_book);
    }
}

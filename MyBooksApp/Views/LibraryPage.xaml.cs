using Microsoft.EntityFrameworkCore;
using MyBooksApp.Views.BooksManagement;
using MyBooksData.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MyBooksApp.Views;

public partial class LibraryPage : ContentPage, INotifyPropertyChanged
{
    public ObservableCollection<Book> Books { get; set; } = new();

    public LibraryPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    protected async override void OnAppearing()
    {
        Books.Clear();

        var DBBooksList = await App.BookRepository.FindBooksWithAuthorAndCategory();
        foreach (var item in DBBooksList)
            Books.Add(item);
        OnPropertyChanged(nameof(Books));
    }

    private void OnAddBookClicked(object sender, EventArgs e)
    {
        Add_EditBook b = new(null);
        Navigation.PushAsync(b);
    }

    private void OnEditBookClicked(object sender, EventArgs e)
    {
        if (sender is ImageButton button && button.CommandParameter is Book selectedBook)
        {
            Add_EditBook a = new(selectedBook);
            Navigation.PushAsync(a);
        }
    }

    private async void OnDeleteBookClicked(object sender, EventArgs e)
    {
        if (sender is ImageButton button && button.CommandParameter is Book selectedBook)
        {
            bool confirm = await DisplayAlert("Confirm", $"Delete '{selectedBook.Title}'?", "Yes", "Cancel");
            if (!confirm)
                return;

            await App.BookRepository.DeleteBookAsync(selectedBook);
            Books.Remove(selectedBook); // Update UI
        }
        else
        {
            await DisplayAlert("Error", "Could not determine which book to delete.", "OK");
        }
    }
}
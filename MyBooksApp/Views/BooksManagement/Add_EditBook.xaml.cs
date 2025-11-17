using MyBooksApp.Views.AuthorManagement;
using MyBooksApp.Views.CategoryManagement;
using MyBooksData;
using MyBooksData.Models;
using Newtonsoft.Json;

namespace MyBooksApp.Views.BooksManagement;

public partial class Add_EditBook : ContentPage
{
    private byte[] _imageBytes;
    private Book _bookToEdit;
    public Add_EditBook(Book bookToEdit = null)
    {
        InitializeComponent();
        _bookToEdit = bookToEdit;
    }

    public async Task LoadData()
    {
        //List<Author> authors = await App.AuthorRepository.GetAuthorAsync();
        HttpResponseMessage authorResult = await HttpClientHelper.GetAsync("Author", "GetAuthors");
        string recievedJsonFromApi = await authorResult.Content.ReadAsStringAsync();
        List<Author>? authors = JsonConvert.DeserializeObject<List<Author>>(recievedJsonFromApi);
        authorPicker.ItemsSource = authors;

        //List<Category> categories = await App.CategoryRepository.GetCategoriesAsync();
        HttpResponseMessage categoryResult = await HttpClientHelper.GetAsync("Category", "GetCategories");
        string categoryJsonFromApi = await categoryResult.Content.ReadAsStringAsync();
        List<Category>? categories = JsonConvert.DeserializeObject<List<Category>>(categoryJsonFromApi);
        categoryPicker.ItemsSource = categories;


        if (_bookToEdit != null)
        {
            entryTitle.Text = _bookToEdit.Title;
            entryTotalPages.Text = _bookToEdit.TotalPages.ToString();
            entryLastOpenedPage.Text = _bookToEdit.LastOpenedPage.ToString();
            _imageBytes = _bookToEdit.Image;
            if (_bookToEdit.Image != null)
            {
                imagePreview.Source = ImageSource.FromStream(() => new MemoryStream(_imageBytes)); //Just for showing the image
                imagePreview.IsVisible = true;
            }
            PDFPathOnMobile = _bookToEdit.PDFPath;
            authorPicker.SelectedItem = _bookToEdit.Author;
            categoryPicker.SelectedItem = _bookToEdit.Category;
        }
    }
    protected override void OnAppearing()
    {
        LoadData();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        bool totalPageIsValid = int.TryParse(entryTotalPages.Text, out int totalPageInt);
        bool LastOpenedPageValid = int.TryParse(entryLastOpenedPage.Text, out int LastOpenedPageInt);

        if (entryTitle.Text == "" || totalPageIsValid == false)  //_imageBytes == null *******!!!!!!!!*********
        {
            await DisplayAlert("Missing Information", "Please enter a title, author, valid page number, and select a book cover image.", "OK");
            return;
        }

        if (pdfBytes != null)
        {
            //  Save the PDF (Now write from memory to local file)
            File.WriteAllBytes(PDFPathOnMobile, pdfBytes);
        }

        if (_bookToEdit != null)
        {
            _bookToEdit.Title = entryTitle.Text;
            _bookToEdit.AuthorID = ((Author)authorPicker.SelectedItem).ID;
            _bookToEdit.CategoryID = ((Category)categoryPicker.SelectedItem).ID;
            _bookToEdit.TotalPages = totalPageInt;
            _bookToEdit.LastOpenedPage = LastOpenedPageInt;
            _bookToEdit.Image = _imageBytes;
            _bookToEdit.PDFPath = PDFPathOnMobile;

            //await App.BookRepository.UpdateBookAsync(_bookToEdit);
            await HttpClientHelper.UpdateAsync("Books", "UpdateBook", _bookToEdit);

            await Navigation.PopAsync();
        }
        else
        {
            Book b = new()
            {
                Id = Guid.NewGuid(),
                Title = entryTitle.Text,
                AuthorID = ((Author)authorPicker.SelectedItem).ID,
                CategoryID = ((Category)categoryPicker.SelectedItem).ID,
                TotalPages = totalPageInt,
                LastOpenedPage = LastOpenedPageInt,
                Image = _imageBytes,
                PDFPath = PDFPathOnMobile
            };
            //await App.BookRepository.SaveBookAsync(b);
            await HttpClientHelper.SaveAsync("Books", "SaveBook", b);
        }
        try
        {
            await DisplayAlert("Success", "Book saved successfully.", "OK");
            await Navigation.PopAsync(); // Go back to the previous page
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "An error occurred while saving the book.\n" + ex.Message, "OK");
        }
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }

    private async void OnPickImageClicked(object sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                FileTypes = FilePickerFileType.Images,
                PickerTitle = "Select a book cover"
            });

            if (result != null)
            {
                using var stream = await result.OpenReadAsync();
                using var memoryStream = new MemoryStream();
                await stream.CopyToAsync(memoryStream);
                _imageBytes = memoryStream.ToArray();

                // Show preview (if you have an Image in XAML named imagePreview)
                imagePreview.Source = ImageSource.FromStream(() => new MemoryStream(_imageBytes));
                imagePreview.IsVisible = true;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "Failed to pick image: " + ex.Message, "OK");
        }
    }

    public string PDFPathOnMobile = "";
    public byte[] pdfBytes;

    private async void btnChoosePDF_Clicked(object sender, EventArgs e)
    {
        FileResult? result = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Select a PDF file",
            FileTypes = FilePickerFileType.Pdf
        });

        if (result != null)
        {
            string fileName = result.FileName;
            PDFPathOnMobile = Path.Combine(FileSystem.AppDataDirectory, fileName);

            // Read PDF into memory buffer first
            using Stream? sourceStream = await result.OpenReadAsync();
            using MemoryStream memoryStream = new MemoryStream();
            await sourceStream.CopyToAsync(memoryStream);
            pdfBytes = memoryStream.ToArray();  // file in memory

            await DisplayAlert("PDF file is selected successfully.", "Ready to go.", "OK");
        }
    }

    private void btnAddAuthor_Clicked(object sender, EventArgs e)
    {
        AddAuthorPage a = new();
        Navigation.PushAsync(a);
    }

    private void btnAddCategory_Clicked(object sender, EventArgs e)
    {
        AddCategoryPage a = new();
        Navigation.PushAsync(a);
    }
}
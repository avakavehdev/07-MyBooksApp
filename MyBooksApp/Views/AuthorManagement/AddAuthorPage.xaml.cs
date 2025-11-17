using MyBooksData;
using MyBooksData.Models;

namespace MyBooksApp.Views.AuthorManagement;

public partial class AddAuthorPage : ContentPage
{
    private byte[] _imageBytes;

    public AddAuthorPage()
    {
        InitializeComponent();
    }

    private void entryName_Completed(object sender, EventArgs e)
    {
        entryCountry.Focus();
    }

    private void entryCountry_Completed(object sender, EventArgs e)
    {
        datePickerDOB.Focus(); // Sets focus to date picker (not visual), or skip to bio if needed
    }

    private async void btnChooseImage_Clicked(object sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                FileTypes = FilePickerFileType.Images,
                PickerTitle = "Select Author image"
            });

            if (result != null)
            {
                using Stream stream = await result.OpenReadAsync();
                using MemoryStream memoryStream = new MemoryStream();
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

    private async void btnSaveAuthor_Clicked(object sender, EventArgs e)
    {
        if (entryName.Text == null)
        {
            await DisplayAlert("Validation Error", "Please enter the author's name.", "OK");
            return;
        }

        Author a = new()
        {
            ID = Guid.NewGuid(),
            Name = entryName.Text,
            Image = _imageBytes,
            Biography = editorBio.Text,
            DateOfBirth = datePickerDOB.Date,
            Country = entryCountry.Text,
        };
        try
        {
            //await App.AuthorRepository.SaveAuthorAsync(a);
            HttpResponseMessage res = await HttpClientHelper.SaveAsync("Authors", "SaveAuthors", a);
            if (res.StatusCode == System.Net.HttpStatusCode.OK)
            {
                await DisplayAlert("Success", "Author saved successfully.", "OK");
                await Navigation.PopAsync(); // Go back to the previous page
            }
            else
            {
                await DisplayAlert("Error", "Connection Problem", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "An error occurred while saving the book.\n" + ex.Message, "OK");
        }
    }

    private void btnCancel_Clicked(object sender, EventArgs e)
    {

    }
}
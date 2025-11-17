using MyBooksData;
using MyBooksData.Models;

namespace MyBooksApp.Views.CategoryManagement;

public partial class AddCategoryPage : ContentPage
{
    public AddCategoryPage()
    {
        InitializeComponent();
    }


    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (entryCategoryName.Text == null || editorDescription.Text == null)
        {
            await DisplayAlert("Missing Information", "Please enter a category name and description.", "OK");
            return;
        }
        Category c = new()
        {
            ID = Guid.NewGuid(),
            Name = entryCategoryName.Text,
            Description = editorDescription.Text,
        };

        try
        {
            //await App.CategoryRepository.SaveCategoryAsync(c);
            await HttpClientHelper.SaveAsync("Categories", "SaveCategories", c);

            await DisplayAlert("Success", "Category saved successfully.", "OK");
            await Navigation.PopAsync(); // Go back to the previous page
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "An error occurred while saving the Category.\n" + ex.Message, "OK");
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Cancel", "Are you sure you want to cancel?", "Yes", "No");
        if (confirm)
        {
            await Navigation.PopAsync(); // Go back to the previous page
        }
    }
}
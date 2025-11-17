using MyBooksApp.Views.CategoryManagement;

namespace MyBooksApp.Views;

public partial class CategoriesPage : ContentPage
{
    public CategoriesPage()
    {
        InitializeComponent();
    }

    protected async override void OnAppearing()
    {
        categoryCollectionView.ItemsSource = await App.CategoryRepository.GetCategoriesAsync();
    }
    private void OnTextBooksClicked(object sender, EventArgs e)
    {

    }

    private void OnAudioBooksClicked(object sender, EventArgs e)
    {

    }

    private void OnAddCategoryClicked(object sender, EventArgs e)
    {
        AddCategoryPage a = new();
        Navigation.PushAsync(a);
    }

    private void OnEditBookClicked(object sender, EventArgs e)
    {

    }

    private void OnDeleteBookClicked(object sender, EventArgs e)
    {

    }
}
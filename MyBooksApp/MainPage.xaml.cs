using MyBooksApp.Views;

namespace MyBooksApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void btnSignUp_Clicked(object sender, EventArgs e)
        {
            SignUpPage s = new();
            Navigation.PushAsync(s);
        }

        private void btnLoging_Clicked(object sender, EventArgs e)
        {
            LoginPage l = new();
            Navigation.PushAsync(l);
        }
    }
}

using MyBooksData;
using MyBooksData.Models;
using Newtonsoft.Json;

namespace MyBooksApp.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void btnLogin_Clicked(object sender, EventArgs e)
    {
        if (txtentryEmail.Text == "" || txtentryPassword.Text == "")
        {
            await DisplayAlert("Error", "Please fill in all fields.", "OK");
            return;
        }

        //User? user = await App.UserRepository.Login(txtentryEmail.Text, txtentryPassword.Text); // Ghablan az Repository un user ro peyda mikardim. 
        HttpResponseMessage userResult = await HttpClientHelper.GetAsync("Users", "GetUser", txtentryEmail.Text, txtentryPassword.Text);  // Alan az server (Api)
        string recievedJsonFromApi = await userResult.Content.ReadAsStringAsync();
        User? user = JsonConvert.DeserializeObject<User?>(recievedJsonFromApi);

        if (user == null)
        {
            await DisplayAlert("Login Failed", "Invalid email or password.", "OK");
            return;
        }

        if (user.PasswordHash != txtentryPassword.Text)
        {
            await DisplayAlert("Login Failed", "Incorrect password.", "OK");
            return;
        }

        //Set MainPage to AppShell after successful login
        Application.Current.MainPage = new AppShell();
    }
}
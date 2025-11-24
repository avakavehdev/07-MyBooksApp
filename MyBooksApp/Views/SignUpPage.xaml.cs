using MyBooksData;
using MyBooksData.Models;
using System.Text.RegularExpressions;

namespace MyBooksApp.Views;

public partial class SignUpPage : ContentPage
{
    public SignUpPage()
    {
        InitializeComponent();

        var tapGesture = new TapGestureRecognizer();
        tapGesture.Tapped += async (s, e) =>
        {
            await Navigation.PushAsync(new LoginPage());
        };

        loginLink.GestureRecognizers.Add(tapGesture);
    }

    private async void btnSignUp_Clicked(object sender, EventArgs e)
    {
        if (txtFullName.Text == "" || txtEmail.Text == "" || txtPassword.Text == "" || txtConfirm.Text == "")
        {
            DisplayAlert("Error", "Please fill in all fields.", "OK");
            return;
        }

        if (txtPassword.Text != txtConfirm.Text)
        {
            DisplayAlert("Error", "The passwords do not match.", "OK");
            return;
        }

        if (txtPassword.Text.ToLower().Contains(txtFullName.Text.ToLower()))
        {
            lblPasswordStrength.Text = "The Password shouldn't contain the name";
            return;
        }

        User newUser = new User()
        {
            Id = Guid.NewGuid(),
            Email = txtEmail.Text,
            DisplayName = txtFullName.Text,
            PasswordHash = txtPassword.Text,
            CreatedAt = DateTime.Now,
        };

        try
        {
            //await App.UserRepository.SaveUserAsync(newUser);
            HttpResponseMessage res = await HttpClientHelper.SaveAsync("Users", "SaveUser", newUser);

            await DisplayAlert("Success", "Account created successfully!", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "There was a problem creating your account.\n" + ex.Message, "OK");
            return;
        }
    }

    private void btnLogin_Clicked(object sender, EventArgs e)
    {
        LoginPage l = new();
        Navigation.PushAsync(l);
    }

    private void txtEmail_Completed(object sender, EventArgs e)
    {
        if (IsValidEmail(txtEmail.Text) == true)
        {
            lblEmailValidation.Text = "Email is accepted";
            lblEmailValidation.TextColor = Colors.ForestGreen;
        }
        else
        {
            lblEmailValidation.Text = "Email is not accepted";
            lblEmailValidation.TextColor = Colors.Red;
        }
        lblEmailValidation.IsVisible = true;
    }
    private bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
    }

    private void OnLoginTapped(object sender, TappedEventArgs e)
    {
        LoginPage l = new();
        l.Navigation.PushAsync(l);
    }

    private void entryPassword_TextChanged(object sender, TextChangedEventArgs e)
    {
        string password = txtPassword.Text;
        string strength = GetPasswordStrength(password);

        lblPasswordStrength.IsVisible = true;
        lblPasswordStrength.Text = $"Strength: {strength}";

        if (txtPassword.Text.ToLower().Contains(txtFullName.Text.ToLower()))
        {
            lblPasswordStrength.Text = "The Password shouldn't contain the name";
            strength = "Weak";
        }

        switch (strength)
        {
            case "Weak":
                lblPasswordStrength.TextColor = Colors.Red;
                break;
            case "Medium":
                lblPasswordStrength.TextColor = Colors.Orange;
                break;
            case "Strong":
                lblPasswordStrength.TextColor = Colors.Green;
                break;
        }
    }
    private string GetPasswordStrength(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return "Weak";

        int score = 0;

        if (password.Length >= 8) score++;
        if (Regex.IsMatch(password, @"[a-z]")) score++;
        if (Regex.IsMatch(password, @"[A-Z]")) score++;
        if (Regex.IsMatch(password, @"[0-9]")) score++;
        if (Regex.IsMatch(password, @"[\W_]")) score++; // special characters

        return score switch
        {
            <= 2 => "Weak",
            3 or 4 => "Medium",
            5 => "Strong",
            _ => "Weak"
        };
    }
}
using System.Net.Http.Json;

namespace BillingSystemMobile
{
    public class LoginResponse
    {
        public int UserID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public partial class LoginPage : ContentPage
    {
        // The Activity 10 instructions use localhost when running on Windows.
        private const string ApiBase = "http://localhost:5140";
        private readonly HttpClient _http = new HttpClient();

        public LoginPage()
        {
            InitializeComponent();
        }

        private void OnPasswordCompleted(object sender, EventArgs e)
        {
            OnLoginClicked(sender, e);
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            lblError.IsVisible = false;
            lblError.Text = string.Empty;

            if (string.IsNullOrWhiteSpace(entryUsername.Text))
            {
                ShowError("Please enter your username.");
                return;
            }

            if (string.IsNullOrWhiteSpace(entryPassword.Text))
            {
                ShowError("Please enter your password.");
                return;
            }

            btnLogin.IsEnabled = false;
            btnLogin.Text = "Logging in...";

            try
            {
                var loginData = new
                {
                    username = entryUsername.Text.Trim(),
                    password = entryPassword.Text
                };

                using var response = await _http.PostAsJsonAsync(
                    $"{ApiBase}/api/auth/login", loginData);

                if (response.IsSuccessStatusCode)
                {
                    await Shell.Current.GoToAsync("//MainPage");
                }
                else if (response.StatusCode ==
                         System.Net.HttpStatusCode.Unauthorized)
                {
                    ShowError("Invalid username or password, or account is not authorized for mobile access.");
                }
                else
                {
                    ShowError($"Unexpected error: {(int)response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Connection error:\n{ex.Message}");
            }
            finally
            {
                btnLogin.IsEnabled = true;
                btnLogin.Text = "Log In";
            }
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.IsVisible = true;
        }
    }
}

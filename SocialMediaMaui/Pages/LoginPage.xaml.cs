using SocialMediaMaui.ViewModels;

namespace SocialMediaMaui.Pages;

public partial class LoginPage : ContentPage
{
	public LoginPage(LoginViewModel loginViewModel)
	{
		InitializeComponent();
        BindingContext = loginViewModel;
	}

    private async void RegisterBtn_Clicked(object sender, EventArgs e)
    {
		await Shell.Current.GoToAsync(nameof(RegisterPage));
    }

  //  private async void LoginBtn_Clicked(object sender, EventArgs e)
  //  {
		//await Shell.Current.GoToAsync($"//{nameof(HomePage)}");
  //  }
}
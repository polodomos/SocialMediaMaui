using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SocialMediaMaui.Apis;
using SocialMediaMaui.Pages;
using SocialMediaMaui.Services;
using SocialMediaMaui.Shared.Dtos;

namespace SocialMediaMaui.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    private readonly IAuthApi _authApi;
    private readonly AuthService _authService;

    public LoginViewModel(IAuthApi authApi, AuthService authService)
    {
        _authApi = authApi;
        _authService = authService;
    }

    [ObservableProperty]
    private string _email;

    [ObservableProperty]
    private string _password;

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            await ToastAsync("All fields are required");
            return;
        }

        // Make Api Call

        await MakeApiCall(async () =>
        {
            var registerDto = new LoginDto(Email, Password);
            var result = await _authApi.LoginAsync(registerDto);

            if (!result.IsSuccess)
            {
                await ShowErrorAlertAsync(result.Error);
                return;
            }

            LoginResponseDto loginResponse = result.Data;

            _authService.Login(loginResponse);

            await NavigateAsync($"//{nameof(HomePage)}");
        });
    }
}
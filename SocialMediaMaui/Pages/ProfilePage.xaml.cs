using SocialMediaMaui.Services;
using SocialMediaMaui.ViewModels;

namespace SocialMediaMaui.Pages;

public partial class ProfilePage : ContentPage
{
    private readonly ProfileViewModel _profileViewModel;
    private readonly RealtimeUpdatesService _realtimeUpdatesService;

    public ProfilePage(ProfileViewModel profileViewModel, RealtimeUpdatesService realtimeUpdatesService)
	{
		InitializeComponent();
		BindingContext = profileViewModel;
        this._profileViewModel = profileViewModel;
        this._realtimeUpdatesService = realtimeUpdatesService;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Configure SignalR Realtime Updates
        _profileViewModel.ConfigureRealtimeUpdates();
    }
    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        // Remve Realtime Update Handlers
        _realtimeUpdatesService.RemoveHandlers(nameof(ProfileViewModel));
    }
}
using SocialMediaMaui.Services;
using SocialMediaMaui.ViewModels;

namespace SocialMediaMaui.Pages;

public partial class NotificationPage : ContentPage
{
    private readonly NotificationViewModel _notificationViewModel;
    private readonly RealtimeUpdatesService _realtimeUpdatesService;

    public NotificationPage(NotificationViewModel notificationViewModel, RealtimeUpdatesService realtimeUpdatesService)
	{
		InitializeComponent();
        BindingContext = notificationViewModel;

        this._notificationViewModel = notificationViewModel;
        this._realtimeUpdatesService = realtimeUpdatesService;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _notificationViewModel.ConfigureRealtimeUpdates();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _realtimeUpdatesService.RemoveHandlers(nameof(NotificationViewModel));
    }
}
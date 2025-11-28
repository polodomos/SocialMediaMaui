using SocialMediaMaui.Services;
using SocialMediaMaui.ViewModels;
#if IOS
using UIKit;
#endif

namespace SocialMediaMaui.Pages;

public partial class PostDetailsPage : ContentPage
{
    private readonly DetailsViewModel _detailsViewModel;
    private readonly RealtimeUpdatesService _realtimeUpdatesService;

    public PostDetailsPage(DetailsViewModel detailsViewModel, RealtimeUpdatesService realtimeUpdatesService)
	{
		InitializeComponent();
		BindingContext = detailsViewModel;
        this._detailsViewModel = detailsViewModel;
        this._realtimeUpdatesService = realtimeUpdatesService;

#if IOS
        var topSafeArea = UIApplication.SharedApplication.Delegate.GetWindow().SafeAreaInsets.Top;
        var statusBarHeight = UIApplication.SharedApplication.StatusBarFrame.Height;

        var topMargin = (topSafeArea - statusBarHeight) * -1;
        topGrid.Margin = new Thickness(0, topMargin, 0, 0);
#endif
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Configure SignalR Realtime Updates
        _detailsViewModel.ConfigureRealtimeUpdates();
    }
    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        // Remve Realtime Update Handlers
        _realtimeUpdatesService.RemoveHandlers(nameof(DetailsViewModel));
    }

    private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
    {
		await Shell.Current.GoToAsync("..", animate: true);
    }


}
using SocialMediaMaui.Services;
using SocialMediaMaui.ViewModels;

namespace SocialMediaMaui.Pages
{
    public partial class HomePage : ContentPage
    {
        private readonly HomeViewModel _homeViewModel;
        private readonly RealtimeUpdatesService _realtimeUpdatesService;

        public HomePage(HomeViewModel homeViewModel, RealtimeUpdatesService realtimeUpdatesService)
        {
            InitializeComponent();
            BindingContext = homeViewModel;
            _homeViewModel = homeViewModel;
            _realtimeUpdatesService = realtimeUpdatesService;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            // Configure SignalR Realtime Updates
            _homeViewModel.ConfigureRealtimeUpdates();
        }
        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            // Remve Realtime Update Handlers
            _realtimeUpdatesService.RemoveHandlers(nameof(HomeViewModel));
        }

        private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(PostDetailsPage), animate: true);
        }

        //private async void AddPost_Tapped_1(object sender, TappedEventArgs e)
        //{
        //    await Shell.Current.GoToAsync(nameof(AddPostPage), animate: true);
        //}

        private async void GoToProfile_Tapped(object sender, TappedEventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(ProfilePage), animate: true);
        }
        private async void GoToNotification_Tapped(object sender, TappedEventArgs e)
        {
            _homeViewModel.IsThereNewNotification = false;
            await Shell.Current.GoToAsync(nameof(NotificationPage), animate: true);
        }
    }

}

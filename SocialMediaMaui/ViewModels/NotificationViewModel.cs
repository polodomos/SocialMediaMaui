using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SocialMediaMaui.Apis;
using SocialMediaMaui.Models;
using SocialMediaMaui.Services;
using SocialMediaMaui.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialMediaMaui.ViewModels;
public partial class NotificationViewModel : BasePostViewModel
{
    private readonly IUserApi _userApi;
    private readonly AuthService _authService;
    private readonly RealtimeUpdatesService _realtimeUpdatesService;

    public NotificationViewModel(IUserApi userApi, AuthService authService, 
        RealtimeUpdatesService realtimeUpdatesService, IPostsApi postsApi) : base(postsApi)
    {
        this._userApi = userApi;
        this._authService = authService;
        this._realtimeUpdatesService = realtimeUpdatesService;

        FetchNotificationsAsync();
    }

    public ObservableCollection<NotificationDto> Notifications { get; set; } = [];

    private int _startIndex = 0;
    private const int PageSize = 50;

    [RelayCommand]
    private async Task FetchNotificationsAsync()
    {
        await MakeApiCall(async () =>
        {
            var notifications = await _userApi.GetNotificationsAsync(_startIndex, PageSize);
            if (notifications.Length > 0)
            {
                if (_startIndex == 0 && Notifications.Count > 0)
                {
                    // Pull to refresh
                    Notifications.Clear();
                }

                _startIndex += notifications.Length;

                foreach (var notification in notifications)
                {
                    Notifications.Add(notification);
                }
            }
        });
    }

    [ObservableProperty]
    private bool _isRefreshing;

    [RelayCommand]
    private async Task RefreshNotificationsAsync()
    {
        _startIndex = 0;
        await FetchNotificationsAsync();
        IsRefreshing = false;
    }

    private async void OnNotificationGenerated(NotificationDto dto)
    {
        if (dto.ForUserId == _authService.User.Id)
        {
            await Shell.Current.Dispatcher.DispatchAsync(() => ToastAsync("New notification"));

            // Handle unexpected edge case
            if(Notifications.Any(n=> n.ForUserId ==  dto.ForUserId && n.When == dto.When && n.PostId == dto.PostId && n.Text == dto.Text))
            {
                // We already have this notificatin on the UI
                return;
            }

            Notifications = [dto, .. Notifications];
            OnPropertyChanged(nameof(Notifications));
        }
    }

    public void ConfigureRealtimeUpdates()
    {
        _realtimeUpdatesService.AddNotificationGeneratedHandler(nameof(NotificationViewModel), OnNotificationGenerated);
    }

    [RelayCommand]
    private async Task OpenPostAsync(Guid? postId)
    {
        if(postId.HasValue && postId != default)
        {
            await MakeApiCall(async () =>
            {
                var post = await PostsApi.GetPostAsync(postId.Value);
                if (post == null)
                {
                    await ToastAsync("Post no longer exists");
                    return;
                }
                GoToDetailsPageCommand.Execute(PostModel.FromDto(post));
            });
        }
    }
}

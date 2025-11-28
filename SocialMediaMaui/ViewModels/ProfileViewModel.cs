using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Refit;
using SocialMediaMaui.Apis;
using SocialMediaMaui.Models;
using SocialMediaMaui.Pages;
using SocialMediaMaui.Services;
using SocialMediaMaui.Shared.Dtos;
using SocialMediaMaui.Shared.Hubs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialMediaMaui.ViewModels;

[QueryProperty(nameof(CroppedPhotoSource), "new-src")]
public partial class ProfileViewModel : BasePostViewModel
{
    private readonly AuthService _authService;
    private readonly IUserApi _userApi;
    private readonly RealtimeUpdatesService _realtimeUpdatesService;

    public ProfileViewModel(IPostsApi postsApi, AuthService authService, 
        IUserApi userApi, RealtimeUpdatesService realtimeUpdatesService) : base(postsApi)
    {
        User = authService.User!;
        _authService = authService;
        _userApi = userApi;
        this._realtimeUpdatesService = realtimeUpdatesService;
        FetchMyPostsAsync();
    }

    [ObservableProperty]
    private LoggedInUser _user;

    [RelayCommand]
    private async Task LogoutAsync()
    {
        if(await Shell.Current.DisplayAlert("Confirm Logout?", "Do you really want to logout?", "Yes", "No"))
        {
            _authService.Logout();
            await NavigateAsync($"//{nameof(LoginPage)}");
        }
    }

    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsBookmarksTabSelected))]
    private bool _isMyPostsTabSelected = true;

    public bool IsBookmarksTabSelected => !IsMyPostsTabSelected;

    private int _myPostsStartIndex = 0;
    public ObservableCollection<PostModel> MyPosts { get; set; } = [];

    private int _bookmarkedPostsStartIndex = 0;
    public ObservableCollection<PostModel> BookmarkedPosts { get; set; } = [];

    private const int PageSize = 4;

    [RelayCommand]
    private async Task SelectMyPostsTabAsync()
    {
        IsMyPostsTabSelected = true;
        // Fetch User Posts
        _myPostsStartIndex = 0;
        await FetchMyPostsAsync();
    }

    [RelayCommand]
    private async Task SelectBookmarkedPostsTabAsync()
    {
        IsMyPostsTabSelected = false;
        // Fetch USer's bookmarked posts
        _bookmarkedPostsStartIndex = 0;
        await FetchBookmarkedPostsAsync();
    }

    [RelayCommand]
    private async Task FetchMyPostsAsync()
    {
        await MakeApiCall(async () =>
        {
            var posts = await _userApi.GetUserPostsAsync(_myPostsStartIndex, PageSize);
            if(posts.Length > 0)
            {
                if(_myPostsStartIndex == 0 && MyPosts.Count > 0)
                {
                    MyPosts.Clear();
                }

                _myPostsStartIndex += posts.Length;

                foreach (var p in posts)
                {
                    MyPosts.Add(PostModel.FromDto(p));
                }
            }
        });
    }

    [RelayCommand]
    private async Task FetchBookmarkedPostsAsync()
    {
        await MakeApiCall(async () =>
        {
            var posts = await _userApi.GetUserBookmarkedPostsAsync(_bookmarkedPostsStartIndex, PageSize);
            if(posts.Length > 0)
            {
                if (_bookmarkedPostsStartIndex == 0 && BookmarkedPosts.Count > 0)
                {
                    BookmarkedPosts.Clear();
                }

                _bookmarkedPostsStartIndex += posts.Length;

                foreach (var p in posts)
                {
                    BookmarkedPosts.Add(PostModel.FromDto(p));
                }
            }
        });
    }

    [RelayCommand]
    private async Task ChangePhotoAsync()
    {
        var selectedPhotoSource = await ChoosetPhotoAsync();
        if (!string.IsNullOrWhiteSpace(selectedPhotoSource))
        {
            var param = new Dictionary<string, object>
            {
                [nameof(CropPhotoPage.PhotoSource)] = selectedPhotoSource
            };

            await NavigateAsync(nameof(CropPhotoPage), param);
        }       
    }

    [ObservableProperty]
    private string? _croppedPhotoSource;

    async partial void OnCroppedPhotoSourceChanged(string? oldValue, string? newValue)
    {
        if (!string.IsNullOrWhiteSpace(newValue))
        {
            await MakeApiCall(async () =>
            {
                var photoName = Path.GetFileName(newValue);
                using var fs = File.OpenRead(newValue);

                var photoStreamPart = new StreamPart(fs, photoName);

                var result = await _userApi.ChangePhotoAsync(photoStreamPart);
                if (!result.IsSuccess)
                {
                    await ShowErrorAlertAsync(result.Error);
                    return;
                }

                var newPhotoUrl = result.Data;

                User = User with { PhotoUrl =  newPhotoUrl };
                _authService.Login(new LoginResponseDto(User, _authService.Token));

                // Change the user photo url in my posts
                //foreach (var post in MyPosts)
                //{
                //    post.UserPhotoUrl = newPhotoUrl;
                //}
            });
        }
    }

    private void OnPostChanged(PostDto post)
    {
        var myPost = MyPosts.FirstOrDefault(p=> p.PostId == post.PostId);
        if(myPost != null)
        {
            myPost.Content = post.Content;
            myPost.PhotoUrl = post.PhotoUrl;
        }

        var bookmarked = BookmarkedPosts.FirstOrDefault(p => p.PostId == post.PostId);
        if (bookmarked != null)
        {
            bookmarked.Content = post.Content;
            bookmarked.PhotoUrl = post.PhotoUrl;
        }
    }
    private void OnPostDeleted(Guid postId)
    {
        var myPost = MyPosts.FirstOrDefault(p => p.PostId == postId);
        if (myPost != null)
        {
            MyPosts.Remove(myPost);
        }

        var bookmarked = BookmarkedPosts.FirstOrDefault(p => p.PostId == postId);
        if (bookmarked != null)
        {
            BookmarkedPosts.Remove(bookmarked);
        }
    }

    private void OnUserPhotoChanged(UserPhotoChangedDto dto)
    {
        if (dto.UserId == User.Id)
        {
            foreach (var p in MyPosts)
            {
                p.UserPhotoUrl = dto.PhotoUrl;
            }            
        }
        foreach (var p in BookmarkedPosts.Where(p => p.UserId == dto.UserId))
        {
            p.UserPhotoUrl = dto.PhotoUrl;
        }
    }

    public void ConfigureRealtimeUpdates()
    {
        _realtimeUpdatesService.AddPostChangedHandler(nameof(ProfileViewModel), OnPostChanged);
        _realtimeUpdatesService.AddPostDeletedHandler(nameof(ProfileViewModel), OnPostDeleted);
        _realtimeUpdatesService.AddUserPhotoChangedHandler(nameof(ProfileViewModel), OnUserPhotoChanged);
    }

    protected override void OnToggleBookmarkAsync(PostModel post)
    {
        var currentPost = BookmarkedPosts.FirstOrDefault(p => p.PostId == post.PostId);
        if (currentPost != null && !post.IsBookmarked)
        {
            BookmarkedPosts.Remove(currentPost);
            _bookmarkedPostsStartIndex--;
        }
    }
}

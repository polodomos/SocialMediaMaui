using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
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

[QueryProperty(nameof(Post), nameof(Post))]
public partial class DetailsViewModel : BasePostViewModel
{
    private readonly AuthService _authService;
    private readonly RealtimeUpdatesService _realtimeUpdatesService;

    public DetailsViewModel(AuthService authService, IPostsApi postsApi, RealtimeUpdatesService realtimeUpdatesService) : base(postsApi)
    {
        _authService = authService;
        _realtimeUpdatesService = realtimeUpdatesService;
        SkipGoToDetailsCommandAction = true;

        ConfigureRealtimeUpdates();
    }


    [ObservableProperty]
    private PostModel _post = new();

    [ObservableProperty]
    private bool _isOwnPost;

    public ObservableCollection<CommentDto> Comments { get; set; } = [];

    async partial void OnPostChanged(PostModel value)
    {
        IsOwnPost = value.UserId == _authService.User?.Id;

        // Fetch the comments
        await FetchCommentsAsync();
    }

    private int _startIndex = 0;
    private const int PageSize = 10;

    [RelayCommand]
    private async Task FetchCommentsAsync()
    {
        await MakeApiCall(async () =>
        {
            var comments = await PostsApi.GetPostCommentsAsync(Post.PostId, _startIndex, PageSize);
            if (comments.Length > 0)
            {
                _startIndex += comments.Length;

                foreach (var c in comments)
                {
                    Comments.Add(c);
                }
            }
        });
    }

    [ObservableProperty]
    private string? _comment;

    [RelayCommand]
    private async Task AddCommentAsync()
    {
        if (string.IsNullOrWhiteSpace(Comment))
        {
            await ToastAsync("Please enter comment");
            return;
        }

        await MakeApiCall(async () =>
        {
            var dto = new SaveCommentDto
            {
                PostId = Post.PostId,
                Content = Comment
            };
            var result = await PostsApi.SaveCommentAsync(Post.PostId, dto);
            if (!result.IsSuccess)
            {
                await ShowErrorAlertAsync(result.Error);
                return;
            }

            // NO need to add newly added comment here
            // As a signalr notification willl be sent to this page, and it wil add this new comment to the ui

            //var newComment = result.Data;
            //Comments = [newComment, .. Comments];
            //OnPropertyChanged(nameof(Comments));
            Comment = null;
        });
    }

    [RelayCommand]
    private async Task DeletePostAsync()
    {
        if (await Shell.Current.DisplayAlert("Confirm?", "Are you sure, you want to delete this post?", "Yes", "No"))
        {
            await MakeApiCall(async () =>
            {
                var result = await PostsApi.DeletePostAsync(Post.PostId);
                if (!result.IsSuccess)
                {
                    await ShowErrorAlertAsync(result.Error);
                    return;
                }
                await ToastAsync("Post deleted");
                await NavigateAsync("..");
            });
        }
    }

    [RelayCommand]
    private async Task EditPostAsync(PostModel post)
    {
        var param = new Dictionary<string, object>()
        {
            [nameof(SavePostViewModel.Post)] = post
        };
        await NavigateAsync(nameof(AddPostPage), param);
    }

    private void OnPostChanged(PostDto post)
    {
        if (Post.PostId == post.PostId)
        {
            Post.Content = post.Content;
            Post.PhotoUrl = post.PhotoUrl;
        }
    }
    private async void OnPostDeleted(Guid postId)
    {
        if(Post.PostId == postId)
        {
            await Shell.Current.Dispatcher.DispatchAsync(() => ToastAsync("Post no longer exists"));
            await NavigateBackAsync();
        }
    }

    private void OnUserPhotoChanged(UserPhotoChangedDto dto)
    {
        if(Post.UserId == dto.UserId)
        {
            Post.UserPhotoUrl = dto.PhotoUrl;

            foreach (var comment in Comments.Where(c=> c.UserId == dto.UserId))
            {
                comment.UserPhotoUrl = dto.PhotoUrl;
            }
        }
    }

    private void OnCommentAdded(CommentDto dto)
    {
        if (dto.PostId == Post.PostId)
        {
            Comments = [dto, .. Comments];
            OnPropertyChanged(nameof(Comments));
        }
    }

    public void ConfigureRealtimeUpdates()
    {
        _realtimeUpdatesService.AddPostChangedHandler(nameof(DetailsViewModel), OnPostChanged);
        _realtimeUpdatesService.AddPostDeletedHandler(nameof(DetailsViewModel), OnPostDeleted);
        _realtimeUpdatesService.AddUserPhotoChangedHandler(nameof(DetailsViewModel), OnUserPhotoChanged);
        _realtimeUpdatesService.AddCommentAddedHandler(nameof(DetailsViewModel), OnCommentAdded);
    }
}

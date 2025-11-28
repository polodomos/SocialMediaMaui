using CommunityToolkit.Mvvm.Input;
using SocialMediaMaui.Apis;
using SocialMediaMaui.Models;
using SocialMediaMaui.Pages;
using SocialMediaMaui.Shared.Dtos;

namespace SocialMediaMaui.ViewModels;

public partial class BasePostViewModel : BaseViewModel, IDisposable
{
    public BasePostViewModel(IPostsApi postsApi)
    {
        PostsApi = postsApi;
    }
    public IPostsApi PostsApi { get; }

    protected bool SkipGoToDetailsCommandAction { get; set; }

    [RelayCommand]
    private async Task GoToDetailsPageAsync(PostModel post)
    {
        if (SkipGoToDetailsCommandAction)
            return;

        var param = new Dictionary<string, object>
        {
            [nameof(DetailsViewModel.Post)] = post
        };
        await NavigateAsync(nameof(PostDetailsPage), param);
    }

    [RelayCommand]
    private async Task ToggleLikeAsync(PostModel post)
    {
        await MakeApiCall(async () =>
        {
            var originalStatus = post.IsLiked;
            post.IsLiked = !post.IsLiked;

            var result = await PostsApi.ToggleLikeAsync(post.PostId);
            if (!result.IsSuccess)
            {
                await ShowErrorAlertAsync(result.Error);
                post.IsLiked = originalStatus;
                return;
            }
        });
    }

    protected virtual void OnToggleBookmarkAsync(PostModel post)
    {
    }

    [RelayCommand]
    private async Task ToggleBookmarkAsync(PostModel post)
    {
        await MakeApiCall(async () =>
        {
            var originalStatus = post.IsBookmarked;
            post.IsBookmarked = !post.IsBookmarked;

            var result = await PostsApi.ToggleBookmarkAsync(post.PostId);
            if (!result.IsSuccess)
            {
                await ShowErrorAlertAsync(result.Error);
                post.IsBookmarked = originalStatus;
                return;
            }

            OnToggleBookmarkAsync(post);
        });
    }

    [RelayCommand]
    private async Task SharePostAsync(PostModel post)
    {
        if (string.IsNullOrWhiteSpace(post.PhotoUrl))
        {
            // Post has only text content
            await Share.Default.RequestAsync(post.Content, "Maui Social");
        }
        else
        {
            // Post has Image/Photo
            var tempPhotoPath = await DownloadPhotoAsync(post.PhotoUrl);
            if (!string.IsNullOrWhiteSpace(tempPhotoPath))
            {
                var shareFile = new ShareFile(tempPhotoPath);
                var shareFileRequest = new ShareFileRequest("Maui Social", shareFile);
                await Share.Default.RequestAsync(shareFileRequest);
            }
        }
    }

    private Dictionary<string, string> _downloadedPhotos = [];
    private HttpClient? _httpClient;
    private async Task<string?> DownloadPhotoAsync(string photoUrl)
    {
        if(_downloadedPhotos.TryGetValue(photoUrl, out var localPhotoPath))
        {
            // We already downloaded this photo
            return localPhotoPath;
        }

        IsBusy = true;
        try
        {
            _httpClient ??= new HttpClient();

            var photoBytes = await _httpClient.GetByteArrayAsync(photoUrl);

            var localPath = Path.Combine(FileSystem.CacheDirectory, "share");
            if (!Directory.Exists(localPath))
                Directory.CreateDirectory(localPath);

            var photoName = Path.GetFileName(photoUrl);
            localPhotoPath = Path.Combine(localPath, photoName);

            File.WriteAllBytes(localPhotoPath, photoBytes);

            _downloadedPhotos[photoUrl] = localPhotoPath;

            return localPhotoPath;
        }
        catch (Exception ex)
        {
            await ShowErrorAlertAsync(ex.Message);
            return null;
        }
        finally
        {
            IsBusy = false;
        }
    }

    public void Dispose()
    {
        _httpClient?.Dispose();

        // CLenaup the downloaded local.cached photos
        foreach (var (_, localPhotoPath) in _downloadedPhotos)
        {
            if(File.Exists(localPhotoPath))
                File.Delete(localPhotoPath);
        }
    }
}
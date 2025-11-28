using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Storage;
using Refit;
using SocialMediaMaui.Apis;
using SocialMediaMaui.Models;
using SocialMediaMaui.Pages;
using SocialMediaMaui.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SocialMediaMaui.ViewModels;

[QueryProperty(nameof(Post), nameof(Post))]
public partial class SavePostViewModel : BaseViewModel
{
    private readonly IPostsApi _postsApi;
    public SavePostViewModel(IPostsApi postsApi)
    {
        _postsApi = postsApi;
    }

    [ObservableProperty]
    private string _content = string.Empty;

    [ObservableProperty]
    private string _photoPath = string.Empty;

    [RelayCommand]
    private async Task SelectPhotoAsync()
    {
        var selectedPhotoSource = await ChoosetPhotoAsync();
        if (!string.IsNullOrWhiteSpace(selectedPhotoSource))
        {
            PhotoPath = selectedPhotoSource;
        }
    }

    [RelayCommand]
    private void RemovePhoto()
    {
        PhotoPath = "";
    }

    private string? _existingPhotoUrl;
    [RelayCommand]
    private async Task SavePostAsync()
    {
        if (string.IsNullOrWhiteSpace(Content) && string.IsNullOrWhiteSpace(PhotoPath))
        {
            await ToastAsync("Either content or photo is required");
            return;
        }

        await MakeApiCall(async () =>
        {
            StreamPart? photoStreamPart = null;
            if (!string.IsNullOrWhiteSpace(PhotoPath) && _existingPhotoUrl != PhotoPath)
            {
                var fileName = Path.GetFileName(PhotoPath);
                var fileStream = File.OpenRead(PhotoPath);
                photoStreamPart = new StreamPart(fileStream, fileName);
            }
            var dto = new SavePostDto
            {
                Content = Content,
                PostId = Post?.PostId ?? default
            };

            if (!string.IsNullOrWhiteSpace(_existingPhotoUrl) && string.IsNullOrWhiteSpace(PhotoPath))
            {
                // We have existing photo
                // but the PhotoPath is null
                // that means we are in edit case and user removed the photo
                dto.IsExistingPhotoRemoved = true;
            }

            var serializedSavePostDto = JsonSerializer.Serialize(dto);

            var result = await _postsApi.SavePostAsync(photoStreamPart, serializedSavePostDto);
            if (!result.IsSuccess)
            {
                await ShowErrorAlertAsync(result.Error);
                return;
            }

            await ToastAsync("Post saved");
            Content = null;
            PhotoPath = "";

            var savedPost = PostModel.FromDto(result.Data);

            await NavigateAsync("..", new Dictionary<string, object> { [nameof(DetailsViewModel.Post)] = savedPost });
        });
    }

    [ObservableProperty]
    private PostModel? _post;

    partial void OnPostChanged(PostModel? value)
    {
        if (value is not null)
        {
            Content = Post.Content;
            PhotoPath = Post.PhotoUrl ?? "";
            _existingPhotoUrl = Post.PhotoUrl;
        }
    }
}

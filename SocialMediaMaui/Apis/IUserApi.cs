using Microsoft.AspNetCore.Http;
using Refit;
using SocialMediaMaui.Shared.Dtos;

namespace SocialMediaMaui.Apis;

[Headers("Authorization: Bearer ")]
public interface IUserApi
{
    [Multipart]
    [Post("/api/user/change-photo")]
    Task<ApiResult<string>> ChangePhotoAsync(StreamPart photo);

    [Get("/api/user/posts")]
    Task<PostDto[]> GetUserPostsAsync(int startIndex, int pageSize);

    [Get("/api/user/bookmarked-posts")]
    Task<PostDto[]> GetUserBookmarkedPostsAsync(int startIndex, int pageSize);

    [Get("/api/user/notifications")]
    Task<NotificationDto[]> GetNotificationsAsync(int startIndex, int pageSize);
}

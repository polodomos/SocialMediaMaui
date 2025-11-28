using CommunityToolkit.Mvvm.ComponentModel;
using SocialMediaMaui.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SocialMediaMaui.Models;
public partial class PostModel: ObservableObject
{
    public Guid PostId { get; set; }

    public Guid UserId { get; set; }
    public string UserName { get; set; }

    [ObservableProperty, NotifyPropertyChangedFor(nameof(UserPhoto))]
    private string? _userPhotoUrl;
    public string UserPhoto => string.IsNullOrWhiteSpace(UserPhotoUrl) ? "user.png" : UserPhotoUrl;

    [ObservableProperty]
    public string? _content;

    [ObservableProperty]
    public string? _photoUrl;

    public DateTime PostedOnDisplay { get; set; }
            
    public string PostTemplateContentViewName
    {
        get
        {
            if (string.IsNullOrWhiteSpace(PhotoUrl))
            {
                // We have only text content
                return "WithNoImage";
            }
            if (string.IsNullOrWhiteSpace(Content))
            {
                // We have only Photo/image
                return "ImageOnly";
            }
            // We have both
            return "WithImage";
        }
    }

    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsLikedIcon))]
    private bool _isLiked;

    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsBookmarkedIcon))]
    private bool _isBookmarked;
        
    public string IsLikedIcon => IsLiked ? "heart_f.png" : "heart.png";
        
    public string IsBookmarkedIcon => IsBookmarked ? "bookmark_f.png" : "bookmark.png";

    public static PostModel FromDto(PostDto dto) =>
        new()
        {
            PostId = dto.PostId,
            Content = dto.Content,
            IsBookmarked = dto.IsBookmarked,
            IsLiked = dto.IsLiked,
            PhotoUrl = dto.PhotoUrl,
            PostedOnDisplay = dto.PostedOnDisplay,
            UserId = dto.UserId,
            UserName = dto.UserName,
            UserPhotoUrl = dto.UserPhotoUrl
        };
}

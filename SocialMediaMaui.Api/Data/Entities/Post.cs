using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace SocialMediaMaui.Api.Data.Entities;

public class Post
{
    [Key]
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public virtual User User { get; set; }

    public string? Content { get; set; }

    [Comment("Physical path of the image")] // So that we can move or delete the images from the physical location
    public string? PhotoPath { get; set; }
    public string? PhotoUrl { get; set; } // So that it can be consumed by other apps (mobile app)

    public DateTime PostedOn { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public bool IsDeleted { get; set; }
}

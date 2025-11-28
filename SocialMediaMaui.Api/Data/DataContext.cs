using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using SocialMediaMaui.Api.Data.Entities;
using SocialMediaMaui.Shared.Dtos;

namespace SocialMediaMaui.Api.Data;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
    }

    public DbSet<Bookmarks> Bookmarks { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<Likes> Likes { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<Post> Posts { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PostDto>().HasNoKey();

        modelBuilder.Entity<Bookmarks>(e =>
        {
            e.HasKey(b => new { b.PostId, b.UserId });
            e.HasOne(b => b.User)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Likes>(e =>
        {
            e.HasKey(b => new { b.PostId, b.UserId });
            e.HasOne(b => b.User)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Comment>()
            .HasOne(c => c.User)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Notification>()
            .HasOne(c => c.User)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Notification>()
            .HasOne(c => c.Post)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
    }
}

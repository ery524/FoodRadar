using FoodRadar.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodRadar.Web.Data;

public sealed class FoodRadarDbContext(DbContextOptions<FoodRadarDbContext> options) : DbContext(options)
{
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<RestaurantSocialAccount> RestaurantSocialAccounts => Set<RestaurantSocialAccount>();
    public DbSet<SocialContentItem> SocialContentItems => Set<SocialContentItem>();
    public DbSet<HypeScoreSnapshot> HypeScoreSnapshots => Set<HypeScoreSnapshot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Restaurant>(entity =>
        {
            entity.HasKey(restaurant => restaurant.Id);
            entity.Property(restaurant => restaurant.Name).HasMaxLength(160).IsRequired();
            entity.Property(restaurant => restaurant.Cuisine).HasMaxLength(80).IsRequired();
            entity.Property(restaurant => restaurant.Price).HasMaxLength(8).IsRequired();
            entity.Property(restaurant => restaurant.Distance).HasMaxLength(16).IsRequired();
            entity.Property(restaurant => restaurant.Address).HasMaxLength(240).IsRequired();
            entity.Property(restaurant => restaurant.Hours).HasMaxLength(80).IsRequired();
            entity.Property(restaurant => restaurant.Image).HasMaxLength(1000).IsRequired();
            entity.Property(restaurant => restaurant.Description).HasMaxLength(2000).IsRequired();
            entity.HasIndex(restaurant => restaurant.Name);
        });

        modelBuilder.Entity<RestaurantSocialAccount>(entity =>
        {
            entity.HasKey(account => account.Id);
            entity.Property(account => account.Platform).HasMaxLength(32).IsRequired();
            entity.Property(account => account.AccountUrl).HasMaxLength(1000).IsRequired();
            entity.Property(account => account.ExternalAccountId).HasMaxLength(256);
            entity.HasIndex(account => new { account.Platform, account.ExternalAccountId });
            entity.HasOne(account => account.Restaurant)
                .WithMany(restaurant => restaurant.SocialAccounts)
                .HasForeignKey(account => account.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SocialContentItem>(entity =>
        {
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Platform).HasMaxLength(32).IsRequired();
            entity.Property(item => item.ExternalContentId).HasMaxLength(256).IsRequired();
            entity.Property(item => item.ContentUrl).HasMaxLength(1000).IsRequired();
            entity.Property(item => item.Kind).HasMaxLength(24).IsRequired();
            entity.Property(item => item.ParentExternalId).HasMaxLength(256);
            entity.Property(item => item.Text).HasMaxLength(4000);
            entity.Property(item => item.Sentiment).HasMaxLength(32);
            entity.HasIndex(item => new { item.Platform, item.ExternalContentId }).IsUnique();
            entity.HasIndex(item => new { item.RestaurantId, item.PublishedAt });
            entity.HasOne(item => item.Restaurant)
                .WithMany(restaurant => restaurant.SocialContent)
                .HasForeignKey(item => item.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<HypeScoreSnapshot>(entity =>
        {
            entity.HasKey(snapshot => snapshot.Id);
            entity.Property(snapshot => snapshot.SourcesJson).HasMaxLength(2000).IsRequired();
            entity.HasIndex(snapshot => new { snapshot.RestaurantId, snapshot.CalculatedAt });
            entity.HasOne(snapshot => snapshot.Restaurant)
                .WithMany(restaurant => restaurant.HypeHistory)
                .HasForeignKey(snapshot => snapshot.RestaurantId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}

namespace FoodRadar.Shared.Models;

public sealed class Restaurant
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Cuisine { get; set; } = string.Empty;
    public string Price { get; set; } = string.Empty;
    public string Distance { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Hours { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public int NewReviewGrowth { get; set; }
    public double RatingGrowth { get; set; }
    public int MapX { get; set; }
    public int MapY { get; set; }
    public bool IsOpen { get; set; }

    public List<RestaurantSocialAccount> SocialAccounts { get; set; } = [];
    public List<SocialContentItem> SocialContent { get; set; } = [];
    public List<HypeScoreSnapshot> HypeHistory { get; set; } = [];
}

public sealed class RestaurantSocialAccount
{
    public int Id { get; set; }
    public int RestaurantId { get; set; }
    public Restaurant Restaurant { get; set; } = null!;
    public string Platform { get; set; } = string.Empty;
    public string AccountUrl { get; set; } = string.Empty;
    public string? ExternalAccountId { get; set; }
    public bool IsVerified { get; set; }
    public DateTimeOffset? LastSyncedAt { get; set; }
}

public sealed class SocialContentItem
{
    public long Id { get; set; }
    public int RestaurantId { get; set; }
    public Restaurant Restaurant { get; set; } = null!;
    public string Platform { get; set; } = string.Empty;
    public string ExternalContentId { get; set; } = string.Empty;
    public string ContentUrl { get; set; } = string.Empty;
    public string Kind { get; set; } = "Comment";
    public string? ParentExternalId { get; set; }
    public string? Text { get; set; }
    public string? Sentiment { get; set; }
    public int LikeCount { get; set; }
    public DateTimeOffset PublishedAt { get; set; }
    public DateTimeOffset ImportedAt { get; set; }
}

public sealed class HypeScoreSnapshot
{
    public long Id { get; set; }
    public int RestaurantId { get; set; }
    public Restaurant Restaurant { get; set; } = null!;
    public int Score { get; set; }
    public string SourcesJson { get; set; } = "[]";
    public DateTimeOffset CalculatedAt { get; set; }
}

namespace FoodRadar.Web.Integrations;

public sealed class IntegrationOptions
{
    public AiOptions Ai { get; set; } = new();
    public SocialOptions Social { get; set; } = new();
}

public sealed class AiOptions
{
    public string Provider { get; set; } = "OpenAI-compatible";
    public string BaseUrl { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}

public sealed class SocialOptions
{
    public PlatformOptions TikTok { get; set; } = new();
    public PlatformOptions Instagram { get; set; } = new();
    public PlatformOptions YouTube { get; set; } = new();
}

public sealed class PlatformOptions
{
    public bool Enabled { get; set; }
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}

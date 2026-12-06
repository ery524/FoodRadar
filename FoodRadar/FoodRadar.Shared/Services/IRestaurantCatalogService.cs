using FoodRadar.Shared.Models;

namespace FoodRadar.Shared.Services;

public interface IRestaurantCatalogService
{
    Task<IReadOnlyList<Restaurant>> GetRestaurantsAsync(CancellationToken cancellationToken = default);
}

public sealed class DemoRestaurantCatalogService : IRestaurantCatalogService
{
    public Task<IReadOnlyList<Restaurant>> GetRestaurantsAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Restaurant>>(SampleRestaurants);

    public static readonly List<Restaurant> SampleRestaurants =
    [
        new()
        {
            Id = 1, Name = "Trattoria Da Vinci", Cuisine = "Italienisch", Price = "€€", Distance = "0.8",
            Address = "Frankfurter Straße 12", Hours = "bis 22:00",
            Image = "https://images.unsplash.com/photo-1555396273-367ea4eb4db5?auto=format&fit=crop&w=900&q=85",
            Description = "Hausgemachte Pasta, ein herzlicher Empfang und ein kleiner Hauch Italien mitten in Olpe.",
            Rating = 4.8, ReviewCount = 186, NewReviewGrowth = 68, RatingGrowth = 0.3, MapX = 21, MapY = 29, IsOpen = true
        },
        new()
        {
            Id = 2, Name = "Wirtshaus am Markt", Cuisine = "Deutsch", Price = "€€", Distance = "0.4",
            Address = "Martinstraße 3", Hours = "bis 23:00",
            Image = "https://images.unsplash.com/photo-1517248135467-4c7edcad34c4?auto=format&fit=crop&w=900&q=85",
            Description = "Regionale Klassiker, gemütliche Stuben und Zutaten aus dem Sauerland – bewährt und beliebt.",
            Rating = 4.7, ReviewCount = 842, NewReviewGrowth = 9, RatingGrowth = 0.1, MapX = 49, MapY = 44, IsOpen = true
        },
        new()
        {
            Id = 3, Name = "Nori & Rice", Cuisine = "Asiatisch", Price = "€€", Distance = "1.2",
            Address = "Westfälische Straße 20", Hours = "bis 21:30",
            Image = "https://images.unsplash.com/photo-1579871494447-9811cf80d66c?auto=format&fit=crop&w=900&q=85",
            Description = "Kleine Sushi-Bar mit frischen Bowls und viel Liebe zum Detail. Noch ein Geheimtipp unter Locals.",
            Rating = 4.9, ReviewCount = 96, NewReviewGrowth = 24, RatingGrowth = 0.2, MapX = 70, MapY = 24, IsOpen = true
        },
        new()
        {
            Id = 4, Name = "Bergisches Burgerwerk", Cuisine = "Burger", Price = "€", Distance = "2.1",
            Address = "Kölner Straße 81", Hours = "bis 22:00",
            Image = "https://images.unsplash.com/photo-1555939594-58d7cb561ad1?auto=format&fit=crop&w=900&q=85",
            Description = "Saftige Smash-Burger, knusprige Pommes und hausgemachte Soßen – gerade in aller Munde.",
            Rating = 4.6, ReviewCount = 324, NewReviewGrowth = 51, RatingGrowth = 0.2, MapX = 32, MapY = 63, IsOpen = true
        },
        new()
        {
            Id = 5, Name = "Café am Biggesee", Cuisine = "Deutsch", Price = "€", Distance = "3.8",
            Address = "Seeweg 7", Hours = "bis 18:00",
            Image = "https://images.unsplash.com/photo-1501339847302-ac426a4a7cbb?auto=format&fit=crop&w=900&q=85",
            Description = "Kaffee, Kuchen und Seeblick. Ein entspannter Zwischenstopp für deinen nächsten Spaziergang.",
            Rating = 4.5, ReviewCount = 211, NewReviewGrowth = 13, RatingGrowth = 0.1, MapX = 78, MapY = 70, IsOpen = true
        },
        new()
        {
            Id = 6, Name = "La Piazza", Cuisine = "Italienisch", Price = "€€€", Distance = "0.6",
            Address = "Am Bahnhof 2", Hours = "bis 22:30",
            Image = "https://images.unsplash.com/photo-1414235077428-338989a2e8c0?auto=format&fit=crop&w=900&q=85",
            Description = "Ein schöner Abend mit saisonaler Küche, ausgewählten Weinen und italienischer Gastfreundschaft.",
            Rating = 4.6, ReviewCount = 519, NewReviewGrowth = 18, RatingGrowth = 0.1, MapX = 57, MapY = 16, IsOpen = false
        }
    ];
}

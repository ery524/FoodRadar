using FoodRadar.Shared.Models;
using FoodRadar.Shared.Services;

namespace FoodRadar.Web.Data;

public static class RestaurantSeedData
{
    public static Restaurant[] Restaurants => [.. DemoRestaurantCatalogService.SampleRestaurants.Select(Clone)];

    private static Restaurant Clone(Restaurant restaurant) => new()
    {
        Id = restaurant.Id,
        Name = restaurant.Name,
        Cuisine = restaurant.Cuisine,
        Price = restaurant.Price,
        Distance = restaurant.Distance,
        Address = restaurant.Address,
        Hours = restaurant.Hours,
        Image = restaurant.Image,
        Description = restaurant.Description,
        Rating = restaurant.Rating,
        ReviewCount = restaurant.ReviewCount,
        NewReviewGrowth = restaurant.NewReviewGrowth,
        RatingGrowth = restaurant.RatingGrowth,
        MapX = restaurant.MapX,
        MapY = restaurant.MapY,
        IsOpen = restaurant.IsOpen
    };
}

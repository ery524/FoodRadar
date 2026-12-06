using FoodRadar.Shared.Models;

namespace FoodRadar.Shared.Services;

public static class HypeScoreCalculator
{
    public static int Calculate(Restaurant restaurant) =>
        Math.Clamp(
            (int)Math.Round(42 + restaurant.NewReviewGrowth * 0.32 + restaurant.RatingGrowth * 15 + Math.Min(restaurant.ReviewCount, 500) / 100.0),
            0,
            99);
}

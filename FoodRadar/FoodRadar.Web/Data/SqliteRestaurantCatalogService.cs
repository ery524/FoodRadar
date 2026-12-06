using FoodRadar.Shared.Models;
using FoodRadar.Shared.Services;
using Microsoft.EntityFrameworkCore;

namespace FoodRadar.Web.Data;

public sealed class SqliteRestaurantCatalogService(FoodRadarDbContext dbContext) : IRestaurantCatalogService
{
    public async Task<IReadOnlyList<Restaurant>> GetRestaurantsAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Restaurants
            .AsNoTracking()
            .Include(restaurant => restaurant.SocialContent)
            .ToListAsync(cancellationToken);
}

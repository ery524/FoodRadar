using FoodRadar.Shared.Services;
using FoodRadar.Web.Components;
using FoodRadar.Web.Data;
using FoodRadar.Web.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add device-specific services used by the FoodRadar.Shared project
builder.Services.AddSingleton<IFormFactor, FormFactor>();

var dataDirectory = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(dataDirectory);

var connectionString = builder.Configuration.GetConnectionString("FoodRadar");
if (string.IsNullOrWhiteSpace(connectionString))
{
    connectionString = $"Data Source={Path.Combine(dataDirectory, "FoodRadar.db")}";
}

builder.Services.AddDbContext<FoodRadarDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddScoped<IRestaurantCatalogService, SqliteRestaurantCatalogService>();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<FoodRadarDbContext>();
    await dbContext.Database.EnsureCreatedAsync();

    if (!await dbContext.Restaurants.AnyAsync())
    {
        dbContext.Restaurants.AddRange(RestaurantSeedData.Restaurants);
        await dbContext.SaveChangesAsync();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(
        typeof(FoodRadar.Shared._Imports).Assembly);

app.Run();

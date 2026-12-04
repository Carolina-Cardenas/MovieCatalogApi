using MovieCatalog.Data.Seeding;


namespace MovieApi.Extensions
{
    public static class SeedDataExtensions
    {
        public static void SeedData(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<MovieContext>();

            SeedDataInitializer.Initialize(context);
        }
    }
}
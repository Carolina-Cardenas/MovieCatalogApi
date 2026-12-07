using MovieApi;

using MovieApi.Models;

namespace MovieCatalog.Data.Seeding
{
    using Movie = global::MovieApi.Models.Movie;
    public static class SeedDataInitializer
    {
       public static void Initialize(MovieContext context)

        
        {
            if (context.Movies.Any(movie => movie.Title == "Inception" && movie.Year == 2010))
            {
                return;
            }

            var scienceFiction = context.Genres.Single(
             genre => genre.Name == "Science fiction");

            var movie = new Movie
            {
                Title = "Inception",
                Year = 2010,
                GenreId = scienceFiction.ID,
                Duration = 148,
                Details = new MovieDetails
                {
                    synopsis = "A thief enters people's dreams to steal secrets.",
                    Language = "English",
                    budget = 160_000_000m
                },
                Reviews = new List<Review>
                {
                    new Review
                    {
                        ReviewerName = "Alex",
                        Comment = "An original story with memorable visuals.",
                        Rating = 5
                    }
                },
                Actors = new List<Actor>
                {
                    new Actor
                    {
                        Name = "Leonardo DiCaprio",
                        BirthYear = 1974
                    }
                }
            };

            context.Movies.Add(movie);
            context.SaveChanges();
        }
    }
}
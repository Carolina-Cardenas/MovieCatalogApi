using Microsoft.EntityFrameworkCore;
using MovieApi.Models;

namespace MovieApi
{
    using Movie = global::MovieApi.Models.Movie;

    public class MovieContext : DbContext
    {
        public MovieContext(DbContextOptions<MovieContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<MovieDetails> MovieDetails { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Actor> Actors { get; set; }
        public DbSet<Genre> Genres { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Movie>()
                .HasOne(movie => movie.Details)
                .WithOne()
                .HasForeignKey<MovieDetails>(details => details.MovieId);

            modelBuilder.Entity<Movie>()
                .HasMany(movie => movie.Reviews)
                .WithOne()
                .HasForeignKey(review => review.MovieId);

            modelBuilder.Entity<Movie>()
                .HasMany(movie => movie.Actors)
                .WithMany(actor => actor.Movies)
                .UsingEntity(
                    "MovieActor",
                    join => join.HasOne(typeof(Actor))
                        .WithMany()
                        .HasForeignKey("ActorId"),
                    join => join.HasOne(typeof(Movie))
                        .WithMany()
                        .HasForeignKey("MovieId"));

            modelBuilder.Entity<Movie>()
                .HasMany(movie => movie.Actors)
                .WithMany(actor => actor.Movies)
                .UsingEntity<MovieActor>(
                    join => join.HasOne(link => link.Actor)
                        .WithMany()
                        .HasForeignKey(link => link.ActorId),
                    join => join.HasOne<Movie>()
                        .WithMany(movie => movie.MovieActors)
                        .HasForeignKey(link => link.MovieId),
                    join =>
                    {
                        join.ToTable("MovieActor");
                        join.HasKey(link => new { link.ActorId, link.MovieId });
                    });

            modelBuilder.Entity<Movie>()
                .HasOne(movie => movie.GenreInfo)
                .WithMany()
                .HasForeignKey(movie => movie.GenreId)
                .OnDelete(DeleteBehavior.NoAction);


                modelBuilder.Entity<Movie>()
                .HasIndex(movie => movie.Title)
                .IsUnique()
                .HasDatabaseName("UX_Movies_Title");

                modelBuilder.Entity<MovieDetails>()
                .ToTable("MovieDetails", table => table.HasCheckConstraint(
                 "CK_MovieDetails_BudgetNonNegative",
                 "\"budget\" >= 0"));
        }
    }
}
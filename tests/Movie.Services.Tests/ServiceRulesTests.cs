using Moq;
using MovieApi.Dtos;
using MovieApi.Models;
using MovieCatalog.Core.DomainContracts;
using MovieCatalog.ServiceContracts;
using MovieCatalog.Services;
using Xunit;
using MovieEntity = global::MovieApi.Models.Movie;

namespace MovieCatalog.Tests;

public sealed class ServiceRulesTests
{
    [Theory]
    [InlineData(21, 5)]
    [InlineData(20, 10)]
    public async Task CreateReview_RejectsRequestWhenLimitIsReached(
        int ageInYears, int limit)
    {
        const int movieId = 1;

        var movies = new Mock<IMovieRepository>();
        movies.Setup(repository => repository.GetByIdAsync(movieId))
            .ReturnsAsync(new MovieEntity
            {
                ID = movieId,
                Year = DateTime.UtcNow.Year - ageInYears
            });

        var reviews = new Mock<IReviewRepository>();
        reviews.Setup(repository => repository.CountByMovieIdAsync(movieId))
            .ReturnsAsync(limit);

        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.SetupGet(unit => unit.Movies).Returns(movies.Object);
        unitOfWork.SetupGet(unit => unit.Reviews).Returns(reviews.Object);

        var service = new ReviewService(unitOfWork.Object);

        var result = await service.CreateAsync(movieId, new ReviewCreateDto
        {
            ReviewerName = "Test Reviewer",
            Comment = "Review limit test",
            Rating = 4
        });

        Assert.Equal(ReviewCreateStatus.ReviewLimitReached, result.Status);
        Assert.Equal<int?>(limit, result.Limit);
        reviews.Verify(repository => repository.Add(It.IsAny<Review>()), Times.Never());
        unitOfWork.Verify(unit => unit.CompleteAsync(), Times.Never());
    }

    [Fact]
    public async Task PatchMovie_RejectsNegativeBudgetAndPreservesTitle()
    {
        var details = new MovieDetails { budget = 500_000m };
        var movie = new MovieEntity { ID = 1, Title = "Original Title", Details = details };

        var movies = new Mock<IMovieRepository>();
        movies.Setup(repository => repository.GetForPatchAsync(1)).ReturnsAsync(movie);

        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.SetupGet(unit => unit.Movies).Returns(movies.Object);

        var service = new MovieService(unitOfWork.Object);

        var result = await service.PatchAsync(1, new MoviePatchDto
        {
            Title = "Updated Title",
            Details = new MovieDetailsPatchDto { Budget = -1m }
        });

        Assert.Equal(MoviePatchResult.NegativeBudget, result);
        Assert.Equal("Original Title", movie.Title);
        Assert.Equal(500_000m, details.budget);
        unitOfWork.Verify(unit => unit.CompleteAsync(), Times.Never());
    }

    [Fact]
    public async Task PatchMovie_SavesValidTitleAndBudgetTogether()
    {
        var details = new MovieDetails { budget = 500_000m };
        var movie = new MovieEntity { ID = 1, Title = "Original Title", Details = details };

        var movies = new Mock<IMovieRepository>();
        movies.Setup(repository => repository.GetForPatchAsync(1)).ReturnsAsync(movie);

        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.SetupGet(unit => unit.Movies).Returns(movies.Object);
        unitOfWork.Setup(unit => unit.CompleteAsync()).Returns(Task.CompletedTask);

        var service = new MovieService(unitOfWork.Object);

        var result = await service.PatchAsync(1, new MoviePatchDto
        {
            Title = "Updated Title",
            Details = new MovieDetailsPatchDto { Budget = 750_000m }
        });

        Assert.Equal(MoviePatchResult.Updated, result);
        Assert.Equal("Updated Title", movie.Title);
        Assert.Equal(750_000m, details.budget);
        unitOfWork.Verify(unit => unit.CompleteAsync(), Times.Once());
    }
}

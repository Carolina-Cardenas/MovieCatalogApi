using Microsoft.EntityFrameworkCore;
using MovieApi;
using MovieApi.Extensions;
using MovieCatalog.Core.DomainContracts;
using MovieCatalog.Data.Repositories;
using MovieCatalog.ServiceContracts;
using MovieCatalog.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("MovieDatabase");

builder.Services.AddDbContext<MovieContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<IServiceManager, ServiceManager>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IActorService, ActorService>();
builder.Services.AddScoped<IReviewService, ReviewService>();

builder.Services.AddControllers()
    .AddApplicationPart(typeof(MovieApi.Controllers.ActorsController).Assembly);
builder.Services.AddOpenApi();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.SeedData();

app.Run();
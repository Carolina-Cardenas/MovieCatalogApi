using Microsoft.EntityFrameworkCore;
using MovieApi;
using MovieApi.Extensions;
using MovieCatalog.Core.DomainContracts;
using MovieCatalog.Data.Repositories;
using MovieCatalog.ServiceContracts;
using MovieCatalog.Services;
using Asp.Versioning;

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
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "Movie API", Version = "v1" });
    options.SwaggerDoc("v2", new() { Title = "Movie API", Version = "v2" });

    // Controllers live in Movie.Presentation and DTOs in Movie.Core,
    // so load the XML file of every Movie project.
    foreach (var xml in Directory.GetFiles(AppContext.BaseDirectory, "Movie*.xml"))
        options.IncludeXmlComments(xml);
});

builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ApiVersionReader = new UrlSegmentApiVersionReader();
})
.AddMvc()
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Movie API v1");
        options.SwaggerEndpoint("/swagger/v2/swagger.json", "Movie API v2");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.SeedData();

app.Run();
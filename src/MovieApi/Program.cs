using Microsoft.EntityFrameworkCore;
using MovieApi;
using MovieApi.Extensions;
using MovieCatalog.Core.DomainContracts;
using MovieCatalog.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("MovieDatabase");

builder.Services.AddDbContext<MovieContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddControllers();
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
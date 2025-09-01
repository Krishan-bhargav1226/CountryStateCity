using CountryStateCity.Data.Cities;
using CountryStateCity.Data.Countries;
using CountryStateCity.Data.Data;
using CountryStateCity.Data.States;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

var connection = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<ProjectContext>(option => option.UseSqlServer(connection));

builder.Services.AddTransient<ICountryRepository, CountryRepository>();

builder.Services.AddTransient<IStateRepository, StateRepository>();

builder.Services.AddTransient<ICityRepository, CityRepository>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

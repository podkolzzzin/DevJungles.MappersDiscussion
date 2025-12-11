using DevJungles.MappersDiscussion.Api.Contracts;
using DevJungles.MappersDiscussion.Api.Endpoints;

using DevJungles.MappersDiscussion.Application.Queries;
using DevJungles.MappersDiscussion.Application.Services;
using DevJungles.MappersDiscussion.Domain.Entities;
using DevJungles.MappersDiscussion.Infrastructure.Db;
using DevJungles.MappersDiscussion.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddDbContext<SumoDbContext>(opt =>
    opt.UseInMemoryDatabase("sumo-db"));

// Repositories
builder.Services.AddScoped<IWrestlerRepository, EfWrestlerRepository>();
builder.Services.AddScoped<ITournamentRepository, EfTournamentRepository>();



// Queries
builder.Services.AddScoped<IUpcomingTournamentsQuery, EfUpcomingTournamentsQuery>();

// Services
builder.Services.AddScoped<WrestlerService>();
builder.Services.AddScoped<TournamentService>();
builder.Services.AddScoped<SystemService>();

var app = builder.Build();

// Map endpoints by groups
app.MapPublicEndpoints();
app.MapAdminEndpoints();
app.MapSystemEndpoints();

app.Run();
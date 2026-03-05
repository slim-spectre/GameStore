using GameStore.Api.Data;
using FluentValidation;
using GameStore.Api.Dtos;
using GameStore.Api.Endpoints;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.AddGameStoreDb();


var app = builder.Build();


app.MapGamesEndpoints();
app.MapGenresEndpoints();

app.MigrateDb();

app.Run();

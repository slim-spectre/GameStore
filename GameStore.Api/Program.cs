using GameStore.Api.Data;
using FluentValidation;
using GameStore.Api.Extensions;
using GameStore.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddValidation();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.AddGameStoreDb();
builder.Services.AddJwtAuthentication(builder.Configuration);

var app = builder.Build();

app.UseAuthentication(); 
app.UseAuthorization();

app.MapGamesEndpoints();
app.MapGenresEndpoints();
app.MapAuthEndpoints(); 

app.MigrateDb();

app.Run();

using CakeStore.Api.Data;
using CakeStore.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
builder.AddCakeTypeStoreDb();

builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapCakesEndpoints();

app.MapCakeTypesEndpoints();

app.MigrateDb();

app.Run();

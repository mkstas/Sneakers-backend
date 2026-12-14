using Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddPersistenceService(builder.Configuration);

var app = builder.Build();

app.Run();

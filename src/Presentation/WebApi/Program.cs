using DotNetEnv;
using Scalar.AspNetCore;
using WebApi.Extensions;

Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServices(builder.Configuration);
builder.Services.AddOpenApi();
builder.Services.AddMiddlewares();

var app = builder.Build();

app.MapEndpoints();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("/scalar");
}

app.Run();

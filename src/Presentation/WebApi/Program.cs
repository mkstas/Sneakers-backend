using DotNetEnv;
using Scalar.AspNetCore;
using WebApi.Extensions;

Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServices(builder.Configuration);
builder.Services.AddOpenApi();
builder.Services.AddMiddlewares();

builder.Services.AddAllowedOrigins(builder.Configuration);

var app = builder.Build();

app.UseCors("AllowedOriginsPolicy");
app.MapEndpoints();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("/scalar", options =>
    {
        options.AddServer("http://127.0.0.1:8080/api/v1");
    });
}

app.Run();

using WildGrowth.Configuration;
using WildGrowth.Constants;
using WildGrowth.Endpoints.Abstractions;
using WildGrowth.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureApplication();

var app = builder.Build();

// Map all endpoints 
app
    .MapGroup(RoutesPath.GroupPath)
    .MapAllEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.ConfigureMiddlewares();

app.MapFallback(() => ProblemDetailsResultsExtension.NotFound("Bad route"));

app.Run();

using WildGrowth.Api.Configuration;
using WildGrowth.Api.Endpoints.Abstractions;
using WildGrowth.Api.Extensions;
using WildGrowth.Application.Providers.Definitions;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureApplication();

var app = builder.Build();

// Map all endpoints 
app
    .MapGroup(RoutesPathConstants.GroupPath)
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

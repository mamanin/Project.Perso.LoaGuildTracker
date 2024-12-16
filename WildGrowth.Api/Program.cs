using WildGrowth.Api.Configuration;
using WildGrowth.Api.Endpoints.Abstractions;
using WildGrowth.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureApplication();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure application middlewares
app.UseHttpsRedirection();
app.UseRouting();
// app.UseAuthorization();
app.UseHealthChecks();

// Map all endpoints 
app
    .MapGroup("api")
    .MapAllEndpoints();

app.MapFallback(() => ProblemDetailsResultsExtension.NotFound("Bad route"));

app.Run();

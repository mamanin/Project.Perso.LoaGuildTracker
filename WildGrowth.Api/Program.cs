using WildGrowth.Api.Configuration;
using WildGrowth.Api.Endpoints.Abstractions;
using WildGrowth.Api.Extensions;
using WildGrowth.Api.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureApplication();

var app = builder.Build();

// Map all endpoints 
app
    .MapGroup("api")
    .MapAllEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseExceptionHandler();

// Configure application middlewares
app.UseResponseFormatting();
app.UseAuthentication();
app.UseRouting();
app.UseAuthorization();
app.UseHealthChecks();

app.MapFallback(() => ProblemDetailsResultsExtension.NotFound("Bad route"));

app.Run();

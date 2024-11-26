using WildGrowth.Api.Configurations;
using WildGrowth.Api.Endpoints.Abstractions;
using WildGrowth.Api.Results;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices(builder.Configuration);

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
app.UseAuthorization();
app.UseHealthChecks();
app.MapAllEndpoints();

app.MapFallback(() => ProblemDetailsResults.NotFound("Bad route"));

app.Run();
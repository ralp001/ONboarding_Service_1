
using Onboarding.Application;
using Onboarding.Infrastructure;
using Onboarding.Infrastructure.Mocks;
using ONboarding.Infrastructure.Persistence.Repositories;
var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
var services = builder.Services;

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddInfrastructureLayer(configuration);
builder.Services.AddApplicationLayer();
builder.Services.AddScoped<IFinancialService, MockFinancialService>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();

    // Must be called to serve the Swagger UI HTML page
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
